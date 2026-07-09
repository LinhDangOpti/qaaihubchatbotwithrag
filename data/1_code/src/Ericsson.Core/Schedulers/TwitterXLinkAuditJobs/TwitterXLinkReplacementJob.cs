#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Data;
using EPiServer.DataAccess;
using EPiServer.DataAbstraction;
using EPiServer.Data.Entity;
using EPiServer.Editor;
using EPiServer.PlugIn;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.TwitterXLinkAuditJobs;

[ScheduledPlugIn(
    DisplayName = "Twitter/X link replacement job - customized",
    Description = "Replaces twitter.com anchors with canonical x.com links and exports the update results.",
    GUID = JobGuid,
    SortIndex = 1000000)]
public class TwitterXLinkReplacementJob : EricssonBaseScheduleJob
{
    public const string JobGuid = "0F36D3E4-1022-4368-A269-841D5F5DF8B2";

    private const string ReportContainerName = "Twitter X Link Replacement Reports";
    private const string Query = """
                                 SELECT
                                     CP.fkContentID AS ContentId,
                                     CP.fkLanguageBranchID AS LanguageBranchId,
                                     WC.pkID AS WorkContentId,
                                     PD.Name AS PropertyName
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
    private readonly TwitterXLinkHtmlRewriter _htmlRewriter;

    public TwitterXLinkReplacementJob(
        ServiceAccessor<IDatabaseExecutor> databaseExecutor,
        IContentRepository contentRepository,
        IContentTypeRepository contentTypeRepository,
        ILanguageBranchRepository languageBranchRepository,
        TwitterXLinkHtmlRewriter htmlRewriter)
    {
        _databaseExecutor = databaseExecutor;
        _contentRepository = contentRepository;
        _contentTypeRepository = contentTypeRepository;
        _languageBranchRepository = languageBranchRepository;
        _htmlRewriter = htmlRewriter;
        JobLogger.SetLogTime(TimeSpan.FromDays(365));
    }

    protected override string ExecuteInternal()
    {
        var stopwatch = Stopwatch.StartNew();
        var propertyRecords = GetPropertyRecords();
        OnMessageChanged($"Loaded {propertyRecords.Count} candidate published properties", addToSummary: true);

        var resultRows = new List<TwitterXLinkReplacementResultRow>();
        var updatedContents = 0;
        var updatedProperties = 0;

        foreach (var contentGroup in propertyRecords
                     .GroupBy(record => (record.ContentId, record.LanguageBranchId))
                     .OrderBy(group => group.Key.ContentId)
                     .ThenBy(group => group.Key.LanguageBranchId))
        {
            CancellationToken.ThrowIfCancellationRequested();
            var currentResults = ProcessContent(contentGroup.ToList());
            resultRows.AddRange(currentResults.Rows);
            updatedContents += currentResults.UpdatedContents;
            updatedProperties += currentResults.UpdatedProperties;
        }

        var reportFile = CreateReport(resultRows, propertyRecords.Count, updatedContents, updatedProperties);
        var summary = BuildSummary(resultRows, propertyRecords.Count, updatedContents, updatedProperties);
        JobLogger.WriteLog(summary);
        stopwatch.Stop();

        return $"{summary} Download report <a href='{reportFile.GetFriendlyUrl()}' target='_blank' rel='noopener'>{reportFile.Name}</a>.";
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
                records.Add(new TwitterXLinkPropertyRecord
                {
                    ContentId = Convert.ToInt32(reader["ContentId"]),
                    LanguageBranchId = Convert.ToInt32(reader["LanguageBranchId"]),
                    WorkContentId = Convert.ToInt32(reader["WorkContentId"]),
                    PropertyName = reader["PropertyName"]?.ToString() ?? string.Empty,
                });
            }
        });

        return records;
    }

    private ContentProcessResult ProcessContent(List<TwitterXLinkPropertyRecord> propertyRecords)
    {
        var results = new List<TwitterXLinkReplacementResultRow>();
        if (propertyRecords.Count == 0)
        {
            return new ContentProcessResult(results, 0, 0);
        }

        var firstRecord = propertyRecords[0];
        var content = TryLoadContent(firstRecord.ContentId, firstRecord.LanguageBranchId);
        if (content == null)
        {
            foreach (var propertyRecord in propertyRecords)
            {
                results.Add(CreateErrorRow(propertyRecord, null, "Unable to load content."));
            }

            return new ContentProcessResult(results, 0, 0);
        }

        var metadata = CreateMetadata(content, firstRecord.WorkContentId, firstRecord.LanguageBranchId);
        if ((content as IReadOnly)?.CreateWritableClone() is not IContent writableClone)
        {
            foreach (var propertyRecord in propertyRecords)
            {
                results.Add(CreateErrorRow(propertyRecord, metadata, "Unable to create writable clone."));
            }

            return new ContentProcessResult(results, 0, 0);
        }

        var pendingRows = new List<TwitterXLinkReplacementResultRow>();
        var updatedPropertyCount = 0;

        foreach (var propertyRecord in propertyRecords)
        {
            CancellationToken.ThrowIfCancellationRequested();
            try
            {
                var property = writableClone.Property[propertyRecord.PropertyName];
                if (property == null || property.Value == null)
                {
                    results.Add(CreateErrorRow(propertyRecord, metadata, "Property not found on writable clone."));
                    continue;
                }

                switch (property.Value)
                {
                    case XhtmlString xhtmlString:
                        var xhtmlRewrite = _htmlRewriter.Rewrite(xhtmlString.ToEditString());
                        if (!xhtmlRewrite.HasChanges)
                        {
                            continue;
                        }

                        property.Value = new XhtmlString(xhtmlRewrite.UpdatedHtml);
                        updatedPropertyCount++;
                        pendingRows.AddRange(CreateUpdatedRows(propertyRecord, metadata, xhtmlRewrite.Occurrences));
                        break;
                    case string propertyString:
                        var stringRewrite = _htmlRewriter.Rewrite(propertyString);
                        if (!stringRewrite.HasChanges)
                        {
                            continue;
                        }

                        property.Value = stringRewrite.UpdatedHtml;
                        updatedPropertyCount++;
                        pendingRows.AddRange(CreateUpdatedRows(propertyRecord, metadata, stringRewrite.Occurrences));
                        break;
                    default:
                        results.Add(CreateErrorRow(propertyRecord, metadata,
                            $"Unsupported property type: {property.Value.GetType().Name}."));
                        break;
                }
            }
            catch (Exception exception)
            {
                results.Add(CreateErrorRow(propertyRecord, metadata, exception.Message));
            }
        }

        if (pendingRows.Count == 0)
        {
            return new ContentProcessResult(results, 0, 0);
        }

        try
        {
            _contentRepository.Save(writableClone, SaveAction.Patch, AccessLevel.NoAccess);
            results.AddRange(pendingRows);
            return new ContentProcessResult(results, 1, updatedPropertyCount);
        }
        catch (Exception exception)
        {
            foreach (var pendingRow in pendingRows)
            {
                pendingRow.Status = TwitterXLinkReplacementStatus.Error;
                pendingRow.ErrorMessage = exception.Message;
            }

            results.AddRange(pendingRows);
            return new ContentProcessResult(results, 0, 0);
        }
    }

    private IContent? TryLoadContent(int contentId, int languageBranchId)
    {
        try
        {
            var language = _languageBranchRepository.Load(languageBranchId);
            return _contentRepository.Get<IContent>(new ContentReference(contentId), language.Culture);
        }
        catch
        {
            return null;
        }
    }

    private TwitterXLinkContentMetadata CreateMetadata(IContent content, int workContentId, int languageBranchId)
    {
        var contentTypes = _contentTypeRepository.List().ToDictionary(type => type.ID);
        var languageName = content is ILocalizable localizable
            ? localizable.Language.Name
            : _languageBranchRepository.Load(languageBranchId).Culture.Name;

        return new TwitterXLinkContentMetadata
        {
            ContentId = content.ContentLink.ID,
            WorkContentId = workContentId,
            ContentName = content.Name,
            ContentType = contentTypes.TryGetValue(content.ContentTypeID, out var contentType)
                ? contentType.LocalizedName
                : content.GetType().Name,
            Language = languageName,
            ContentUrl = SafeGetFriendlyUrl(content, languageName),
            EditUrl = SafeGetEditUrl(content, languageName),
        };
    }

    private static List<TwitterXLinkReplacementResultRow> CreateUpdatedRows(
        TwitterXLinkPropertyRecord propertyRecord,
        TwitterXLinkContentMetadata metadata,
        IEnumerable<TwitterXLinkReplacementOccurrence> occurrences)
    {
        return occurrences.Select(occurrence => new TwitterXLinkReplacementResultRow
        {
            Status = TwitterXLinkReplacementStatus.Updated,
            ContentId = metadata.ContentId,
            WorkContentId = metadata.WorkContentId,
            ContentName = metadata.ContentName,
            ContentType = metadata.ContentType,
            Language = metadata.Language,
            PropertyName = propertyRecord.PropertyName,
            ContentUrl = metadata.ContentUrl,
            EditUrl = metadata.EditUrl,
            OriginalDisplayText = occurrence.OriginalDisplayText,
            OriginalHyperlinkUrl = occurrence.OriginalHyperlinkUrl,
            UpdatedDisplayText = occurrence.UpdatedDisplayText,
            UpdatedHyperlinkUrl = occurrence.UpdatedHyperlinkUrl,
            OriginalAnchorHtml = occurrence.OriginalAnchorHtml,
            UpdatedAnchorHtml = occurrence.UpdatedAnchorHtml,
            RuleApplied = occurrence.RuleApplied,
            ResolvedFrom = occurrence.ResolvedFrom.ToString(),
            OccurrenceIndex = occurrence.OccurrenceIndex,
        }).ToList();
    }

    private static TwitterXLinkReplacementResultRow CreateErrorRow(
        TwitterXLinkPropertyRecord propertyRecord,
        TwitterXLinkContentMetadata? metadata,
        string errorMessage)
    {
        return new TwitterXLinkReplacementResultRow
        {
            Status = TwitterXLinkReplacementStatus.Error,
            ContentId = metadata?.ContentId ?? propertyRecord.ContentId,
            WorkContentId = metadata?.WorkContentId ?? propertyRecord.WorkContentId,
            ContentName = metadata?.ContentName ?? string.Empty,
            ContentType = metadata?.ContentType ?? string.Empty,
            Language = metadata?.Language ?? string.Empty,
            PropertyName = propertyRecord.PropertyName,
            ContentUrl = metadata?.ContentUrl ?? string.Empty,
            EditUrl = metadata?.EditUrl ?? string.Empty,
            ErrorMessage = errorMessage,
        };
    }

    private OfficeFile CreateReport(
        List<TwitterXLinkReplacementResultRow> resultRows,
        int candidatePropertyCount,
        int updatedContentCount,
        int updatedPropertyCount)
    {
        var dataSet = BuildReportDataSet(resultRows, candidatePropertyCount, updatedContentCount, updatedPropertyCount);
        var container = GetOrCreateContainer();
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture);
        var fileName = $"twitter-x-link-replacement-report_{timestamp}";

        using var excelStream = ExcelHelper.ExportDataSet(dataSet, CancellationToken);
        return MediaHelpers.SaveOfficeFile(excelStream, ".xlsx", fileName, string.Empty, container.ContentLink);
    }

    private DataSet BuildReportDataSet(
        List<TwitterXLinkReplacementResultRow> resultRows,
        int candidatePropertyCount,
        int updatedContentCount,
        int updatedPropertyCount)
    {
        var dataSet = new DataSet();
        var updatedRows = resultRows.Where(row => row.Status == TwitterXLinkReplacementStatus.Updated).ToList();
        var errorRows = resultRows.Where(row => row.Status == TwitterXLinkReplacementStatus.Error).ToList();

        var summary = new DataTable("Summary");
        summary.Columns.Add("Metric");
        summary.Columns.Add("Value");
        summary.Rows.Add("Generated (UTC)", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        summary.Rows.Add("Candidate properties scanned", candidatePropertyCount);
        summary.Rows.Add("Occurrences updated", updatedRows.Count);
        summary.Rows.Add("Error rows", errorRows.Count);
        summary.Rows.Add("Content items updated", updatedContentCount);
        summary.Rows.Add("Properties updated", updatedPropertyCount);
        dataSet.Tables.Add(summary);

        dataSet.Tables.Add(CreateResultsTable("All Results", resultRows));
        dataSet.Tables.Add(CreateResultsTable("Updated", updatedRows));
        dataSet.Tables.Add(CreateResultsTable("Errors", errorRows));
        return dataSet;
    }

    private static DataTable CreateResultsTable(string tableName, IEnumerable<TwitterXLinkReplacementResultRow> rows)
    {
        var table = new DataTable(tableName);
        table.Columns.Add("Status");
        table.Columns.Add("Content ID");
        table.Columns.Add("Work ID");
        table.Columns.Add("Content Name");
        table.Columns.Add("Content Type");
        table.Columns.Add("Language");
        table.Columns.Add("Property Name");
        table.Columns.Add("Occurrence #");
        table.Columns.Add("Content URL");
        table.Columns.Add("Edit URL");
        table.Columns.Add("Original Display Text");
        table.Columns.Add("Original Hyperlink URL");
        table.Columns.Add("Updated Display Text");
        table.Columns.Add("Updated Hyperlink URL");
        table.Columns.Add("Resolved From");
        table.Columns.Add("Rule Applied");
        table.Columns.Add("Original Anchor HTML");
        table.Columns.Add("Updated Anchor HTML");
        table.Columns.Add("Error Message");

        foreach (var row in rows.OrderBy(item => item.ContentName).ThenBy(item => item.PropertyName).ThenBy(item => item.OccurrenceIndex))
        {
            table.Rows.Add(
                row.Status.ToString(),
                row.ContentId,
                row.WorkContentId,
                row.ContentName,
                row.ContentType,
                row.Language,
                row.PropertyName,
                row.OccurrenceIndex,
                row.ContentUrl,
                row.EditUrl,
                row.OriginalDisplayText,
                row.OriginalHyperlinkUrl,
                row.UpdatedDisplayText,
                row.UpdatedHyperlinkUrl,
                row.ResolvedFrom,
                row.RuleApplied,
                row.OriginalAnchorHtml,
                row.UpdatedAnchorHtml,
                row.ErrorMessage);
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

    private static string BuildSummary(
        IReadOnlyCollection<TwitterXLinkReplacementResultRow> resultRows,
        int candidatePropertyCount,
        int updatedContentCount,
        int updatedPropertyCount)
    {
        var updatedRows = resultRows.Count(row => row.Status == TwitterXLinkReplacementStatus.Updated);
        var errorRows = resultRows.Count(row => row.Status == TwitterXLinkReplacementStatus.Error);
        return
            $"Scanned {candidatePropertyCount} candidate properties. Updated {updatedRows} occurrences across {updatedContentCount} content items and {updatedPropertyCount} properties. Errors: {errorRows}.";
    }

    private sealed class TwitterXLinkPropertyRecord
    {
        public int ContentId { get; init; }

        public int LanguageBranchId { get; init; }

        public int WorkContentId { get; init; }

        public string PropertyName { get; init; } = string.Empty;
    }

    private sealed class TwitterXLinkContentMetadata
    {
        public int ContentId { get; init; }

        public int WorkContentId { get; init; }

        public string ContentName { get; init; } = string.Empty;

        public string ContentType { get; init; } = string.Empty;

        public string Language { get; init; } = string.Empty;

        public string ContentUrl { get; init; } = string.Empty;

        public string EditUrl { get; init; } = string.Empty;
    }

    private sealed class ContentProcessResult
    {
        public ContentProcessResult(
            List<TwitterXLinkReplacementResultRow> rows,
            int updatedContents,
            int updatedProperties)
        {
            Rows = rows;
            UpdatedContents = updatedContents;
            UpdatedProperties = updatedProperties;
        }

        public List<TwitterXLinkReplacementResultRow> Rows { get; }

        public int UpdatedContents { get; }

        public int UpdatedProperties { get; }
    }
}

public sealed class TwitterXLinkReplacementResultRow
{
    public TwitterXLinkReplacementStatus Status { get; set; }

    public int ContentId { get; init; }

    public int WorkContentId { get; init; }

    public string ContentName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public string Language { get; init; } = string.Empty;

    public string PropertyName { get; init; } = string.Empty;

    public int OccurrenceIndex { get; init; }

    public string ContentUrl { get; init; } = string.Empty;

    public string EditUrl { get; init; } = string.Empty;

    public string OriginalDisplayText { get; init; } = string.Empty;

    public string OriginalHyperlinkUrl { get; init; } = string.Empty;

    public string UpdatedDisplayText { get; init; } = string.Empty;

    public string UpdatedHyperlinkUrl { get; init; } = string.Empty;

    public string OriginalAnchorHtml { get; init; } = string.Empty;

    public string UpdatedAnchorHtml { get; init; } = string.Empty;

    public string ResolvedFrom { get; init; } = string.Empty;

    public string RuleApplied { get; init; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;
}

public enum TwitterXLinkReplacementStatus
{
    Updated = 1,
    Error = 2,
}
