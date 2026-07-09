using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Logging;
using EPiServer.PlugIn;
using EPiServer.Security;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Schedulers.ChartBlockColorRemoveJob.Models;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.ChartBlockColorRemoveJob;

[ScheduledPlugIn(DisplayName = "Chart blocks remove color - customized",
    Description = "Remove color from existing chart blocks",
    GUID = "3A72BAA4-9717-4346-9BD6-C2F4C6524803")]
public class ChartBlockColorRemoveJob : EricssonBaseScheduleJob
{
    private readonly IContentRepository _contentRepository;
    private readonly IContentTypeRepository _contentTypeRepository;

    private List<JobResult> _results = new();


    public ChartBlockColorRemoveJob(IContentRepository contentRepository,
        IContentTypeRepository contentTypeRepository)
    {
        _contentRepository = contentRepository;
        _contentTypeRepository = contentTypeRepository;
        JobLogger = CommonLogger.GetLogger(timeToKeepLog: TimeSpan.FromDays(7));
    }

    protected override string ExecuteInternal()
    {
        using var contentCache = new ContentCacheScope();
        contentCache.SlidingExpiration = TimeSpan.Zero;

        var listChartBlockType = _contentTypeRepository.List()
            .Where(contentType => contentType?.ModelType?.IsAssignableTo(typeof(IChartBlock)) == true).ToList();
        var contentRefByLangs = ContentTypeHelpers.GetContentRefGroupByLang(listChartBlockType);

        // Get contents from all languages
        foreach (var contentRef in contentRefByLangs)
        {
            ThrowIfCancellationRequested();

            var batches = contentRef.ContentReferences.Chunk(1000);
            foreach (var batch in batches)
            {
                ThrowIfCancellationRequested();
                var contents = _contentRepository.GetItems(batch, new CultureInfo(contentRef.Language)).ToList();

                foreach (var content in contents)
                {
                    ThrowIfCancellationRequested();

                    // Verify and update contents
                    if (content is IChartBlock {IsColorUpdated: false} chartBlock)
                    {
                        OnMessageChanged($"Processing content {content.ContentLink.ID}", isImmediately: true);
                        var clone = ((ContentData) content).CreateWritableClone();
                        var cleanResult = RemoveColorStyleFromHtml(chartBlock.InputChartParameters);
                        if (clone is IChartBlock cloneChartBlock)
                        {
                            if (cleanResult.HasCleaned)
                            {
                                cloneChartBlock.InputChartParameters = new XhtmlString(cleanResult.CleanedHtml);
                            }
                            
                            // Update flag for existing block 
                            cloneChartBlock.IsColorUpdated = true;
                        }
                        
                        // Save modified content to database and add to result
                        _results.Add(SaveContentIntoDatabase(clone as IContent, contentRef.Language));
                    }
                }
            }
        }

        CreateResultFile();

        return GetSummary();
    }

    private RemoveResult RemoveColorStyleFromHtml(XhtmlString data)
    {
        string colorPattern = @"(?<!-)\bcolor\s*:\s*[^;]+;?";
        string emptyStylePattern = @"\s*style\s*=\s*""\s*""";
        
        if (data == null || data.IsEmpty)
        {
            return new RemoveResult();
        }
        
        var html = data.ToHtmlString();

        // Skip if regex is not match
        if (!Regex.IsMatch(html, colorPattern, RegexOptions.IgnoreCase | RegexOptions.Compiled))
        {
            return new RemoveResult();
        }


        // Regex to remove only `color:` but NOT `background-color`
        var cleanedHtml = Regex.Replace(
            html,
            colorPattern,
            "",
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );

        // Also remove empty style=""
        cleanedHtml = Regex.Replace(
            cleanedHtml,
            @"\s*style\s*=\s*""\s*""",
            "",
            RegexOptions.Compiled
        );

        return new RemoveResult()
        {
            HasCleaned = true,
            CleanedHtml = cleanedHtml
        };
    }

    private JobResult SaveContentIntoDatabase(IContent content, string language)
    {
        var result = new JobResult()
        {
            ContentId = content.ContentLink.ID,
            Language = language,
            Message = string.Empty
        };
        try
        {
            OnMessageChanged($"Saving content {content.ContentLink.ID}", isImmediately: true);
            _contentRepository.Save(content, SaveAction.Publish, AccessLevel.NoAccess);
            result.IsCompleted = true;
        }
        catch (Exception e)
        {
            Logger.Error($"Error saving content {content.ContentLink.ID}: {e.Message}");
            result.IsCompleted = false;
            result.Message = e.Message;
        }
        return result;
    }

    private void CreateResultFile()
    {
        var result = _results.OrderBy(x => x.ContentId).ToList();
        JobLogger.WriteLog(JsonConvert.SerializeObject(result, Formatting.Indented));
    }
}