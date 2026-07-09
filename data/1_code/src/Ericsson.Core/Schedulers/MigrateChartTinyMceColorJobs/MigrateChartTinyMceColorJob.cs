using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using EnumsNET;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.MigrateChartTinyMceColorJobs;

[ScheduledPlugIn(GUID = "BB50C92C-B778-4200-9C7A-E69D38DD11A7",
    DisplayName = "Migrate Chart TinyMce Color Selector - customized",
    Description =
        "Migrate BartChart, DonutChartBlock, LineChartBlock, AreaChartBlock tiny mce Input chart parameter color mapping")]
public class MigrateChartTinyMceColorJob : EricssonBaseScheduleJob
{
    private static readonly TimeSpan TimeToKeepLog = TimeSpan.FromDays(365);
    public const string LogContainer = "A00182FE-6B1A-4F18-B709-90F29D5C717F";

    private readonly Dictionary<string, string> _mappingColorDictionary = new()
    {
        {"#4d97ed", "#0050ca"},
        {"#81baf3", "#48a8fa"},
        {"#b2d8f9", "#85ccff"},
        {"#0069c2", "#000082"},
    };

    private readonly IList<Type> _blockToMigrates = new List<Type>()
    {
        typeof(AreaChartBlock), typeof(BarChartBlock), typeof(DonutChartBlock), typeof(LineChartBlock)
    };

    private List<MigrateInfo> _migrateInfos = new();

    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IContentRepository _contentRepository;
    private readonly IWebsiteLogger _logger;

    public MigrateChartTinyMceColorJob(IContentRepository contentRepository,
        IContentTypeRepository contentTypeRepository, IWebsiteLogger logger)
    {
        _contentRepository = contentRepository;
        _contentTypeRepository = contentTypeRepository;
        _logger = logger;
        JobLogger = CommonLogger.GetLogger(LogContainer, TimeToKeepLog);
    }

    protected override string ExecuteInternal()
    {
        MigrateColorBlocks();

        _migrateInfos = _migrateInfos.OrderBy(i => i.MigrateData.TypeName).ThenBy(i => i.MigrateData.BlockId).ToList();
        var successItems = _migrateInfos.Where(i => i.MigrateStatus == MigrateStatus.Success).ToList();
        var errorItems = _migrateInfos.Where(i => i.MigrateStatus == MigrateStatus.Error).ToList();
        var noChangedItems = _migrateInfos.Where(i => i.MigrateStatus == MigrateStatus.None).ToList();

        var summaryData = @$"- Total Chart Blocks: {_migrateInfos.Count}, 
- Total migrated: {successItems.Count + errorItems.Count}
- Total Success: {successItems.Count}
- Total Error: {errorItems.Count}
- Total No Changed: {noChangedItems.Count}";
        
        SummaryMessage.AppendLine(summaryData)
            .AppendLine($"Success items: {successItems.Count}")
            .AppendLine(GetMigrateMessage(successItems))
            .AppendLine($"Error items: {errorItems.Count}")
            .AppendLine(GetMigrateMessage(errorItems))
            .AppendLine($"No Changed items: {noChangedItems.Count}");

        var message = SummaryMessage.ToString();
        JobLogger.WriteLog(message);
        
        if (!errorItems.Any())
        {
            return $"{summaryData} - {GetSummary()}";
        }
        {
            var errorMessage = string.Join("", errorItems.Select(i => $"<pre> - {i}</pre>"));
            throw new Exception($"Migrate contents has errors ({GetDownloadLink()}): <br> {errorMessage}");
        }

    }

    private void MigrateColorBlocks()
    {
        var migrateTypes = _contentTypeRepository.List()
            .Where(t => _blockToMigrates.Contains(t.ModelType)).ToList();

        if (!migrateTypes.Any())
        {
            return;
        }

        ThrowIfCancellationRequested();
        // go through 
        foreach (var migrateType in _blockToMigrates)
        {
            var migrateContentType = _contentTypeRepository.Load(migrateType);
            if (migrateContentType == null)
            {
                continue;
            }

            ThrowIfCancellationRequested();
            var migrateBlocks = _contentRepository.LoadContentsOfType(migrateType).OfType<SiteBlockData>().ToList();

            OnMessageChanged(
                $"Start migrate block type {migrateContentType.LocalizedName} with {migrateBlocks.Count} items");

            foreach (var migrateBlock in migrateBlocks)
            {
                ThrowIfCancellationRequested();
                MigrateBlock(migrateBlock);
            }
        }
    }

