#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Data;
using EPiServer.DataAccess;
using EPiServer.DataAbstraction;
using EPiServer.Editor;
using EPiServer.PlugIn;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

[ScheduledPlugIn(
    DisplayName = "Twitter/X link audit report job - customized",
    Description = "Exports an Excel report of twitter.com occurrences and their Twitter/X display text and hyperlink combinations.",
    GUID = JobGuid,
    SortIndex = 1000000)]
public class TwitterXLinkAuditReportJob : EricssonBaseScheduleJob
{
    public const string JobGuid = "D91AF49A-C866-4906-8CF7-D0D684C881A6";

    private const string ReportContainerName = "Twitter X Link Audit Reports";
    private const string Query = """
                                 SELECT
                                     CP.fkContentID AS ContentId,
                                     CP.fkLanguageBranchID AS LanguageBranchId,
                                     WC.pkID AS WorkContentId,
                                     PD.Name AS PropertyName,
                                     CP.LongString AS PropertyValue
                                 FROM dbo.tblContentProperty CP
                                 INNER JOIN dbo.tblPropertyDefinition PD
                                     ON PD.pkID = CP.fkPropertyDefinitionID
                                 INNER JOIN dbo.tblWorkContent WC
                                     ON WC.fkContentID = CP.fkContentID
                                     AND WC.fkLanguageBranchID = CP.fkLanguageBranchID
                                     AND WC.Status = 4
                                 INNER JOIN dbo.tblContent C
                                     ON C.pkID = CP.fkContentID
                                 WHERE C.Deleted = 0
                                   AND CP.LongString IS NOT NULL
                                   AND CP.LongString LIKE @TwitterPattern
                                   AND CP.LongString LIKE @AnchorPattern
                                 """;

    private readonly ServiceAccessor<IDatabaseExecutor> _databaseExecutor;
    private readonly IContentRepository _contentRepository;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly ILanguageBranchRepository _languageBranchRepository;
    private readonly TwitterXLinkOccurrenceAnalyzer _occurrenceAnalyzer;

    public TwitterXLinkAuditReportJob(
        ServiceAccessor<IDatabaseExecutor> databaseExecutor,
        IContentRepository contentRepository,
        IContentTypeRepository contentTypeRepository,
        ILanguageBranchRepository languageBranchRepository,
        TwitterXLinkOccurrenceAnalyzer occurrenceAnalyzer)
    {
        _databaseExecutor = databaseExecutor;
        _contentRepository = contentRepository;
        _contentTypeRepository = contentTypeRepository;
        _languageBranchRepository = languageBranchRepository;
        _occurrenceAnalyzer = occurrenceAnalyzer;
        JobLogger.SetLogTime(TimeSpan.FromDays(365));
    }

    protected override string ExecuteInternal()
    {
        var stopwatch = Stopwatch.StartNew();
        OnMessageChanged("Starting Twitter/X link audit");

        var propertyRecords = GetPropertyRecords();
        OnMessageChanged($"Loaded {propertyRecords.Count} published content properties containing twitter.com", addToSummary: true);

        var occurrences = AnalyzeOccurrences(propertyRecords);
        EnrichOccurrences(occurrences);

        var reportFile = CreateReport(occurrences);
        var counts = new TwitterXLinkCounts(occurrences);

        SummaryMessage.AppendLine($"Total occurrences: {counts.TotalOccurrences}");
        SummaryMessage.AppendLine($"Case 1: {counts.Case1Count}");
        SummaryMessage.AppendLine($"Case 2: {counts.Case2Count}");
        SummaryMessage.AppendLine($"Case 3: {counts.Case3Count}");
        SummaryMessage.AppendLine($"Unclassified: {counts.UnclassifiedCount}");

        JobLogger.WriteLog(SummaryMessage.ToString());

        stopwatch.Stop();
        return
            $"Job execution completed after {stopwatch.Elapsed}. Total occurrences: {counts.TotalOccurrences}. " +
            $"Case 1: {counts.Case1Count}, Case 2: {counts.Case2Count}, Case 3: {counts.Case3Count}" +
            $"{(counts.UnclassifiedCount > 0 ? $", Unclassified: {counts.UnclassifiedCount}" : string.Empty)}. " +
            $"Download report <a href='{reportFile.GetFriendlyUrl()}' target='_blank' rel='noopener'>{reportFile.Name}</a>.";
    }

