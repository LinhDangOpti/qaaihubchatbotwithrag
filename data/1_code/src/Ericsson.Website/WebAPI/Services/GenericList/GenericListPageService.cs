using EPiServer.Find;
using EPiServer.ServiceLocation;
using Ericsson.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Models.GenericList;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Ericsson.Website.WebAPI.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ericsson.Core.Services.Implementations.Caching;

namespace Ericsson.Website.WebAPI.Services.GenericList
{
    [ServiceConfiguration(typeof(IGenericListingService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class GenericListingService : IGenericListingService
    {
        private readonly IClient _client;
        private readonly IWebsiteCache _websiteCache;
        private readonly ICdnSwitcher _cdnSwitcher;
        private readonly IWebsiteLogger _websiteLogger;

        public GenericListingService(IClient client, ICachingProviderFactory cachingProviderFactory, ICdnSwitcher cdnSwitcher, IWebsiteLogger websiteLogger)
        {
            _client = client;
            _websiteCache = cachingProviderFactory.Create();
            _cdnSwitcher = cdnSwitcher;
            _websiteLogger = websiteLogger;
        }

        public ListWithPagingModel<PublicContentModel> BuildApiModel(GenericListingRequest genericListingRequest, GenericListPage genericListPage, bool shouldCache = true)
        {
            try
            {
                var requestCacheKey = PopulateAndCreateCacheKeyFromRequest(genericListingRequest, genericListPage);
                if (shouldCache && _websiteCache.TryGet<ListWithPagingModel<PublicContentModel>>(requestCacheKey, out var apiData))
                {
                    return apiData;
                }
                var findData = SearchData(requestCacheKey,
                    -1, genericListPage.ContentTypeTags?.Select(t => t.ID).ToList(),
                    genericListPage.ContentInternalTags?.Select(t => t.ID).ToList(),
                    genericListingRequest.CatIds,
                    genericListingRequest.LocIds,
                    genericListingRequest.Query,
                    genericListPage.EnablePodcastRss,
                    genericListingRequest.PageSize,
                    genericListingRequest.PageNum,
                    genericListingRequest.FromDateTime,
                    genericListingRequest.ToDateTime);

                apiData = findData.ToApiModel(x => ModelConversionHelper.ConvertPublicContentPageForWebApi(x, genericListPage.CanShowPreambleListedItems));
                apiData.Result = true;

                if (shouldCache)
                {
                    _websiteCache.Insert(requestCacheKey, apiData, _websiteCache.GetCacheEvictionPolicy());
                }

                return apiData;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "build api model fail");
                return ListWithPagingModel<PublicContentModel>.ErrorResult(e.Message);
            }
        }

        public PagedResultModel<PublicContentPage> SearchData(GenericListingRequest genericListingRequest, GenericListPage curentPage)
        {
            try
            {
                var requestCacheKey = PopulateAndCreateCacheKeyFromRequest(genericListingRequest, curentPage);
                var findData = SearchData(requestCacheKey,
                    -1, curentPage.ContentTypeTags?.Select(t => t.ID).ToList(),
                    curentPage.ContentInternalTags?.Select(t => t.ID).ToList(),
                    genericListingRequest.CatIds,
                    genericListingRequest.LocIds,
                    genericListingRequest.Query,
                    curentPage.EnablePodcastRss,
                    genericListingRequest.PageSize,
                    genericListingRequest.PageNum,
                    genericListingRequest.FromDateTime,
                    genericListingRequest.ToDateTime);
                return findData;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "Search data error");
                return new PagedResultModel<PublicContentPage>();
            }
        }

        public PagedResultModel<PublicContentPage> SearchData(string requestCacheKey, int rootNodeId, IList<int> contentTypeTags, IList<int> contentInternalTags,
            IList<int> categoryTags, IList<int> locationIds, string searchText, bool enablePodcastRss, int pageSize = 5, int pageNum = 1,
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                // Construct cache key base on method's parameters
                var cacheKey =
                    $"FindHelper.GetRelatedTagContent_{requestCacheKey}";
                // Try to get value from the cache.
                cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
                if (_websiteCache.TryGet<PagedResultModel<PublicContentPage>>(cacheKey, out var result))
                {
                    return result;
                }

                // Construct query & build filters
                var query = _client.Search<PublicContentPage>(Language.None);

                // Add search text
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    // Remove all quotation marks if any
                    var cleanedText = searchText.Replace("\"", "");

                    //Wrap in quotation marks for exact phrase search
                    query = query.For($"\"{cleanedText}\"");
                }

                query = query.FilterRootNode(rootNodeId)
                    .FilterContentTypeTags(contentTypeTags)
                    .FilterContentInternalTags(contentInternalTags)
                    .FilterCategoryTags(categoryTags)
                    .FilterMarketTags(locationIds)
                    .FilterContentInDateRange(fromDate, toDate)
                    .AddCurrentSiteFilter();

                query = query.Filter(t => !t.MatchType(typeof(ProductPage)) | !((ProductPage)t).CanonicalLink.Exists());

                if (enablePodcastRss)
                {
                    query = query.PodcastFilter();
                }

                query = query.AddDefaultOrderAndPaging(pageSize, pageNum);

                result = query.GetPagedResultAllLanguage(pageSize, pageNum);

                // Insert result to the cache with default policy(expired on new content publish).
                _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

                return result;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "search generic page fail");
                return new PagedResultModel<PublicContentPage>();
            }
        }

        public string PopulateAndCreateCacheKeyFromRequest(GenericListingRequest requestData, GenericListPage genericListPage)
        {
            var commonCacheKey = requestData.GetCommonCacheKey();
            var requestCacheKey = new StringBuilder(commonCacheKey);
            if (genericListPage.DisplayLocationFilter)
            {
                var locationKeys = requestData.GetLocationKey();
                requestCacheKey.Append(locationKeys);
            }
            else
            {
                requestData.LocIds = new List<int>();
                requestCacheKey.Append($"_locIds:");
            }

            requestData.CatIds = genericListPage.DisplayCategoryFilter
                ? requestData.Cats.ParseIdList().OrderByDescending(m => m).ToList()
                : new List<int>();
            requestCacheKey.Append($"_catIds:{FindQueryExtension.BuildKeyFromList(requestData.CatIds)}");

            if (genericListPage.DisplayPublishDateFilter)
            {
                var fromDateParam = StringHelpers.ParseDateTime(requestData.FromDate, Global.DateTimeFormats.DateFilterFormat);
                var toDateParam = StringHelpers.ParseDateTime(requestData.ToDate, Global.DateTimeFormats.DateFilterFormat);

                // Correct the range of From Date & To Date (From Date must be exactly the beginning of the day & To Date must be 1 second before the start of new day)
                requestData.FromDateTime = fromDateParam?.Date;
                requestData.ToDateTime = toDateParam?.AddDays(1).Date;
            }
            requestCacheKey.Append($"_from{requestData.FromDateTime}:to{requestData.ToDateTime}");

            var contentTypeTagIds = genericListPage.ContentTypeTags?.Select(t => t.ID).ToList();
            requestCacheKey.Append($"_types:{FindQueryExtension.BuildKeyFromList(contentTypeTagIds)}");

            var contentInternalTagIds = genericListPage.ContentInternalTags?.Select(t => t.ID).ToList();
            requestCacheKey.Append($"_contentInternalIds:{FindQueryExtension.BuildKeyFromList(contentInternalTagIds)}");

            requestCacheKey.Append($"_enableRss:{genericListPage.EnablePodcastRss}");

            return requestCacheKey.ToString();
        }
    }
}
