using EPiServer.Find;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using Ericsson.Core;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Models.LatestNews;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Ericsson.Core.Services.Implementations.Caching;
using Language = EPiServer.Find.Language;

namespace Ericsson.Website.WebAPI.Services.LatestNews
{
    [ServiceConfiguration(typeof(ILatestNewsService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class LatestNewsService : ILatestNewsService
    {

        private readonly IClient _client;
        private readonly IWebsiteCache _websiteCache;
        private readonly ISettingRepository _settingRepository;
        private readonly ICdnSwitcher _cdnSwitcher;
        private readonly IGlobalizationService _globalizationService;
        private readonly IWebsiteLogger _websiteLogger;

        public LatestNewsService(IClient client, ICachingProviderFactory cachingProviderFactory, ISettingRepository settingRepository, ICdnSwitcher cdnSwitcher, IGlobalizationService globalizationService, IWebsiteLogger websiteLogger)
        {
            _client = client;
            _websiteCache = cachingProviderFactory.Create();
            _settingRepository = settingRepository;
            _cdnSwitcher = cdnSwitcher;
            _globalizationService = globalizationService;
            _websiteLogger = websiteLogger;
        }

        /// <summary>
        /// Get the news pages (including press releases) base on filters. This method is used by latest news page.
        /// </summary>
        /// <param name="requestCacheKey"></param>
        /// <param name="typeFilters">The type filter list. (1 = All Press Release & News, 2 = General Press Release, 3 = Regulatory Press Release, 4 = News Item).</param>
        /// <param name="queryText">The query text.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="locationTags">The location (market) tags.</param>
        /// <param name="language">The language.</param>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNum">The page number.</param>
        /// <returns></returns>
        public PagedResultModel<PublicContentPage> GetNewsPages(string requestCacheKey, IList<int> typeFilters, string queryText,
            IList<int> categoryTags, IList<int> locationTags,
            CultureInfo language, DateTime? fromDate = null, DateTime? toDate = null, int pageSize = 10,
            int pageNum = 1)
        {
            // Construct the cache key
            var cacheKey =
                $"FindHelper:{requestCacheKey}";
            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
                return result;

            // Construct query & build filters
            var query = _client.Search<PublicContentPage>(Language.None);

            if (!string.IsNullOrWhiteSpace(queryText))
                query = query.For(queryText);

            // Type filter contains 1 (default) means all press releases and news
            // Apply initial filter to filter press releases and news. Type filter will filter base on
            // content type tag first. If content type tag has not been setup in site settings, it will fallback to page type.
            var pressReleaseTag = _settingRepository.SiteSettings?.PressReleaseTag;
            var newsTag = _settingRepository.SiteSettings?.NewsItemTag;

            var pressReleaseFilter = pressReleaseTag != null
                ? _client.BuildFilter<PublicContentPage>().And(t => t.ContentTypeTag.ID.Match(pressReleaseTag.ID))
                : _client.BuildFilter<PublicContentPage>().And(t => t.MatchType(typeof(PressReleasePage)));

            var newsFilter = newsTag != null
                ? _client.BuildFilter<PublicContentPage>().And(t => t.ContentTypeTag.ID.Match(newsTag.ID))
                : _client.BuildFilter<PublicContentPage>().And(t => t.MatchType(typeof(NewsItemPage)));

            // If type filter does not contain 1 => apply type filter.
            if (typeFilters != null && typeFilters.Count > 0 && typeFilters.All(t => t != 1))
            {
                var filter = _client.BuildFilter<PublicContentPage>();

                // Type filter = 2 means general press release page (exclude press release page with regulatory = true)
                if (typeFilters.Any(t => t == 2))
                {
                    filter = filter.Or(t => pressReleaseFilter & !((PressReleasePage)t).IsRegulatory.Match("true"));
                }

                // Type filter = 3 means all regulatory press release
                if (typeFilters.Any(t => t == 3))
                {
                    filter = filter.Or(t => pressReleaseFilter & ((PressReleasePage)t).IsRegulatory.Match("true"));
                }

                // Type filter = 4 means all new pages
                if (typeFilters.Any(t => t == 4))
                {
                    filter = filter.Or(t => newsFilter);
                }

                query = query.Filter(t => filter);
            }
            else
            {
                query = query.Filter(t => pressReleaseFilter.Or(c => newsFilter));
            }


            // Add location filter & category tag filter
            var categoryTagsFilter = _client.BuildFilter<PublicContentPage>().BuildCategoryTagsFilter(categoryTags, false);
            query = query.Filter(t => categoryTagsFilter);

            if (locationTags != null && locationTags.Any())
            {
                var locationFilter = _client.BuildFilter<PublicContentPage>().BuildMarketTagFilter(locationTags);
                query = query.Filter(t => locationFilter);
            }

            // Add publish date filter
            if (fromDate.HasValue)
            {
                query = query.Filter(t => t.StartPublish.GreaterThan(fromDate.Value));
            }

            if (toDate.HasValue)
            {
                query = query.Filter(t => t.StartPublish.LessThan(toDate.Value));
            }

            query = query.AddCurrentSiteFilter();

            query = query.AddDefaultOrderAndPaging(pageSize, pageNum);

            result = query.GetPagedResultAllLanguage(pageSize, pageNum);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<PublicContentPage> GetNewsPages(LatestNewsRequest requestData, HttpContext context, bool isFromApi = false)
        {
            var cacheKey = PopulateAndCreateCacheKeyFromRequest(requestData, context, isFromApi);
            return GetDataFromFind(requestData, cacheKey);
        }

        public ListWithPagingModel<PublicContentModel> BuildApiModel(LatestNewsRequest requestData, HttpContext context, bool isFromApi = false, bool shouldCache = true)
        {
            try
            {
                var cacheKey = PopulateAndCreateCacheKeyFromRequest(requestData, context, isFromApi);

                ListWithPagingModel<PublicContentModel> model;
                if (shouldCache)
                {
                    if (_websiteCache.TryGet(cacheKey, out model))
                    {
                        return model;
                    }
                }

                var findResult = GetDataFromFind(requestData, cacheKey);
                model = findResult.ToApiModel(p=> ModelConversionHelper.ConvertPublicContentModel(p, true));
                model.Result = true;
                if (shouldCache)
                {
                    _websiteCache.Insert(cacheKey, model, _websiteCache.GetCacheEvictionPolicy());
                }

                return model;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "build model fail");
                return new ListWithPagingModel<PublicContentModel>()
                {
                    Result = false,
                    ErrorMessage = e.Message,
                    Data = Enumerable.Empty<PublicContentModel>()
                };
            }

        }

        protected PagedResultModel<PublicContentPage> GetDataFromFind(LatestNewsRequest requestData, string cacheKey)
        {
            var findResult = GetNewsPages(cacheKey, requestData.TypeIds, requestData.Query, requestData.CatIds, requestData.LocIds,
                ContentLanguage.PreferredCulture, requestData.FromDateTime, requestData.ToDateTime,
                requestData.PageSize, requestData.PageNum);
            return findResult;
        }

        protected string PopulateAndCreateCacheKeyFromRequest(LatestNewsRequest requestData, HttpContext context, bool isFromApi = true)
        {
            var requestCacheKey = new StringBuilder();
            requestCacheKey.Append(
                $"queryText:{requestData.Query}_pageSize:{requestData.PageSize}_pageNum:{requestData.PageNum}_language:{ContentLanguage.PreferredCulture.Name}:userMarket:{requestData.UserMarket}");

            requestData.LocIds = requestData.Locs.ParseIdList().OrderByDescending(m => m).ToList();
            _globalizationService.PopulateAutoLocationIfNeeded(requestData.LocIds, requestData.UserMarket);
            requestCacheKey.Append($"_locs:{FindQueryExtension.BuildKeyFromList(requestData.LocIds)}:disableLocationDetect:{requestData.DisableLocationDetect}");

            requestData.TypeIds = requestData.TypeFilters.ParseIdList().ToList();
            if (!isFromApi && !requestData.TypeIds.Any())
            {
                //populate default types on page load
                requestData.TypeIds = new List<int> { 1, 2, 3, 4 };
            }
            requestCacheKey.Append($"types:{FindQueryExtension.BuildKeyFromList(requestData.TypeIds)}");

            requestData.CatIds = requestData.Cats.ParseIdList().OrderByDescending(m => m).ToList();
            requestCacheKey.Append($"_cats:{FindQueryExtension.BuildKeyFromList(requestData.CatIds)}");

            var fromDateParam = StringHelpers.ParseDateTime(requestData.FromDate, Global.DateTimeFormats.DateFilterFormat);
            var toDateParam = StringHelpers.ParseDateTime(requestData.ToDate, Global.DateTimeFormats.DateFilterFormat);

            // Correct the range of From Date & To Date (From Date must be exactly the beginning of the day & To Date must be 1 second before the start of new day)
            requestData.FromDateTime = fromDateParam?.Date;
            requestData.ToDateTime = toDateParam?.AddDays(1).Date;

            requestCacheKey.Append($"_from{requestData.FromDateTime}:to{requestData.ToDateTime}");

            return requestCacheKey.ToString();
        }

    }
}