    private List<TwitterXLinkPropertyRecord> GetPropertyRecords()
    {
        var records = new List<TwitterXLinkPropertyRecord>();
        var executor = _databaseExecutor();

        executor.Execute(() =>
        {
            using var command = executor.CreateCommand(Query, CommandType.Text);
            command.CommandTimeout = 300;

            var twitterPattern = command.CreateParameter();
            twitterPattern.ParameterName = "@TwitterPattern";
            twitterPattern.Value = "%twitter.com%";
            command.Parameters.Add(twitterPattern);

            var anchorPattern = command.CreateParameter();
            anchorPattern.ParameterName = "@AnchorPattern";
            anchorPattern.Value = "%<a%";
            command.Parameters.Add(anchorPattern);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                CancellationToken.ThrowIfCancellationRequested();
                records.Add(new TwitterXLinkPropertyRecord
                {
                    ContentId = Convert.ToInt32(reader["ContentId"]),
                    LanguageBranchId = Convert.ToInt32(reader["LanguageBranchId"]),
                    WorkContentId = Convert.ToInt32(reader["WorkContentId"]),
                    PropertyName = reader["PropertyName"]?.ToString() ?? string.Empty,
                    PropertyValue = reader["PropertyValue"]?.ToString() ?? string.Empty,
                });
            }
        });

