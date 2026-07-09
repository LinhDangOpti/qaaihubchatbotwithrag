using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Cache;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.ContentProviders.Services.Validations
{
    /// <summary>
    /// Content market tag validator, check if content market tag is valid in current provider or not
    /// </summary>
    [ServiceConfiguration(typeof(IContentValidate))]
    public class MarketTagValidate : IContentValidate
    {
        private readonly ISettingRepository _settingRepository;
        private readonly IContentCacheKeyCreator _cacheKeyCreator;
        private readonly IObjectInstanceCache _instanceCache;
        private readonly IContentRepository _contentRepository;

        public MarketTagValidate(IContentRepository contentRepository, IObjectInstanceCache instanceCache, IContentCacheKeyCreator cacheKeyCreator, ISettingRepository settingRepository)
        {
            _contentRepository = contentRepository;
            _instanceCache = instanceCache;
            _cacheKeyCreator = cacheKeyCreator;
            _settingRepository = settingRepository;
        }

        public bool IsValidate(IContent content, INewsProviderSetting newsProviderSetting)
        {
            return content is PageData page && MarketTagIsValid(page, newsProviderSetting.AvailableMarketsReferences);
        }

        /// <summary>
        /// check if current content has valid market tags in current provider or not
        /// </summary>
        /// <param name="pageData">content need to check</param>
        /// <param name="availableMarketReferences">provider available market tags</param>
        /// <returns>true if content has valid tags</returns>
        private bool MarketTagValidForContent(PageData pageData,
            ICollection<ContentReference> availableMarketReferences)
        {
            if (pageData is not PublicContentPage page)
            {
                return false;
            }

            if (availableMarketReferences?.Any() != true)
            {
                return true;
            }
            var pageMarkets = page.MarketVisible ?? new List<ContentReference>();
            // if page market tags has any tag that is selected in provider setting => return true
            if (availableMarketReferences.Intersect(pageMarkets).Any())
            {
                return true;
            }
            
            var allTagsPages = GetGlobalMarketTags()
                .GroupBy(m => m.ParentLink).ToDictionary(m => m.Key.ID, m => m.ToList());

            // due to nested level (a market tag page can include many children market tags)
            // using recursive to get all tags pages ids under a node
            List<ContentReference> GetAllTagOfMarketRefs(ContentReference marketTag)
            {
                var result = new List<ContentReference>()
                {
                    marketTag
                };
                if (!allTagsPages.TryGetValue(marketTag.ID, out var childrenTag))
                {
                    return result;
                }
                childrenTag.ForEach(item =>
                {
                    var childItems = GetAllTagOfMarketRefs(item.ContentLink);
                    result.AddRange(childItems.Where(m => !result.Contains(m)));
                });
                return result;
            }
            // get all market tags ids that under selected market tags of provider
            var allTagOfSettings = availableMarketReferences.SelectMany(GetAllTagOfMarketRefs);
            
            // using recursive to get all market tags ids that under current content market tags
            var allTagsOfPage = pageMarkets.SelectMany(GetAllTagOfMarketRefs);

            // page is valid if market tags or child market tags match any market tags or child market tags of provider 
            return allTagOfSettings.Intersect(allTagsOfPage).Any();
        }

        /// <summary>
        /// Check if page data includes any language version has valid market tags 
        /// </summary>
        /// <param name="pageData">page need to check</param>
        /// <param name="availableMarketReferences">available market tags of provider</param>
        /// <returns>true if any page language version has valid market tags</returns>
        private bool MarketTagIsValid(PageData pageData, ICollection<ContentReference> availableMarketReferences)
        {
            try
            {
                if (MarketTagValidForContent(pageData, availableMarketReferences))
                {
                    return true;
                }

                // page is valid if any language version has valid market tag
                foreach (var lang in pageData.ExistingLanguages.Where(m => !m.Equals(pageData.Language)))
                {
                    var pagesLang = pageData.GetPageLanguage(lang.Name);
                    if (MarketTagValidForContent(pagesLang, availableMarketReferences))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception e)
            {
                LogManager.GetLogger(typeof(MarketTagValidate)).Error("News Content provider error", e);
                return false;
            }
        }

        /// <summary>
        /// Get all available global market tags
        /// </summary>
        /// <returns></returns>
        private IEnumerable<MarketTagPage> GetGlobalMarketTags()
        {
            var globalTagCacheKey = $"global_cache_market_tags";
            if (_instanceCache.TryGet<IList<MarketTagPage>>(globalTagCacheKey, ReadStrategy.Immediate,
                    out var marketTags))
            {
                return marketTags;
            }
            marketTags = new List<MarketTagPage>();
            var globalSetting = _settingRepository.GetSiteSettingsForSite(ProviderConstant.GlobalStartPageReference);
            if (!ContentReference.IsNullOrEmpty(globalSetting?.MarketTagContainer))
            {
                // collect all descendants market tag page of global market tag container
                var allTagIds = _contentRepository.GetDescendents(globalSetting!.MarketTagContainer).ToList();
                if (allTagIds.Any())
                {
                    marketTags = _contentRepository.GetItems(allTagIds,
                        new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).OfType<MarketTagPage>().ToList();
                }

            }
            // cache global market tags to memory in order to reduce hit to database 
            _instanceCache.Insert(globalTagCacheKey, marketTags, new CacheEvictionPolicy(new[] { _cacheKeyCreator.VersionKey }));

            return marketTags;
        }
    }
}
