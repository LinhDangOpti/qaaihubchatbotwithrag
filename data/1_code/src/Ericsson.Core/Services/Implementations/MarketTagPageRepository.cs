using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Services.Implementations
{
    public class MarketTagPageRepository : IMarketTagPageRepository
    {
        private readonly IWebsiteCache _websiteCache;
        private readonly ISettingRepository _settingRepository;
        private readonly ICdnSwitcher _cdnSwitcher;
        private readonly IContentLoader _contentLoader;
        private readonly IWebsiteLogger _logger;

        public MarketTagPageRepository(
            ICachingProviderFactory cachingProviderFactory,
            ISettingRepository settingRepository,
            ICdnSwitcher cdnSwitcher,
            IContentRepository contentLoader, IWebsiteLogger logger)
        {
            _websiteCache = cachingProviderFactory.Create();
            _settingRepository = settingRepository;
            _cdnSwitcher = cdnSwitcher;
            _contentLoader = contentLoader;
            _logger = logger;
        }

        public List<MarketTagPage> GetAllMarketsOfCurrentSite()
        {
            return GetAllMarketsByStartPage(ContentReference.StartPage);
        }

        public List<MarketTagPage> GetAllMarketsByStartPage(ContentReference startPageRef)
        {
            try
            {
                var cacheKey = $"GetAllMarketsBySite_{startPageRef.ID}";
                cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
                if (_websiteCache.TryGet<List<MarketTagPage>>(cacheKey, out var cachedResult))
                {
                    return cachedResult;
                }

                var siteSettingsPage = _settingRepository.GetSiteSettingsForSite(startPageRef);
                if (ContentReference.IsNullOrEmpty(siteSettingsPage.MarketTagContainer))
                {
                    return new List<MarketTagPage>();
                }

                // Exclude the market tag page that has children (the continent markets like "Asia", "Latin America", etc.)
                var allDescendentIds = _contentLoader
                    .GetDescendents(siteSettingsPage.MarketTagContainer).ToList();
                var marketPages = new List<MarketTagPage>();
                if (allDescendentIds.Any())
                {
                    var languageLoader = new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster());
                    var descendentItems = _contentLoader.GetPublishedItems(allDescendentIds, languageLoader)
                        .OfType<MarketTagPage>().ToList();
                    if (descendentItems.Any())
                    {
                        marketPages = descendentItems
                            .Where(m => descendentItems
                                .All(t => t.ParentLink.ID != m.ContentLink.ID))
                            .Distinct(new MarketTagPage.Comparer())
                            .OrderBy(t =>
                            {
                                // make sure global's always at top
                                var prefix = t.ContentLink.CompareToIgnoreWorkID(siteSettingsPage.GlobalMarketTagPage)
                                    ? "A"
                                    : "Z";
                                var orderString = $"{prefix}_{t.MarketName}";
                                return orderString;
                            })
                            .ToList();
                    }
                }
                // Insert value back to the cache, the markets cache depend on settings page & global market tag pages.
                _websiteCache.Insert(cacheKey, marketPages, _websiteCache.GetCacheEvictionPolicy(new[]
                {
                siteSettingsPage.MarketTagContainer
            }, new[]
                {
                siteSettingsPage.ContentLink
            }));

                return marketPages;
            }
            catch (Exception e)
            {
                _logger.Error(e, "get all market tag error");
                return new List<MarketTagPage>();
            }
        }

        public ContentReference GetSiteSpecificMarket(ContentReference startPageRef)
        {
            var siteSettingsPage = _settingRepository.GetSiteSettingsForSite(startPageRef);
            if (ContentReference.IsNullOrEmpty(siteSettingsPage.CurrentMarketTag))
            {
                return null;
            }

            return siteSettingsPage.CurrentMarketTag;
        }
    }
}
