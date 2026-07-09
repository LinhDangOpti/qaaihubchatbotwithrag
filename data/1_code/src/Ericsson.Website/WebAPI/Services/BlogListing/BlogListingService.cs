using EPiServer.Find;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Models.BlogListing;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Ericsson.Website.WebAPI.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Core;
using EPiServer.Find.Cms;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;

namespace Ericsson.Website.WebAPI.Services.BlogListing
{
    [ServiceConfiguration(typeof(IBlogListingService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class BlogListingService : IBlogListingService
    {
        private readonly IClient _client;
        private readonly IWebsiteCache _websiteCache;
        private readonly ISettingRepository _settingRepository;
        private readonly ICdnSwitcher _cdnSwitcher;
        private readonly IWebsiteLogger _websiteLogger;

        private static readonly SemaphoreSlim SemaphoreSlimGetAllContributors = new(1, 1);

        public BlogListingService(IWebsiteLogger websiteLogger, ICdnSwitcher cdnSwitcher,
            ISettingRepository settingRepository, ICachingProviderFactory cachingProviderFactory, IClient client)
        {
            _websiteLogger = websiteLogger;
            _cdnSwitcher = cdnSwitcher;
            _settingRepository = settingRepository;
            _websiteCache = cachingProviderFactory.Create();
            _client = client;
        }


        public ListWithPagingModel<PublicContentModel> BuildApiModel(BlogListingRequest blogListingRequest,
            bool shouldCache = true)
        {
            try
            {
                var cacheKey = PopulateAndCreateCacheKeyFromRequest(blogListingRequest);
                if (shouldCache &&
                    _websiteCache.TryGet<ListWithPagingModel<PublicContentModel>>(cacheKey, out var model))
                {
                    return model;
                }

                var findData = GetBlogPosts(cacheKey, blogListingRequest.RootPageId, blogListingRequest.PageSize,
                    blogListingRequest.PageNum, blogListingRequest.Query, blogListingRequest.CatIds,
                    blogListingRequest.ContentTypeTagIds, blogListingRequest.AuthorIds, blogListingRequest.LocIds);

                model = findData.ToApiModel(p => ModelConversionHelper.ConvertPublicContentModel(p));
                model.Result = true;
                if (shouldCache)
                {
                    _websiteCache.Insert(cacheKey, model, _websiteCache.GetCacheEvictionPolicy());
                }

                return model;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "search blog data error");
                return ListWithPagingModel<PublicContentModel>.ErrorResult(e.Message);
            }
        }

        public PagedResultModel<PublicContentPage> GetBlogPosts(string requestCacheKey, int rootNodeId, int pageSize,
            int pageNum, string queryText, IList<int> categoryTags, IList<int> contentTypeTags, IList<int> authorTags,
            IList<int> marketTags)
        {
            // Construct cache key base on method's parameters
            var cacheKey =
                $"FindHelper.GetBlogPosts_{requestCacheKey}";

            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.TryGet<PagedResultModel<PublicContentPage>>(cacheKey, out var result))
                return result;

            var query = rootNodeId > 0
                ? _client.Search<BlogPostPage>(Language.None).FilterRootNode(rootNodeId)
                : _client.Search<PublicContentPage>(Language.None);

            if (!string.IsNullOrWhiteSpace(queryText))
                query = query.For(queryText);

            // Build filters
            query = query.FilterCategoryTags(categoryTags)
                .FilterContentTypeTags(contentTypeTags)
                .FilterMarketTags(marketTags)
                .AddCurrentSiteFilter()
                .AddDefaultOrderAndPaging(pageSize, pageNum);

            if (authorTags?.Any() == true)
            {
                query = query.Filter(t => _client.BuildFilter<BlogPostPage>().BuildAuthorTagsFilter(authorTags));
            }

            result = query.GetPagedResultAllLanguage(pageSize, pageNum);

            // Insert result to the cache with default policy (expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<PublicContentPage> GetBlogPosts(BlogListingRequest blogListingRequest)
        {
            try
            {
                var cacheKey = PopulateAndCreateCacheKeyFromRequest(blogListingRequest);
                var findData = GetBlogPosts(cacheKey, blogListingRequest.RootPageId, blogListingRequest.PageSize,
                    blogListingRequest.PageNum, blogListingRequest.Query, blogListingRequest.CatIds,
                    blogListingRequest.ContentTypeTagIds, blogListingRequest.AuthorIds, blogListingRequest.LocIds);
                return findData;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "search blog data error");
                return new PagedResultModel<PublicContentPage>();
            }
        }

        public string PopulateAndCreateCacheKeyFromRequest(BlogListingRequest requestData)
        {
            var commonCacheKey = requestData.GetCommonCacheKey();
            var requestCacheKey = new StringBuilder(commonCacheKey);
            requestCacheKey.Append($"_channel:{requestData.Channel}");
            //populate default user market if channel != referral
            var autoDetectLocation = requestData.Channel?.Equals("referral") != true;
            var locationKeys = requestData.GetLocationKey(autoDetectLocation);
            requestCacheKey.Append(locationKeys);

            requestCacheKey.Append($"_rootId:{requestData.RootPageId}");

            requestData.CatIds = requestData.Cats.ParseIdList().OrderByDescending(m => m).ToList();
            requestCacheKey.Append($"_cats:{FindQueryExtension.BuildKeyFromList(requestData.CatIds)}");


            requestData.AuthorIds = requestData.Authors.ParseIdList().OrderByDescending(m => m).ToList();
            requestCacheKey.Append($"_authors:{FindQueryExtension.BuildKeyFromList(requestData.AuthorIds)}");

            var blogPostTagId = _settingRepository.SiteSettings?.BlogTag?.ID;
            requestCacheKey.Append($"_tagTypes:{blogPostTagId}");

            if (blogPostTagId > 0)
            {
                requestData.ContentTypeTagIds = new List<int>() {blogPostTagId.Value};
            }

            return requestCacheKey.ToString();
        }

        public async Task<List<ContributorDetail>> GetOrSetAllContributors(ContentReference contributorRootId,
            string language)
        {
            try
            {
                if (contributorRootId.IsNullOrEmpty())
                {
                    _websiteLogger.Information("contributor rootId is null or empty");
                    return [];
                }
                
                var cacheKey = GetContributorCacheKey(contributorRootId, language);
                
                //first check in cache, if exist then return immediately
                if (_websiteCache.TryGet<List<ContributorDetail>>(cacheKey, out var authors))
                {
                    _websiteLogger.Information($"Found data in cached: {cacheKey} - {authors.Count}");
                    return authors;
                }

                //otherwise, processing getting content from find
                _websiteLogger.Information($"No cache for {cacheKey} found, populating cache data");

                authors = await GetAllContributorsWithLock(contributorRootId, language);
                return authors;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, $"Get all contributors error {contributorRootId} - {language}");
                return [];
            }
        }

        /// <summary>
        /// Because multiple requests can access the resource concurrently,
        /// we need to prevent other threads from running the expensive operation simultaneously.
        /// Only a single thread should be allowed to execute the operation at a time,
        /// using a semaphore to enforce this constraint
        /// </summary>
        /// <param name="rootAuthorId"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        private async Task<List<ContributorDetail>> GetAllContributorsWithLock(ContentReference rootAuthorId,
            string language)
        {
            try
            {
                var cacheKey = GetContributorCacheKey(rootAuthorId, language);
                // only allow one task to get contents from find
                await SemaphoreSlimGetAllContributors.WaitAsync(TimeSpan.FromSeconds(30));

                // check if cache exist, other task already populated
                if (_websiteCache.TryGet(cacheKey, out List<ContributorDetail> authors))
                {
                    _websiteLogger.Information(
                        $"Found data in cached after other tasks was populate contributors: {cacheKey} - {authors.Count}");
                    return authors;
                }

                var results = new List<ContributorDetail>();

                var pageNumber = 1;
                const int pageSize = 1000;
                while (true)
                {
                    _websiteLogger.Information($"Get contributors p:{pageNumber} - s:{pageSize}");
                    var pagingResult = await GetContributors(rootAuthorId, language, pageNumber, pageSize);
                    results.AddRange(pagingResult.Items);
                    pageNumber++;
                    if (pagingResult.Total <= results.Count)
                    {
                        break;
                    }
                }

                authors = results.OrderBy(s => s.Name)
                    .ThenBy(s => s.Id).DistinctBy(s => s.Id).ToList();

                _websiteCache.Insert(cacheKey, authors,
                    _websiteCache.GetCacheEvictionPolicy([rootAuthorId], []));

                return authors;
            }
            finally
            {
                SemaphoreSlimGetAllContributors.Release();
            }
        }

        private string GetContributorCacheKey(ContentReference rootAuthorId, string language)
        {
            return $"_all_contributors-root:{rootAuthorId}_language:{language}";
        }

        private async Task<PagingModel<ContributorDetail>> GetContributors(ContentReference contributorRootId, string language,
            int pageNumber, int pageSize)
        {
            _websiteLogger.Information($"Get contributors for -r:{contributorRootId}-l:{language}-p:{pageNumber}-s:{pageSize} ");
            var results = await _client.Search<ContributorPage>()
                .WithAncestor(contributorRootId)
                .Filter(s =>
                    s.Language.Name.Match(language) | (!s.ExistingLanguages().Match(language) &
                                                       s.IsMasterLanguageBranch.Match(true)))
                .CurrentlyPublished()
                .ExcludeDeleted()
                .FilterOnReadAccess()
                .Select(s => new ContributorDetail
                {
                    Name = s.Heading ?? s.Name,
                    Id = s.ContentLink.ID
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .GetResultAsync();

            return new PagingModel<ContributorDetail>
            {
                Items = results,
                Total = results.TotalMatching,
                PageNumber = pageNumber,
                PageSize = pageSize,
            };
        }
    }
}