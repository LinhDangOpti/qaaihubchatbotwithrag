using EPiServer.Find;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Models.TagPage;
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

namespace Ericsson.Website.WebAPI.Services.TagPage
{
    [ServiceConfiguration(typeof(ITagPageService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class TagPageService : ITagPageService, IRequestCacheKeyBuilder<TagPageRequest>
    {
        private readonly IClient _client;
        private readonly IWebsiteCache _websiteCache;
        private readonly ISettingRepository _settingRepository;
        private readonly ICdnSwitcher _cdnSwitcher;
        private readonly IWebsiteLogger _websiteLogger;

        public TagPageService(IClient client, ICachingProviderFactory cachingProviderFactory, ISettingRepository settingRepository, ICdnSwitcher cdnSwitcher, IWebsiteLogger websiteLogger)
        {
            _client = client;
            _websiteCache = cachingProviderFactory.Create();
            _settingRepository = settingRepository;
            _cdnSwitcher = cdnSwitcher;
            _websiteLogger = websiteLogger;
        }

        public ListWithPagingModel<PublicContentModel> BuildApiModel(TagPageRequest tagPageRequest, bool shouldCache = true)
        {
            try
            {
                var requestCacheKey = PopulateAndCreateCacheKeyFromRequest(tagPageRequest);
                if (shouldCache && _websiteCache.TryGet<ListWithPagingModel<PublicContentModel>>(requestCacheKey, out var apiData))
                {
                    return apiData;
                }
                var findData = GetRelatedTagsContent(requestCacheKey, tagPageRequest.PageSize, tagPageRequest.PageNum,
                    tagPageRequest.TypeIds, tagPageRequest.LocIds, tagPageRequest.CategoryId);

                apiData = findData.ToApiModel(x => ModelConversionHelper.ConvertPublicContentPageForWebApi(x));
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

        public PagedResultModel<PublicContentPage> GetRelatedTagsContent(string requestCacheKey, int pageSize, int pageNum, IList<int> contentTypeTags, IList<int> locationTags, int categoryId)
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

                var query = _client.Search<PublicContentPage>(Language.None);
                if (categoryId > 0)
                {
                    query = query.FilterCategoryTags(new List<int>() { categoryId });
                }

                query = query.FilterContentTypeTags(contentTypeTags)
                    .FilterMarketTags(locationTags)
                    .AddCurrentSiteFilter()
                    .AddDefaultOrderAndPaging(pageSize, pageNum);

                result = query.GetPagedResultAllLanguage(pageSize, pageNum);
                // Insert result to the cache with default policy (expired on new content publish).
                _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

                return result;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "get related tags content fail");
                return new PagedResultModel<PublicContentPage>();
            }

        }

        public string PopulateAndCreateCacheKeyFromRequest(TagPageRequest requestData)
        {
            var commonCacheKey = requestData.GetCommonCacheKey();
            var requestCacheKey = new StringBuilder(commonCacheKey);
            var locationKeys = requestData.GetLocationKey();
            requestCacheKey.Append(locationKeys);

            if (string.IsNullOrWhiteSpace(requestData.Types))
            {
                requestData.TypeIds = _settingRepository.SiteSettings.TagPageContentTypeContainer?.Items?.Any() == true
                    ? _settingRepository.SiteSettings.TagPageContentTypeContainer.Items.Select(m => m.ContentLink.ID).ToList()
                    : new List<int>();
            }
            else
            {
                requestData.TypeIds = requestData.Types.ParseIdList().OrderByDescending(m => m).ToList();

            }
            requestCacheKey.Append($"_types:{FindQueryExtension.BuildKeyFromList(requestData.TypeIds)}");

            requestCacheKey.Append($"_catId:{requestData.CategoryId}");

            return requestCacheKey.ToString();
        }
    }
}