    private void MigrateBlock(SiteBlockData siteBlockData)
    {
        var contentSummary = GetContentSummary(siteBlockData);
        var migrateInfo = new MigrateInfo()
        {
            MigrateData = siteBlockData,
            MigrateStatus = MigrateStatus.None
        };
        _migrateInfos.Add(migrateInfo);
        ThrowIfCancellationRequested();
        try
        {
            if (!siteBlockData.Property.TryGetPropertyValue(nameof(AreaChartBlock.InputChartParameters),
                    out XhtmlString colorXhtmlStringProp))
            {
                return;
            }

            var originHtmlString = colorXhtmlStringProp.ToHtmlString();
            ThrowIfCancellationRequested();
            // replace all old color with new color
            var newStringColor = _mappingColorDictionary.Aggregate(originHtmlString,
                (current, mappedColor) => Regex.Replace(current, mappedColor.Key, mappedColor.Value,
                    RegexOptions.IgnoreCase, TimeSpan.FromSeconds(10)));

            if (newStringColor.Equals(originHtmlString))
            {
                migrateInfo.MigrateStatus = MigrateStatus.None;
                return;
            }

            // only update block if html has been changed
            var siteBlockDataWriteable = siteBlockData.CreateWritableClone() as SiteBlockData;

            siteBlockDataWriteable?.SetValue(nameof(AreaChartBlock.InputChartParameters),
                new XhtmlString(newStringColor));

            ThrowIfCancellationRequested();
            var savingResult = siteBlockDataWriteable.ModifiedContent(_ =>
            {
                siteBlockDataWriteable?.SetValue(nameof(AreaChartBlock.InputChartParameters),
                    new XhtmlString(newStringColor));
            }, out var errorMessage, true);
            if (savingResult)
            {
                migrateInfo.MigrateStatus = MigrateStatus.Success;
            }
            else
            {
                migrateInfo.MigrateStatus = MigrateStatus.Error;
                migrateInfo.Message = errorMessage;
            }

            OnMessageChanged($" - {contentSummary} : done");
        }
        catch (Exception e)
        {
            _logger.Error(e, $"Migrate block {contentSummary} got error");
            OnMessageChanged($" - {contentSummary} : error");
            migrateInfo.MigrateStatus = MigrateStatus.Error;
            migrateInfo.Message = e.Message;
        }
    }

    private static string GetContentSummary(SiteBlockData siteBlockData)
    {
        if (siteBlockData is not IContent blockContent)
        {
            return string.Empty;
        }

        return
            $"{blockContent.ContentLink} - '{(blockContent).Name} ({(siteBlockData as ILocalizable).Language.Name})' - {siteBlockData.TypeName}";
    }

    private string GetMigrateMessage(IList<MigrateInfo> migrateInfos)
    {
        var migrateMessages = new StringBuilder();
        foreach (var migrateInfo in migrateInfos)
        {
            migrateMessages.AppendLine($@"     - {migrateInfo.ToString()}");
        }

        return migrateMessages.ToString();
    }

    private class MigrateInfo
    {
        public SiteBlockData MigrateData { get; set; }

        public MigrateStatus MigrateStatus { get; set; }

        public string Message { get; set; }

        public override string ToString()
        {
            var contentInfo = $"{GetContentSummary(MigrateData)} : {MigrateStatus.AsString()}";

            if (!string.IsNullOrWhiteSpace(Message))
            {
                contentInfo += $" : {Message}";
            }

            return contentInfo;
        }
    }

    private enum MigrateStatus
    {
        None,
        Success,
        Error
    }
}