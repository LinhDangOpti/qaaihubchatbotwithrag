using System;
using System.Web;
using EPiServer.Core;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebApi.Controllers
{
    public class MarketplaceApiController : BaseApiController
    {
        private readonly IMarketplaceService _marketplaceService;
        private readonly IFindHelper _findHelper;
        private readonly IWebsiteCache _websiteCache;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;

        public MarketplaceApiController(IMarketplaceService marketplaceService,
            IFindHelper findHelper,
            ICachingProviderFactory cachingProviderFactory,
            IContentLanguageAccessor contentLanguageAccessor)
        {
            _marketplaceService = marketplaceService;
            _websiteCache = cachingProviderFactory.Create();
            _findHelper = findHelper;
            _contentLanguageAccessor = contentLanguageAccessor;
        }

        [Route("api/getMarketplaceProductPage")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetMarketplaceProductPages(string query, string features,
            string sorting, string match, int pageSize = 12, int pageNum = 1)
        {
            // Construct the cache key
            var cacheKey =
                $"GenericListingController.GetMarketplaceProductPages_sorting:{sorting}_match:{match}_pageSize:{pageSize}_pageNum:{pageNum}";

            if (!string.IsNullOrWhiteSpace(query))
            {
                cacheKey = $"{cacheKey}_query:{query}";
            }
            if (!string.IsNullOrWhiteSpace(features))
            {
                cacheKey = $"{cacheKey}_filters:{features}";
            }

            ListWithPagingModel<MarketplaceProductModel> apiPageModel;

            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<MarketplaceProductModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                // Set culture of current thread
                try
                {
                    _contentLanguageAccessor.SetPreferredCulture("en");
                }
                catch (Exception)
                {
                    // Do nothing as this block is used to prevent exception.
                }

                if (!string.IsNullOrEmpty(features))
                {
                    features = HttpUtility.UrlDecode(features);

                    features = features.Replace("_", " ");
                }

                var productFeatures = StringHelpers.ConvertQueryStringToProductFeatures(features);

                var result = _findHelper.GetMarketplaceProduct(query, productFeatures, sorting, match, pageSize, pageNum);

                apiPageModel = result.ToApiModel(ModelConversionHelper.ConvertMarketplaceProductPageForWebApi);
                apiPageModel.Result = true;

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
            }

            return Ok(apiPageModel);
        }

        [Route("api/GetFeaturesForFilters")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetFeaturesForFilters(string filters)
        {
            if (!string.IsNullOrEmpty(filters))
            {
                filters = HttpUtility.UrlDecode(filters);

                filters = filters.Replace("_", " ");
            }

            var selectedFeatures = StringHelpers.ConvertQueryStringToProductFeatures(filters);

            var result = _marketplaceService.GetMarketplaceFeaturesForFilter(selectedFeatures);

            return Ok(result);
        }
    }
}