using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using EPiServer.Core;
using Ericsson.Application.Contracts.Dtos;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Application.Contracts.rApp.Dto;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.WebApi.Controllers;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers;

public class RAppApiController : BaseApiController
{
    private readonly IFindHelper _findHelper;
    private readonly IWebsiteCache _websiteCache;
    private readonly IContentLanguageAccessor _contentLanguageAccessor;
    private readonly IRAppService _rAppService; 

    public RAppApiController(
        IFindHelper findHelper, 
        IContentLanguageAccessor contentLanguageAccessor,
        ICachingProviderFactory cachingProviderFactory, 
        IRAppService rAppService)
    {
        _contentLanguageAccessor = contentLanguageAccessor;
        _rAppService = rAppService;
        _findHelper = findHelper;
        _websiteCache = cachingProviderFactory.Create();
    }

    [Route("api/get-rapp-filters")]
    [HttpGet]
    [CacheHeadersFilter(ClientTimeSpan = 60)]
    public async Task<IActionResult> GetRAppFilters(string features)
    {
        var cacheKey = $"RAppApiController.GetRAppFilters_features:{features}";

        if (_websiteCache.Get(cacheKey) is ListResultDto<RAppFilterDto> cached)
            return Ok(cached);

        // ConvertQueryStringToProductFeatures returns a flat List<KVP<string,string>>.
        // Group by key to produce the List<KVP<string,List<string>>> required by GetFilteredRAppFiltersAsync.
        var rawFilters = ConvertQueryStringToProductFeatures(features);
        
        var filters = rawFilters?
            .GroupBy(f => f.Key)
            .Select(g => new KeyValuePair<string, List<string>>(g.Key, g.Select(v => v.Value).ToList()))
            .ToList();
        
        var result = await _rAppService.GetFilteredRAppFiltersAsync(filters);

        _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

        return Ok(result);
    }

    [Route("api/get-rapp-products")]
    [HttpGet]
    [CacheHeadersFilter(ClientTimeSpan = 60)]
    public async Task<IActionResult> GetRAppProducts(string query, string features, string sorting, string match, int pageSize = 12, 
        int pageNum = 1)
    {
        // Construct the cache key
        var cacheKey =
            $"RAppApiController.GetRAppProducts_sorting:{sorting}_match:{match}_pageSize:{pageSize}_pageNum:{pageNum}";

        if (!string.IsNullOrWhiteSpace(query))
        {
            cacheKey = $"{cacheKey}_query:{query}";
        }
        if (!string.IsNullOrWhiteSpace(features))
        {
            cacheKey = $"{cacheKey}_filters:{features}";
        }
        
        ListWithPagingModel<ProductModel> apiPageModel;
        
        if (_websiteCache.Get(cacheKey) is ListWithPagingModel<ProductModel> model)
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
            
            var rAppProductFilters = ConvertQueryStringToProductFeatures(features);
            
            var result = await _findHelper.GetRAppProduct(query, rAppProductFilters, sorting, match, pageSize, pageNum);
            
            apiPageModel = result.ToApiModel(ModelConversionHelper.ConvertProductPageForWebApi);
            apiPageModel.Result = true;
            
            // Insert value back to the cache with default expiry (on master cache key)
            _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
        }
        
        return Ok(apiPageModel);
    }

    private List<KeyValuePair<string, string>> ConvertQueryStringToProductFeatures(string features)
    {
        var result = new List<KeyValuePair<string, string>>();

        if (string.IsNullOrEmpty(features))
            return result;

        features = HttpUtility.UrlDecode(features);
        features = features.Replace("_", " ");

        var rAppProductFilters = StringHelpers.ConvertQueryStringToProductFeatures(features);

        return rAppProductFilters;
    }
    
}