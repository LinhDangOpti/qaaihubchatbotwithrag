using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.ViewModels.Entities;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.AkamaiCachePurgingJobs
{
    [ScheduledPlugIn(
        GUID = JobId,
        DisplayName = "Purge updated content's cache - customized")]
    public class AkamaiCachePurgingJobs : EricssonBaseScheduleJobAsync
    {
        private const string JobId = "9D965569-B875-405D-B95B-35F658D9E00D";
        private readonly ICacheToBePurgedService _cacheToBePurgedService;
        private readonly IWebsiteLogger _logger;
        private readonly IContentLoader _contentLoader;
        private readonly ICfCacheService _cfCacheService;
        private readonly IContentCacheVersion _contentCacheVersion;
        private readonly List<string> _errorMessage = new();

        public AkamaiCachePurgingJobs(
            ICacheToBePurgedService service,
            IWebsiteLogger logger,
            IContentLoader contentLoader,
            ICfCacheService cfCacheService, IContentCacheVersion contentCacheVersion)
        {
            IsStoppable = true;
            _cacheToBePurgedService = service;
            _logger = logger;
            _contentLoader = contentLoader;
            _cfCacheService = cfCacheService;
            _contentCacheVersion = contentCacheVersion;
            JobLogger = CommonLogger.GetLogger(JobId, TimeSpan.FromHours(1));
        }

        private async Task CheckDelayAndFilterAkamaiJob(List<CacheToBePurgedReadModel> cacheToBePurgeds,
            DateTime jobStartAt)
        {
            var maxWaitingSeconds = 30;
            var latestUpdateItem = cacheToBePurgeds.Max(m => m.CreatedDate) ?? jobStartAt;
            // wait maximum 30s after last item is published to make sure items area indexed by find
            var waitingToDatetime = latestUpdateItem.AddSeconds(maxWaitingSeconds);

            if (waitingToDatetime > jobStartAt)
            {
                _logger.Information($"Akamai job need to wait for indexing");
                // get all items are published same time with last published item, 5s buffer
                var lastPublishedTimeWithBuffer = latestUpdateItem.AddSeconds(-5);
                var totalItemsPublishedAlongWithLastItem =
                    cacheToBePurgeds.Count(m => m.CreatedDate >= lastPublishedTimeWithBuffer);
                // when last published items are more than 20, will clear next schedule execute, current jobs will clear now substract 30s
                if (totalItemsPublishedAlongWithLastItem > 20)
                {
                    var last30SecondsFromJobStart = jobStartAt.AddSeconds(-maxWaitingSeconds);
                    var itemsWillBeMovedToNextJob = cacheToBePurgeds
                        .Where(m => m.CreatedDate < last30SecondsFromJobStart).ToList();
                    _logger.Information(
                        $"totalItemsPublishedAlongWithLastItem {totalItemsPublishedAlongWithLastItem} is more than 20 so, these items {string.Join("|", itemsWillBeMovedToNextJob.Select(m => m.ContentId))}");
                    cacheToBePurgeds = cacheToBePurgeds.Except(itemsWillBeMovedToNextJob).ToList();
                }
                else
                {
                    // time wait for last publish item has been indexd by find, maximum waiting is 30s
                    if (waitingToDatetime > jobStartAt)
                    {
                        var waitTime = waitingToDatetime - jobStartAt;
                        _logger.Information($"Akamai job need to wait {waitTime} for indexing job to be ready");
                        await Task.Delay(waitTime);
                    }
                }
            }

            var purgeIds = cacheToBePurgeds.Where(m => m.ContentId.HasValue).Select(m => m.ContentId.Value).ToList();
            var noneIndexedIds = GetNonIndexedItemIds(purgeIds);
            // filter items that are ready existed on Find Index
            cacheToBePurgeds = cacheToBePurgeds
                .Where(itemInDb => itemInDb.ContentId == null
                                   || noneIndexedIds.All(indexId => indexId != itemInDb.ContentId)).ToList();

            _logger.Information(
                $"These items will be clear cache {string.Join("|", cacheToBePurgeds.Select(m => m.ContentId.HasValue ? m.ContentId.ToString() : m.ContentUrl))}");
        }

        private List<int> GetNonIndexedItemIds(List<int> purgeIds)
        {
            try
            {
                if (!purgeIds.Any())
                {
                    return [];
                }

                var lastJobExecutionUtc = ServiceLocator.Current.GetInstance<IScheduledJobRepository>()
                    .Get(ScheduledJobId)
                    .LastExecution.AddSeconds(-10);

                var client = ServiceLocator.Current.GetInstance<IClient>();
                var nonIndexedItems = client.Search<PageData>()
                    .Filter(m => m.Changed.Before(lastJobExecutionUtc))
                    .Filter(m => m.ContentLink.ID.In(purgeIds))
                    .Take(1000)
                    .GetContentResult()
                    .Select(m => m.ContentLink.ID)
                    .ToList();

                return nonIndexedItems;
            }
            catch (Exception e)
            {
                var message = $"Get non index content from find error :{e.Message}";
                _logger.Error(e, message);
                return [];
            }
        }

        protected override async Task<string> ExecuteAsync()
        {
            OnStatusChanged($"Clear outdated data...");
            await _cacheToBePurgedService.DeleteOutdatedRecordsAsync();

            OnStatusChanged($"Getting data...");
            var jobStartAt = DateTime.UtcNow.AddSeconds(1);

            // get all items which area published before job starts
            var cacheToBePurgeds = await _cacheToBePurgedService.GetAsync(new GetCacheToBePurgedParams()
            {
                CreatedToUtc = jobStartAt
            });
            if (!cacheToBePurgeds.Any())
            {
                return "No items to be purged";
            }

            var urlToBePurgeds = new HashSet<string>();
            for (var i = 0; i < cacheToBePurgeds.Count; i++)
            {
                ThrowIfCancellationRequested();

                OnStatusChanged($"Transforming data: {i + 1}/{cacheToBePurgeds.Count}...");
                var item = cacheToBePurgeds[i];
                if (!string.IsNullOrEmpty(item.ContentUrl))
                {
                    urlToBePurgeds.Add(item.ContentUrl);
                }
                else if (item.ContentId.HasValue)
                {
                    if (!_contentLoader.TryGet(new ContentReference(item.ContentId.Value), out PageData content))
                    {
                        continue;
                    }

                    var urlsToBePurged = content.GetCdnPurgeUrls();
                    if (urlsToBePurged.Any())
                    {
                        urlsToBePurged.ForEach(t => urlToBePurgeds.Add(t));
                    }
                }
            }

            List<string> contentsToBePurged = new();
            contentsToBePurged.AddRange(urlToBePurgeds);
            OnStatusChanged(
                $"Start sending purge request for {contentsToBePurged.Count} items. The job can not be canceled at this point...");
            var purgeResults =
                await _cfCacheService.PurgeUrlsAsync(urlToBePurgeds.Select(x => new Uri(x)).ToCfUriHashSet());
            await _cacheToBePurgedService.DeleteAsync(cacheToBePurgeds.Select(x => x.Id));
            
            _contentCacheVersion.UpdateVersion();
            OnStatusChanged($"Clearing purged items in database...");
            var summary = new StringBuilder()
                .AppendLine("Job information:")
                .AppendLine($"- Total items to be purged: {urlToBePurgeds.Count}");
            if (!purgeResults.Success)
            {
                summary.AppendLine($" - Purge errors:");
                foreach (var purgeResultsError in purgeResults.Errors)
                {
                    summary.AppendLine($"  - [{purgeResultsError.Code}] - {purgeResultsError.Message}");
                    _errorMessage.Add($"{purgeResultsError.Code}-{purgeResultsError.Message}");
                }
            }
            
            ThrowIfCancellationRequested();
            JobLogger.WriteLog(summary.ToString());
            ThrowIfErrors(_errorMessage, GetDownloadLink());
            return GetSummary();
        }

    }
}