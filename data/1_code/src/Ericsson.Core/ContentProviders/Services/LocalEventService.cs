using EPiServer.Core;
using EPiServer.Core.Internal;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.ContentProviders.Models.Enum;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Services
{
    /// <summary>
    /// Service handle sync content of provider after cms global content has been changed
    /// </summary>
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient)]
    public class LocalEventService
    {
        private readonly IWebsiteLogger _logger;
        private readonly IContentCacheHandler _contentCacheHandler;
        private readonly NewsProviderManagerService _newsProviderManagerService;
        private readonly List<CreatedContentResult> _emptyResult = new(0);

        public LocalEventService(
            IContentCacheHandler contentCacheHandler,
            IWebsiteLogger logger,
            NewsProviderManagerService newsProviderManagerService)
        {
            _contentCacheHandler = contentCacheHandler;
            _logger = logger;
            _newsProviderManagerService = newsProviderManagerService;
        }

        #region Publish event

        /// <summary>
        /// Handle re-sync content of provider after cms global content has been published
        /// run with retry mechanism (retry 1 times)
        /// </summary>
        /// <param name="content">Published global content</param>
        /// <returns>true if re-sync run correctly (including retries time)</returns>
        public Task<bool> PublishedEventWithRetry(IContent content)
        {
            return ExecuteTaskWithWrapper(() => OnPublishedEvent(content));
        }

        /// <summary>
        /// Handle re-sync content of provider after cms global content has been published
        /// </summary>
        /// <param name="content">Published global content</param>
        /// <returns>content published result</returns>
        private async Task<List<CreatedContentResult>> OnPublishedEvent(IContent content)
        {
            switch (content)
            {
                case SiteSettingsPage settingsPage:
                    // only content under global can be copied to mini site, otherwise if content from mini site,  do nothing
                    if (ProviderContentHelper.ContentIsUnderGlobal(settingsPage))
                    {
                        return _emptyResult;
                    }

                    // if content provider is enable
                    if (!settingsPage.DisableProvider)
                    {
                        return await _newsProviderManagerService.PopulateProvidersSetting(settingsPage);
                    }

                    // otherwise, remove all existed provider
                    await _newsProviderManagerService.RemoveAllProvider(settingsPage);
                    return _emptyResult;

                case PageData page:
                    // if published page can not be copied to mini site => do nothing
                    if (!ProviderHelper.ShouldCheckChangeProvider(page, out _))
                    {
                        return _emptyResult;
                    }

                    // otherwise, raise remote event
                    return await _newsProviderManagerService.UpdateItemFromAllProvider(page);
            }

            return _emptyResult;
        }

        #endregion

        #region Created event

        /// <summary>
        /// Handle re-sync content of provider after cms global content has been published
        /// run with retry mechanism (retry 1 times)
        /// </summary>
        /// <param name="content">Published global content</param>
        /// <returns>true if re-sync run correctly (including retries time)</returns>
        public Task<bool> OnCreatedEventWithRetry(IContent content)
        {
            return Task.FromResult(false);
            //return ExecuteTaskWithWrapper(() => OnCreatedEvent(content));
        }

        private Task<List<CreatedContentResult>> OnCreatedEvent(IContent content)
        {
            if (!ProviderHelper.ShouldCheckChangeProvider(content, out var page))
            {
                return Task.FromResult(_emptyResult);
            }

            return _newsProviderManagerService.ContentCreatedFromAllProvider(page);
        }

        #endregion

        #region delete language event

        /// <summary>
        /// Handle re-sync content of provider after cms global content has removed language version
        /// run with retry mechanism (retry 1 times)
        /// </summary>
        /// <param name="content">Global content that has removed language version</param>
        /// <returns>true if re-sync run correctly (including retries time)</returns>
        public Task<bool> OnDeletedLanguageEventWithRetry(IContent content)
        {
            return ExecuteTaskWithWrapper(() => OnDeletedLanguageEvent(content));
        }

        /// <summary>
        /// Handle moved content of provider after cms global content has removed language version
        /// </summary>
        /// <param name="content">Global content that has removed language version</param>
        /// <returns>true if content is removed from provider</returns>
        private async Task<List<CreatedContentResult>> OnDeletedLanguageEvent(IContent content)
        {
            if (!ProviderHelper.ShouldCheckChangeProvider(content, out var page))
            {
                return _emptyResult;
            }

            return await _newsProviderManagerService.AddItemLanguageToAllProvider(page);
        }

        #endregion

        #region Moved event

        /// <summary>
        /// Handle re-sync content of provider after cms global content has been moved
        /// run with retry mechanism (retry 1 times)
        /// </summary>
        /// <param name="content">Moved global content</param>
        /// <param name="originalParentLink">Parent before moved</param>
        /// <returns>true if re-sync run correctly (including retries time)</returns>
        public Task<bool> OnMovedEventWithRetry(IContent content, ContentReference originalParentLink)
        {
            return ExecuteTaskWithWrapper(() => OnMovedEvent(content, originalParentLink));
        }

        /// <summary>
        /// Handle when content has been moved
        /// </summary>
        /// <param name="content">moved content</param>
        /// <param name="originalParentLink">origin parent, parent before moved</param>
        /// <returns>true if re-sync run correctly</returns>
        private async Task<List<CreatedContentResult>> OnMovedEvent(IContent content,
            ContentReference originalParentLink)
        {
            if (!ProviderHelper.ShouldCheckChangeProvider(content, out var page))
            {
                return _emptyResult;
            }

            return await _newsProviderManagerService.MoveItemFromAllProvider(page, originalParentLink);
        }

        #endregion

        private async Task<bool> ExecuteTaskWithWrapper(Func<Task<List<CreatedContentResult>>> action,
            int maxWaitMilliseconds = 30 * 1000)
        {
            var result = await ProviderTaskHelper.RunBackgroundQueueTask(async () =>
            {
                bool shouldRaiseEvent;
                try
                {
                    var results = await action();

                    if (results.All(m => m.IndexStatus != IndexStatus.Fail))
                    {
                        // sync provider when content changed is considered successfully if any content sync is success
                        shouldRaiseEvent = results.Any(m => m.ContentStatus == UpdateContentStatus.Updated);
                    }
                    else
                    {
                        _logger.Error(
                            $"NewsProvider only index content fail (content of provider still setup successfully) => reindex all provider in background after");

                        // index error will run internally in background
                        ResetIndex();

                        shouldRaiseEvent = results.Any(m => m.ContentStatus == UpdateContentStatus.Updated);
                    }
                }
                catch (Exception e)
                {
                    _logger.Error(e,
                        $"Retries fail many times, will restart all provider in background");
                    ResetAll();
                    // still raise to other instances
                    shouldRaiseEvent = true;
                }

                await Task.Delay(1000);

                return shouldRaiseEvent;
            }, maxWaitMilliseconds);

            return result;
        }

        #region reset provider area

        private static readonly object Locker = new();
        private static Task _resetIndexTask;
        private static Task _resetAllTask;

        private static readonly TimeSpan TimeToMergeEvent = TimeSpan.FromSeconds(30);
        private static CancellationTokenSource _ctsResetAll = new();
        private static CancellationTokenSource _ctsResetIndex = new();

        private void ResetAll()
        {
            if (!Monitor.TryEnter(Locker, TimeSpan.FromSeconds(10)))
            {
                _logger.Error("Can not access Locker");
                return;
            }

            try
            {
                // dispose and cancel to clear all reset index task, in next 30s, only latest task will run
                ResetCancelToken(ref _ctsResetIndex);
                _logger.Error($"Cancel other reset all task at {DateTime.UtcNow}");

                // cancel all index task, due to reset task will perform index as well
                ResetCancelToken(ref _ctsResetAll);
                _logger.Error($"Cancel other reset index task at {DateTime.UtcNow}");

                _resetAllTask = Task.Run(async () =>
                    {
                        _logger.Error($"Add reset all task at {DateTime.UtcNow}");
                        await Task.Delay(TimeToMergeEvent, _ctsResetAll.Token);
                        var startTime = DateTime.UtcNow;
                        _logger.Error($"Start reset all provider in background at {startTime}");

                        await ProviderTaskHelper.RunBackgroundQueueTask(() =>
                            _newsProviderManagerService.ResetAllProvider(), 1000 * 60 * 10);

                        var endTime = DateTime.UtcNow;
                        _logger.Error(
                            $"End reset all provider in background at {endTime} after {endTime - startTime}");
                        _resetAllTask.Dispose();
                        _resetAllTask = null;
                    },
                    _ctsResetAll.Token);
            }
            catch (TimeoutException timeoutException)
            {
                _logger.Error(timeoutException, "This task is cancel due to other reset all task");
            }
            catch (Exception e)
            {
                _logger.Error(e, "reset got error");
            }
            finally
            {
                Monitor.Exit(Locker);
            }
        }

        private void ResetIndex()
        {
            if (!Monitor.TryEnter(Locker, TimeSpan.FromSeconds(10)))
            {
                _logger.Error("Can not access Locker");
                return;
            }

            try
            {
                if (_resetAllTask != null)
                {
                    _logger.Error("A Reset All Provider is existed, skip reset index");
                    return;
                }

                // dispose and cancel to clear all old index task, in next 30s, only latest task will run
                ResetCancelToken(ref _ctsResetIndex);
                _logger.Error(
                    $"Add new reset index task, and cancel other reset index ResetIndex task at {DateTime.UtcNow}");

                _resetIndexTask = Task.Run(async () =>
                    {
                        await Task.Delay(TimeToMergeEvent, _ctsResetIndex.Token);
                        var startTime = DateTime.UtcNow;
                        _logger.Error($"Start reset index of provider in background at {startTime}");
                        await ProviderTaskHelper.RunBackgroundQueueTask(() =>
                            _newsProviderManagerService.ReIndexAllProvider(), 1000 * 60 * 10);
                        var endTime = DateTime.UtcNow;
                        _logger.Error(
                            $"End reset index of provider in background at {endTime} after {endTime - startTime}");

                        _resetIndexTask.Dispose();
                        _resetIndexTask = null;
                    },
                    _ctsResetIndex.Token);
            }
            catch (TimeoutException timeoutException)
            {
                _logger.Error(timeoutException, "This task is cancel due to other reset all or index task");
            }
            catch (Exception e)
            {
                _logger.Error(e, "reset index got error");
            }
            finally
            {
                Monitor.Exit(Locker);
            }
        }

        private void ResetCancelToken(ref CancellationTokenSource cancellationTokenSource)
        {
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
                cancellationTokenSource.Dispose();
            }

            cancellationTokenSource = new CancellationTokenSource();
        }

        #endregion
    }
}