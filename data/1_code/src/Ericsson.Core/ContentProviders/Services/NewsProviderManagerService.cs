using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Initialization;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.ContentProviders.Models.Enum;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using Ericsson.Core.ContentProviders.Provider;
using Ericsson.Core.ContentProviders.Services.SettingServices;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Services
{
    /// <summary>
    /// Manage list new providers
    /// </summary>
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient)]
    public class NewsProviderManagerService
    {
        private readonly IWebsiteLogger _logger;
        private readonly IContentProviderManager _providerManager;
        private readonly IContentCacheVersion _contentCacheVersion;
        private readonly IContentRepository _contentRepository;
        private readonly INewsProviderSettingService _newsProviderSettingService;

        public NewsProviderManagerService(IWebsiteLogger logger,
            IContentProviderManager providerManager,
            IContentCacheVersion contentCacheVersion,
            IContentRepository contentRepository, INewsProviderSettingService newsProviderSettingService)
        {
            _logger = logger;
            _providerManager = providerManager;
            _contentCacheVersion = contentCacheVersion;
            _contentRepository = contentRepository;
            _newsProviderSettingService = newsProviderSettingService;
        }

        #region InitMinisiteProvider

        /// <summary>
        /// Initialize provider, provider will be inited when site is starting and remain in memory
        /// </summary>
        /// <param name="isOnSiteStart"></param>
        /// <returns></returns>
        public async Task InitializeProviderForMiniSite(bool isOnSiteStart = true)
        {
            try
            {
                var startTime = DateTime.UtcNow;
                Console.WriteLine(
                    $"Start initialize news provider for mini site at {startTime}");

                var siteDefinitions = ServiceLocator.Current.GetInstance<ISiteDefinitionRepository>();
                var allSites = siteDefinitions.List()
                    .Where(m => m.StartPage.ID != ProviderConstant.GlobalStartPageReference.ID);
                foreach (var site in allSites)
                {
                    await InitProviders(site, isOnSiteStart);
                }

                await RemoveNonExistedContentIndex();
                var endTime = DateTime.UtcNow;
                Console.WriteLine(
                    $"Initialize All Provider from {startTime} to {endTime} done after {endTime - startTime}");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        /// <summary>
        /// initialize provider base on mini site setting
        /// </summary>
        /// <param name="miniSite">mini site to initialize provider</param>
        /// <param name="isOnSiteStart">initialize while starting site</param>
        private async Task InitProviders(SiteDefinition miniSite, bool isOnSiteStart)
        {
            var settingsPage = _contentRepository.GetChildren<SiteSettingsPage>(miniSite.StartPage,
                new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).FirstOrDefault();
            var shouldIndex = !isOnSiteStart;
            if (isOnSiteStart)
            {
                // if on starting site, will use setting from setting page to determine index news provider or not
                shouldIndex = settingsPage?.EnableIndexOnStartSite ?? false;
            }

            if (settingsPage == null)
            {
                return;
            }

            var updatedProviders = ProviderSettingHelper.GetProviderMapping(settingsPage);
            foreach (var updatedProvider in updatedProviders)
            {
                await UpdateProviderWithRetry(updatedProvider, settingsPage, shouldIndex);
            }
        }

        #endregion


        #region Minisite setting change

        /// <summary>
        /// Create news provider content based on setting in specific site settings
        /// </summary>
        /// <param name="settingsPage">site setting to get provider settings</param>
        /// <returns>List provider created results</returns>
        public async Task<List<CreatedContentResult>> PopulateProvidersSetting(SiteSettingsPage settingsPage)
        {
            _logger.Information("Start update setting of newsprovider");
            var providerList = ProviderSettingHelper.GetProviderMapping(settingsPage).ToList();

            var allCreatedProviders = ProviderSettingHelper.GetAllNewsProviders(settingsPage).ToList();
            var initializedProviders = allCreatedProviders.Select(m => m.MappedProvider).ToList();
            // if language change=> update all provider
            var comparer = new MappedProviderComparer();

            var removeProviders = initializedProviders.Except(providerList, comparer).ToList();

            var removeProviderResults = (await Task.WhenAll(removeProviders.Select(RemoveProviderWithRetry))).ToList();

            var updatedProviders = ShouldRecreateProvider(settingsPage)
                ? providerList
                : providerList.Except(initializedProviders, comparer).ToList();

            var results = new List<CreatedContentResult>();
            foreach (var updatedProvider in updatedProviders)
            {
                results.Add(await UpdateProviderWithRetry(updatedProvider, settingsPage, true));
            }

            results.AddRange(removeProviderResults);
            ProviderHelper.TriggerContentVersionUpdateAfterTime(seconds: 30);

            return results.ToList();
        }

        #endregion

        #region Global item change

        public async Task<List<CreatedContentResult>> MoveItemFromAllProvider(PageData page,
            ContentReference originalParentLink)
        {
            var result = await RunProviderUpdate(page,
                m => m.ContentProviderService.UpdateContentOnMoved(page, originalParentLink));
            return result;
        }

        /// <summary>
        /// Update cloned item of all providers
        /// </summary>
        /// <param name="page">page to update</param>
        /// <returns></returns>
        public async Task<List<CreatedContentResult>> UpdateItemFromAllProvider(PageData page)
        {
            var result = await RunProviderUpdate(page, m => m.ContentProviderService.UpdateContentUpdated(page));
            return result;
        }

        /// <summary>
        /// Update mapped parent of created item of all providers, if needed
        /// </summary>
        /// <param name="page">page to update</param>
        /// <returns></returns>
        public async Task<List<CreatedContentResult>> ContentCreatedFromAllProvider(PageData page)
        {
            var result = await RunProviderUpdate(page,
                m => m.ContentProviderService.ClearParentCacheOfCreatedContent(page));
            return result;
        }

        /// <summary>
        /// Add language to item of all providers
        /// </summary>
        /// <param name="page">page to update</param>
        /// <returns></returns>
        public async Task<List<CreatedContentResult>> AddItemLanguageToAllProvider(PageData page)
        {
            var result = await RunProviderUpdate(page, m => m.ContentProviderService.OnAddLanguageContent(page));
            return result;
        }

        #endregion

        #region private

        public bool ShouldRecreateProvider(SiteSettingsPage settingsPage)
        {
            if (_newsProviderSettingService.LanguageIsUpdated(settingsPage.ContentLink.ID, out _)
                || _newsProviderSettingService.IsAvailableTypeUpdate(settingsPage.ContentLink.ID, out _)
                || _newsProviderSettingService.MarketTagIsUpdate(settingsPage.ContentLink.ID, out _))
            {
                _newsProviderSettingService.UpdateNewsProviderSetting(settingsPage.ContentLink.ID, settingsPage);
                return true;
            }

            return false;
        }

        private Task<CreatedContentResult> UpdateProviderWithRetry(IMappedProvider providerModel,
            SiteSettingsPage settingsPage, bool shouldIndex)
        {
            return UpdateProvider(providerModel, settingsPage, shouldIndex).RunWithRetry();
        }

        private Task<CreatedContentResult> UpdateProvider(IMappedProvider providerModel, SiteSettingsPage settingsPage,
            bool shouldIndex)
        {
            var providerKey = providerModel.GetProviderKey();

            try
            {
                var result = new CreatedContentResult()
                {
                    ContentStatus = UpdateContentStatus.None
                };
                if (_providerManager.ProviderMap.GetProvider(providerKey) is NewsContentProvider
                    existNewsContentProvider)
                {
                    return existNewsContentProvider.ContentProviderService.ResetOrCreateCurrentProvider();
                }

                var provider = new NewsContentProvider(providerModel, settingsPage.ContentLink.ID);
                _providerManager.ProviderMap.AddProvider(provider);
                if (shouldIndex)
                {
                    return provider.ContentProviderService.ResetOrCreateCurrentProvider();
                }

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                _logger.Error(e, $"Update Provider {providerKey} error");
                throw;
            }
        }

        /// <summary>
        /// Remove news providers of specific site settings
        /// run with retries = 2
        /// </summary>
        /// <param name="removeProviders">Settings that included provider settings</param>
        /// <returns>Remove providers results</returns>
        private Task<CreatedContentResult> RemoveProviderWithRetry(IMappedProvider removeProviders)
        {
            return RemoveProvider(removeProviders).RunWithRetry();
        }

        /// <summary>
        /// Remove news providers of specific site settings
        /// </summary>
        /// <param name="removeProviders">Settings that included provider settings</param>
        /// <returns>Remove providers results</returns>
        private Task<CreatedContentResult> RemoveProvider(IMappedProvider removeProviders)
        {
            var providerKey = removeProviders?.GetProviderKey();
            try
            {
                return _providerManager.ProviderMap.GetProvider(providerKey) is not NewsContentProvider
                    newsContentProvider
                    ? CreatedContentResult.FromEmpty
                    : RemoveProvider(newsContentProvider);
            }
            catch (Exception e)
            {
                _logger.Error(e, $"Remove provider {providerKey} error");
                throw;
            }
        }

        /// <summary>
        /// Remove specific news provider
        /// </summary>
        /// <param name="provider">provider need to remove from memory</param>
        /// <returns>Removed provider result</returns>
        private async Task<CreatedContentResult> RemoveProvider(NewsContentProvider provider)
        {
            var result = await provider.ContentProviderService.ClearCurrentProvider();
            _providerManager.ProviderMap.RemoveProvider(provider.ProviderKey);
            return result;
        }

        /// <summary>
        /// Run handler to update provider after setting is changed, 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="updateAction"></param>
        /// <param name="triggerCacheInSecondsAfter"></param>
        /// <param name="shouldRetryOnfail"></param>
        /// <param name="runSync">should run 1 by 1</param>
        /// <returns></returns>
        private async Task<List<CreatedContentResult>> RunProviderUpdate(PageData page,
            Func<NewsContentProvider, Task<CreatedContentResult>> updateAction, int triggerCacheInSecondsAfter = 30,
            bool shouldRetryOnfail = true, bool runSync = true)
        {
            var initializedProviders = ProviderSettingHelper.GetAllNewsProviders();
            var resultUpdate = new List<CreatedContentResult>();
            var updateHandler = shouldRetryOnfail
                ? (m) => updateAction(m).RunWithRetry()
                : updateAction;
            if (runSync)
            {
                foreach (var provider in initializedProviders)
                {
                    var providerResult = await updateHandler(provider);
                    resultUpdate.Add(providerResult);
                }
            }
            else
            {
                resultUpdate = (await Task.WhenAll(initializedProviders
                    .Select(m => updateHandler(m)))).ToList();
            }


            ProviderHelper.TriggerContentVersionUpdateAfterTime(seconds: triggerCacheInSecondsAfter);
            return resultUpdate.ToList();
        }

        /// <summary>
        /// remove all invalid index of content provider, which somehow are not removed when provider is deleted
        /// </summary>
        /// <returns></returns>
        public Task RemoveNonExistedContentIndex()
        {
            try
            {
                var allNewsProviders = ProviderSettingHelper.GetAllNewsProviders();

                // getting all new providers keys that been created based on all mini site setting page
                var providerKeys = allNewsProviders.Select(m => m.ProviderKey).ToList();

                if (providerKeys.Any())
                {
                    var findClient = ServiceLocator.Current.GetInstance<IClient>();
                    var itemToRemoveFilter = findClient.BuildFilter<PageData>().And(m =>
                        m.IsContentInNewsProvider().Match(true));

                    // filter out all news provider that has been removed or not exist in any site settings of any mini site
                    // mean that content doesn't use any more
                    itemToRemoveFilter = itemToRemoveFilter.And(m => !m.ContentLink.ProviderName.In(providerKeys));
                    var totalUnusedItems = findClient.Search<PageData>()
                        .Filter(itemToRemoveFilter).Count();
                    var removeSuccess = true;
                    if (totalUnusedItems > 0)
                    {
                        var unusedList = findClient.Delete<PageData>(itemToRemoveFilter);
                        removeSuccess = unusedList.Ok;
                    }

                    _logger.Error(
                        $"NewsProvider remove non-existed index is-success: {removeSuccess}; total removed: {totalUnusedItems} with provider keys: {string.Join(", ", providerKeys)}");
                }
            }
            catch (Exception e)
            {
                _logger.Error(e, "RemoveNonExistedContentIndex error");
            }

            return Task.CompletedTask;
        }

        #endregion

        #region Bulk update providers

        /// <summary>
        /// re-index all provider of special setting pages
        /// </summary>
        /// <param name="settingsPage"></param>
        /// <returns></returns>
        public async Task ReIndexAllProvider(SiteSettingsPage settingsPage = null)
        {
            var allProvider = ProviderSettingHelper.GetAllNewsProviders(settingsPage);
            foreach (var contentProvider in allProvider)
            {
                await contentProvider.ContentProviderService.ResetOrCreateCurrentProvider();
            }
        }

        /// <summary>
        /// remove all provider includes index of special setting page, if setting is null all providers of all sites will be removed
        /// </summary>
        /// <param name="settingsPage">special setting page</param>
        /// <returns></returns>
        public async Task RemoveAllProvider(SiteSettingsPage settingsPage = null)
        {
            ProviderHelper.ProviderLogger.Value.Error(
                $"Start remove all provider of instance id {ContentProviderEventInitialization.InstanceIdentify}, setting page {settingsPage?.ContentLink?.ID}");
            var allProvider = ProviderSettingHelper.GetAllNewsProviders(settingsPage);
            foreach (var contentProvider in allProvider)
            {
                await contentProvider.ContentProviderService.ClearCurrentProvider();
            }
        }

        /// <summary>
        /// Reset all provider, all provider will be re-created again, re-index as well
        /// </summary>
        /// <returns></returns>
        public async Task ResetAllProvider(int resetAfterMilliseconds = 0)
        {
            if (resetAfterMilliseconds > 0)
            {
                await Task.Delay(resetAfterMilliseconds);
            }

            var startTime = DateTime.UtcNow;
            ProviderHelper.ProviderLogger.Value.Error(
                $"Start reset all provider of instance id {ContentProviderEventInitialization.InstanceIdentify} at {startTime}");
            var allProvider = ProviderSettingHelper.GetAllNewsProviders();
            var disposeProviderTask = allProvider.Select(RemoveProvider);
            await Task.WhenAll(disposeProviderTask);
            await InitializeProviderForMiniSite(false);
            var endTime = DateTime.UtcNow;
            ProviderHelper.ProviderLogger.Value.Error(
                $"End reset all provider of instance id {ContentProviderEventInitialization.InstanceIdentify} at {endTime} after {endTime - startTime}");
        }

        #endregion
    }
}