        return records;
    }

    private List<TwitterXLinkReportRow> AnalyzeOccurrences(IReadOnlyList<TwitterXLinkPropertyRecord> propertyRecords)
    {
        var results = new List<TwitterXLinkReportRow>();
        for (var index = 0; index < propertyRecords.Count; index++)
        {
            CancellationToken.ThrowIfCancellationRequested();
            var propertyRecord = propertyRecords[index];
            var occurrences = _occurrenceAnalyzer.Analyze(propertyRecord.PropertyValue);
            if (occurrences.Count == 0)
            {
                continue;
            }

            var occurrenceIndex = 0;
            foreach (var occurrence in occurrences)
            {
                occurrenceIndex++;
                results.Add(new TwitterXLinkReportRow
                {
                    Classification = occurrence.Classification,
                    ContentId = propertyRecord.ContentId,
                    LanguageBranchId = propertyRecord.LanguageBranchId,
                    WorkContentId = propertyRecord.WorkContentId,
                    PropertyName = propertyRecord.PropertyName,
                    DisplayText = occurrence.DisplayText,
                    HyperlinkUrl = occurrence.HyperlinkUrl,
                    AnchorHtml = occurrence.AnchorHtml,
                    OccurrenceIndex = occurrenceIndex,
                });
            }

            if ((index + 1) % 250 == 0)
            {
                OnMessageChanged($"Parsed {index + 1}/{propertyRecords.Count} properties");
            }
        }

        OnMessageChanged($"Found {results.Count} matching anchor occurrences", addToSummary: true);
        return results;
    }

    private void EnrichOccurrences(List<TwitterXLinkReportRow> occurrences)
    {
        if (occurrences.Count == 0)
        {
            return;
        }

        var contentLookup = new Dictionary<(int ContentId, int LanguageBranchId), IContent>();
        foreach (var occurrenceGroup in occurrences
                     .GroupBy(row => row.LanguageBranchId)
                     .OrderBy(group => group.Key))
        {
            CancellationToken.ThrowIfCancellationRequested();
            var language = _languageBranchRepository.Load(occurrenceGroup.Key);
            var contentReferences = occurrenceGroup
                .Select(row => new ContentReference(row.ContentId))
                .Distinct()
                .ToList();

            var contents = _contentRepository.GetItems(contentReferences, language.Culture);
            foreach (var content in contents)
            {
                contentLookup[(content.ContentLink.ID, occurrenceGroup.Key)] = content;
            }
        }

        var contentTypes = _contentTypeRepository.List().ToDictionary(type => type.ID);
        foreach (var occurrence in occurrences)
        {
            CancellationToken.ThrowIfCancellationRequested();
            if (!contentLookup.TryGetValue((occurrence.ContentId, occurrence.LanguageBranchId), out var content))
            {
                occurrence.Language = GetLanguageName(occurrence.LanguageBranchId);
                continue;
            }

            occurrence.ContentName = content.Name;
            occurrence.Language = content is ILocalizable localizable
                ? localizable.Language.Name
                : GetLanguageName(occurrence.LanguageBranchId);
            occurrence.ContentType = contentTypes.TryGetValue(content.ContentTypeID, out var contentType)
                ? contentType.LocalizedName
                : content.GetType().Name;
            occurrence.ContentUrl = SafeGetFriendlyUrl(content, occurrence.Language);
            occurrence.EditUrl = SafeGetEditUrl(content, occurrence.Language);
        }
    }

    private OfficeFile CreateReport(List<TwitterXLinkReportRow> occurrences)
    {
        var dataSet = BuildReportDataSet(occurrences);
        var container = GetOrCreateContainer();
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH-mm-ss");
        var fileName = $"twitter-x-link-audit-report_{timestamp}";

        using var excelStream = ExcelHelper.ExportDataSet(dataSet, CancellationToken);
        CancellationToken.ThrowIfCancellationRequested();
        return MediaHelpers.SaveOfficeFile(excelStream, ".xlsx", fileName, string.Empty, container.ContentLink);
    }

    private DataSet BuildReportDataSet(List<TwitterXLinkReportRow> occurrences)
    {
        var dataSet = new DataSet();
        var counts = new TwitterXLinkCounts(occurrences);

        var summary = new DataTable("Summary");
        summary.Columns.Add("Metric");
        summary.Columns.Add("Value");
        summary.Rows.Add("Generated (UTC)", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));
        summary.Rows.Add("Total twitter.com occurrences", counts.TotalOccurrences);
        summary.Rows.Add("Case 1", counts.Case1Count);
        summary.Rows.Add("Case 2", counts.Case2Count);
        summary.Rows.Add("Case 3", counts.Case3Count);
        summary.Rows.Add("Unclassified", counts.UnclassifiedCount);
        summary.Rows.Add("Contents with occurrences", occurrences.Select(row => (row.ContentId, row.LanguageBranchId)).Distinct().Count());
        dataSet.Tables.Add(summary);

        dataSet.Tables.Add(CreateOccurrencesTable("All Occurrences", occurrences));
        dataSet.Tables.Add(CreateOccurrencesTable("Case 1", occurrences.Where(row => row.Classification == TwitterXLinkClassification.Case1)));
        dataSet.Tables.Add(CreateOccurrencesTable("Case 2", occurrences.Where(row => row.Classification == TwitterXLinkClassification.Case2)));
        dataSet.Tables.Add(CreateOccurrencesTable("Case 3", occurrences.Where(row => row.Classification == TwitterXLinkClassification.Case3)));
        dataSet.Tables.Add(CreateOccurrencesTable("Unclassified", occurrences.Where(row => row.Classification == TwitterXLinkClassification.Unclassified)));

        return dataSet;
    }

    private static DataTable CreateOccurrencesTable(string tableName, IEnumerable<TwitterXLinkReportRow> rows)
    {
        var table = new DataTable(tableName);
        table.Columns.Add("Case");
        table.Columns.Add("Occurrence #");
        table.Columns.Add("Content ID");
        table.Columns.Add("Work ID");
        table.Columns.Add("Content Name");
        table.Columns.Add("Content Type");
        table.Columns.Add("Language");
        table.Columns.Add("Property Name");
        table.Columns.Add("Content URL");
        table.Columns.Add("Edit URL");
        table.Columns.Add("Displayed Text");
        table.Columns.Add("Hyperlink URL");
        table.Columns.Add("Anchor HTML");

        foreach (var row in rows
                     .OrderBy(item => item.Classification)
                     .ThenBy(item => item.ContentName)
                     .ThenBy(item => item.PropertyName)
                     .ThenBy(item => item.OccurrenceIndex))
        {
            table.Rows.Add(
                GetClassificationLabel(row.Classification),
                row.OccurrenceIndex,
                row.ContentId,
                row.WorkContentId,
                row.ContentName ?? string.Empty,
                row.ContentType ?? string.Empty,
                row.Language ?? string.Empty,
                row.PropertyName,
                row.ContentUrl ?? string.Empty,
                row.EditUrl ?? string.Empty,
                row.DisplayText,
                row.HyperlinkUrl,
                row.AnchorHtml);
        }

        return table;
    }

    private ContentAssetFolder GetOrCreateContainer()
    {
        var existingContainer = _contentRepository
            .GetChildren<ContentAssetFolder>(ContentReference.GlobalBlockFolder)
            .FirstOrDefault(folder => folder.Name.Equals(ReportContainerName, StringComparison.OrdinalIgnoreCase));

        if (existingContainer != null)
        {
            return existingContainer;
        }

        var container = _contentRepository.GetDefault<ContentAssetFolder>(ContentReference.GlobalBlockFolder);
        container.Name = ReportContainerName;
        _contentRepository.Save(container, SaveAction.Publish, AccessLevel.NoAccess);
        return container;
    }

    private string GetLanguageName(int languageBranchId)
    {
        return _languageBranchRepository.Load(languageBranchId).Culture.Name;
    }

    private static string GetClassificationLabel(TwitterXLinkClassification classification)
    {
        return classification switch
        {
            TwitterXLinkClassification.Case1 => "Case 1",
            TwitterXLinkClassification.Case2 => "Case 2",
            TwitterXLinkClassification.Case3 => "Case 3",
            TwitterXLinkClassification.Unclassified => "Unclassified",
            _ => string.Empty,
        };
    }

    private static string SafeGetFriendlyUrl(IContent content, string? language)
    {
        try
        {
            return content.GetFriendlyUrl(language);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static string SafeGetEditUrl(IContent content, string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return string.Empty;
        }

        try
        {
            return PageEditing.GetEditUrlForLanguage(content.ContentLink, language);
        }
        catch
        {
            return string.Empty;
        }
    }

    private sealed class TwitterXLinkPropertyRecord
    {
        public int ContentId { get; init; }

        public int LanguageBranchId { get; init; }

        public int WorkContentId { get; init; }

        public string PropertyName { get; init; } = string.Empty;

        public string PropertyValue { get; init; } = string.Empty;
    }

    private sealed class TwitterXLinkReportRow
    {
        public TwitterXLinkClassification Classification { get; init; }

        public int OccurrenceIndex { get; init; }

        public int ContentId { get; init; }

        public int LanguageBranchId { get; init; }

        public int WorkContentId { get; init; }

        public string PropertyName { get; init; } = string.Empty;

        public string DisplayText { get; init; } = string.Empty;

        public string HyperlinkUrl { get; init; } = string.Empty;

        public string AnchorHtml { get; init; } = string.Empty;

        public string? ContentName { get; set; }

        public string? ContentType { get; set; }

        public string? Language { get; set; }

        public string? ContentUrl { get; set; }

        public string? EditUrl { get; set; }
    }

    private sealed class TwitterXLinkCounts
    {
        public TwitterXLinkCounts(IEnumerable<TwitterXLinkReportRow> occurrences)
        {
            var occurrenceList = occurrences.ToList();
            TotalOccurrences = occurrenceList.Count;
            Case1Count = occurrenceList.Count(row => row.Classification == TwitterXLinkClassification.Case1);
            Case2Count = occurrenceList.Count(row => row.Classification == TwitterXLinkClassification.Case2);
            Case3Count = occurrenceList.Count(row => row.Classification == TwitterXLinkClassification.Case3);
            UnclassifiedCount = occurrenceList.Count(row => row.Classification == TwitterXLinkClassification.Unclassified);
        }

        public int TotalOccurrences { get; }

        public int Case1Count { get; }

        public int Case2Count { get; }

        public int Case3Count { get; }

        public int UnclassifiedCount { get; }
    }
}
