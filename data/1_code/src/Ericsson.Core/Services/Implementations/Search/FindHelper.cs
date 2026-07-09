using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.Services.Interfaces.Search;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Find.UnifiedSearch;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.EpiFinds;

namespace Ericsson.Core.Services.Implementations.Search
{
    /// <summary>
    /// Implementation of IFindHelper interface. This class provides helper methods for search & filtering with EPiServer Find.
    /// </summary>
    /// <seealso cref="IFindHelper" />
    public partial class FindHelper : IFindHelper
    {
        #region Variables

        /// <summary>
        /// The search client
        /// </summary>
        private readonly IClient _client;

        /// <summary>
        /// The website cache instance
        /// </summary>
        private readonly IWebsiteCache _websiteCache;

        /// <summary>
        /// Content repository instance
        /// </summary>
        private readonly IContentRepository _contentRepository;

        /// <summary>
        /// Setting repository instance
        /// </summary>
        private readonly ISettingRepository _settingRepository;

        private readonly IMarketplaceBadgeService _marketplaceBadgeService;
        private readonly ICdnSwitcher _cdnSwitcher;

        #endregion

        public FindHelper(
            IClient client,
            IContentRepository contentRepository,
            ISettingRepository settingRepository,
            IMarketplaceBadgeService marketplaceBadgeService,
            ICdnSwitcher cdnSwitcher,
            ICachingProviderFactory cachingProviderFactory)
        {
            _client = client;
            _contentRepository = contentRepository;
            _settingRepository = settingRepository;
            _marketplaceBadgeService = marketplaceBadgeService;
            _cdnSwitcher = cdnSwitcher;
            _websiteCache = cachingProviderFactory.Create();
        }

        #region Public methods

        /// <summary>
        /// Invokes the generic method of this instance with supplied method name, generic type and arguments.
        /// </summary>
        /// <param name="methodName">Name of the method.</param>
        /// <param name="genericType">The generic method type parameter.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns></returns>
        public object InvokeGenericMethod(string methodName, string genericType, object[] arguments)
        {
            var method = typeof(FindHelper).GetMethod(methodName);
            var type = Type.GetType(genericType);
            if (method != null && type != null)
            {
                var genericMethod = method.MakeGenericMethod(type);
                return genericMethod.Invoke(this, arguments);
            }

            return null;
        }

        /// <inheritdoc />
        /// <summary>
        /// Gets the related blog posts from find index base on category, topic & hash tags.
        /// The blog posts are sorted by publish date desc.
        /// </summary>
        /// <param name="rootNodeId">The id of the root node.</param>
        /// <param name="currentPageId">The id of the current page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="marketSelected">Market selected.</param>
        /// <param name="hashTags">The hash tags.</param>
        /// <param name="marketList">The list of globalization markets.</param>
        /// <param name="language">The language.</param>
        /// <returns></returns>
        public PagedResultModel<BlogPostPage> GetRelatedBlogPosts(int rootNodeId, int currentPageId, int pageSize,
            IList<int> categoryTags,
            IList<string> hashTags, IList<int> marketList, int marketSelected, CultureInfo language)
        {
            // Construct cache key base on method's parameters
            var cacheKey =
                $"FindHelper.GetRelatedBlogs_rootNodeId:{rootNodeId}_currentPageId:{currentPageId}_pageSize:{pageSize}_language:{(language?.Name)}";

            if (categoryTags != null && categoryTags.Count > 0)
            {
                cacheKey += "_categoryTags:";
                cacheKey += string.Join(",", categoryTags);
            }

            if (hashTags != null && hashTags.Count > 0)
            {
                cacheKey += "_hashTags:";
                cacheKey += string.Join(",", hashTags);
            }

            if (marketList != null && marketList.Count > 0)
            {
                cacheKey += "_marketList:";
                cacheKey += string.Join(",", marketList);
            }

            cacheKey += $"_marketSelected:{marketSelected}";

            var categoryRate = _settingRepository.SiteSettings.CategoryRate > 0
                ? _settingRepository.SiteSettings.CategoryRate
                : 1;
            cacheKey += $"_categoryRate:{categoryRate}";

            var marketRate = _settingRepository.SiteSettings.MarketRate > 0
                ? _settingRepository.SiteSettings.MarketRate
                : 1;
            cacheKey += $"_marketRate:{marketRate}";

            var marketRateSelected = _settingRepository.SiteSettings.MarketRateSelected > 0
                ? _settingRepository.SiteSettings.MarketRateSelected
                : 1;
            cacheKey += $"_marketRateSelected:{marketRateSelected}";

            var dateRate = _settingRepository.SiteSettings.DateRate > 0 ? _settingRepository.SiteSettings.DateRate : 1;
            cacheKey += $"_dateRate:{dateRate}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<BlogPostPage> result)
                return result;

            // Search in all languages.
            var query = _client.Search<BlogPostPage>(Language.None);

            // Build filters
            if (rootNodeId != 0)
                query = query.Filter(t => BuildRootNodeFilter<BlogPostPage>(rootNodeId));

            var tagFilter = _client.BuildFilter<BlogPostPage>();

            if (categoryTags != null && categoryTags.Any())
            {
                tagFilter = tagFilter.Or(t => BuildCategoryTagsFilter<BlogPostPage>(categoryTags, false));
            }

            if (hashTags != null && hashTags.Any())
            {
                tagFilter = tagFilter.Or(t => BuildHashTagsFilter(hashTags));
            }

            query = query.Filter(t => tagFilter);

            var mergeMarketList = new List<int>();
            if (marketList != null)
            {
                foreach (var market in marketList)
                {
                    mergeMarketList.Add(market);
                }
            }
            mergeMarketList.Add(marketSelected);
            mergeMarketList = mergeMarketList.Distinct().ToList();

            if (mergeMarketList.Any())
                query = query.Filter(t => BuildLocationTagFilter<BlogPostPage>(mergeMarketList));

            // Exclude current blog post page from query.
            query = ExcludeCurrentPageFilter(query, currentPageId);

            query = AddCurrentSiteFilter(query);

            // Filter out the only master language branch to avoid duplicate in returned items
            query = query.Filter(p => p.IsMasterLanguageBranch.Match(true));

            //Boosting for Find filter
            if (categoryTags != null && categoryTags.Any())
            {
                foreach (var categoryId in categoryTags)
                {
                    query = query.BoostMatching(x => x.ContentTags.MatchContained(t => t.ID, categoryId), categoryRate);
                }
            }

            if (marketList != null && marketList.Any())
            {
                foreach (var market in marketList)
                {
                    query = query.BoostMatching(x => x.MarketVisible.MatchContained(t => t.ID, market), marketRate);
                }
            }

            query = query.BoostMatching(x => x.MarketVisible.MatchContained(t => t.ID, marketSelected),
                marketRateSelected);

            query = query.BoostMatching(t => t.StartPublish.After(DateTime.Now.AddYears(-1)), dateRate);

            query = AddDefaultOrderAndPagingBoosting(query, pageSize, 1);

            result = GetPagedResultAllLanguageForRelatedContent(query, pageSize, 1, language);

            // Insert result to the cache with default policy (expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        /// <summary>
        /// Get related content pages for a single page by category tag & content type tags
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="rootNodeId">The root node identifier.</param>
        /// <param name="currentPageId">The current page identifier.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="typeTags">The type tags.</param>
        /// <param name="hashTags">The hash tags.</param>
        /// <param name="marketList">The list of globalization markets.</param>
        /// <param name="language">The language.</param>
        /// <param name="marketSelected">Market selected.</param>
        /// <returns></returns>
        public PagedResultModel<T> GetRelatedContentPages<T>(int rootNodeId, int currentPageId, int pageSize,
            IList<int> categoryTags, IList<int> typeTags, IList<string> hashTags, IList<int> marketList,
            int marketSelected, CultureInfo language) where T : PublicContentPage
        {
            var cacheKey =
                $"FindHelper.GetRelatedContentPages_Type:{typeof(T).Name}_rootNodeId:{rootNodeId}_currentPageId:{currentPageId}_pageSize:{pageSize}_language:{language?.Name}";

            if (categoryTags != null && categoryTags.Count > 0)
            {
                cacheKey += "_categoryTags:";
                cacheKey += string.Join(",", categoryTags);
            }

            if (typeTags != null && typeTags.Count > 0)
            {
                cacheKey += "_contentTypeTags:";
                cacheKey += string.Join(",", typeTags);
            }

            if (hashTags != null && hashTags.Count > 0)
            {
                cacheKey += "_hashTags:";
                cacheKey += string.Join(",", hashTags);
            }

            if (marketList != null && marketList.Count > 0)
            {
                cacheKey += "_marketList:";
                cacheKey += string.Join(",", marketList);
            }

            cacheKey += $"_marketSelected:{marketSelected}";

            var categoryRate = _settingRepository.SiteSettings.CategoryRate > 0
                ? _settingRepository.SiteSettings.CategoryRate
                : 1;
            cacheKey += $"_categoryRate:{categoryRate}";

            var marketRate = _settingRepository.SiteSettings.MarketRate > 0
                ? _settingRepository.SiteSettings.MarketRate
                : 1;
            cacheKey += $"_marketRate:{marketRate}";

            var marketRateSelected = _settingRepository.SiteSettings.MarketRateSelected > 0
                ? _settingRepository.SiteSettings.MarketRateSelected
                : 1;
            cacheKey += $"_marketRateSelected:{marketRateSelected}";

            var dateRate = _settingRepository.SiteSettings.DateRate > 0 ? _settingRepository.SiteSettings.DateRate : 1;
            cacheKey += $"_dateRate:{dateRate}";

            var plpRate = _settingRepository.SiteSettings.PrioritizedLandingPageRate > 0
                ? _settingRepository.SiteSettings.PrioritizedLandingPageRate
                : 1;
            cacheKey += $"_prioritizedLandingPageRate:{plpRate}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<T> result)
                return result;

            // Search in all languages.
            var query = _client.Search<T>(Language.None);

            // Build filters
            if (rootNodeId != 0)
                query = query.Filter(t => BuildRootNodeFilter<BlogPostPage>(rootNodeId));

            if (typeTags != null && typeTags.Any())
            {
                query = query.Filter(t => BuildContentTypeTagFilter<PublicContentPage>(typeTags));
            }

            var tagFilter = _client.BuildFilter<PublicContentPage>();

            if (categoryTags != null && categoryTags.Any())
            {
                tagFilter = tagFilter.Or(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));
            }

            if (hashTags != null && hashTags.Any())
            {
                tagFilter = tagFilter.Or(t => BuildHashTagsFilter(hashTags));
            }

            query = query.Filter(t => tagFilter);



            var mergeMarketList = new List<int>();
            if (marketList != null)
            {
                foreach (var market in marketList)
                {
                    mergeMarketList.Add(market);
                }
            }

            mergeMarketList.Add(marketSelected);
            mergeMarketList = mergeMarketList.Distinct().ToList();

            if (mergeMarketList.Any())
            {
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(mergeMarketList));
            }

            query = ExcludeCurrentPageFilter(query, currentPageId);
            query = AddCurrentSiteFilter(query);

            //Boosting for Find filter
            if (categoryTags != null && categoryTags.Any())
            {
                foreach (var categoryId in categoryTags)
                {
                    query = query.BoostMatching(x => x.ContentTags.MatchContained(t => t.ID, categoryId), categoryRate);
                }
            }

            if (marketList != null && marketList.Any())
            {
                foreach (var market in marketList)
                {
                    query = query.BoostMatching(x => x.MarketVisible.MatchContained(t => t.ID, market), marketRate);
                }
            }

            query = query.BoostMatching(x => x.MarketVisible.MatchContained(t => t.ID, marketSelected),
                marketRateSelected);

            query = query.BoostMatching(t => t.StartPublish.After(DateTime.Now.AddYears(-1)), dateRate);
            query = query.BoostMatching(t => t.IsPrioritizedLandingPage.Match(true), plpRate);

            query = AddDefaultOrderAndPagingBoosting(query, pageSize, 1);

            result = GetPagedResultAllLanguageForRelatedContent(query, pageSize, 1, language);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        /// <summary>
        /// Gets the author related content page (bottom section on author page). This method default to latest 6 blog posts.
        /// </summary>
        /// <param name="authorTag">The author tag.</param>
        /// <param name="language">The language.</param>
        /// <returns></returns>
        public PagedResultModel<AuthorRelatedPage> GetAuthorRelatedContentPages(int authorTag, CultureInfo language)
        {
            // Construct cache key base on method's parameters
            var cacheKey =
                $"FindHelper.GetAuthorRelatedContentPages_language:{(language?.Name)}_authorTag:{authorTag}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<AuthorRelatedPage> result)
                return result;

            // Use Language.None to return all language versions
            var query = _client.Search<AuthorRelatedPage>(Language.None);

            if (authorTag != 0)
                query = query.Filter(t => BuildAuthorTagsFilter<AuthorRelatedPage>(new List<int> { authorTag }));

            query = AddCurrentSiteFilter(query);

            // Filter out the only master language branch to avoid duplicate in returned items
            query = query.Filter(p => p.IsMasterLanguageBranch.Match(true));

            // Filter out just podcast page and blog post page
            query = query.Filter(p => p.MatchType(typeof(PodcastPage)) | p.MatchType(typeof(BlogPostPage)));

            // Default to 6 latest blog posts on author page.
            query = AddDefaultOrderAndPaging(query, 6, 1);

            result = GetPagedResultAllLanguage(query, 6, 1);

            // Insert result to the cache with default policy (expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        /// <summary>
        /// Get <seealso cref="PublicContentPage"/> pages which have same CategoryTag and ContentTypeTage pages
        /// </summary>
        /// <param name="pageNum">Page number (starting from 1)</param>
        public PagedResultModel<T> GetPublicPages<T>(int rootNodeId, int pageSize, int pageNum,
            IEnumerable<int> categoryTags, IEnumerable<int> typeTags, CultureInfo language) where T : PublicContentPage
        {
            // TODO: apply cache
            var query = language == null
                ? _client.Search<T>()
                : _client.Search<T>(_client.Settings.Languages.GetSupportedLanguage(language))
                    .InLanguageBranch(language.Name);

            query = AddCommonFilters(query, rootNodeId, categoryTags?.ToList(), typeTags?.ToList());
            query = AddCurrentSiteFilter(query);
            query = AddDefaultOrderAndPaging(query, pageSize, pageNum);

            return GetPagedResult(query, pageSize, pageNum);
        }

        /// <summary>
        /// Find partners based on country and product area
        /// </summary>
        /// <param name="country"></param>
        /// <param name="productArea"></param>
        /// <returns></returns>
        public IList<ChannelPartnerPage> GetChannelPartners(string country, string productArea)
        {
            // Build cache key
            var cacheKey = "GetChannelPartners";

            if (!string.IsNullOrEmpty(country))
                cacheKey += country;

            if (!string.IsNullOrEmpty(productArea))
                cacheKey += productArea;

            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            var items = _websiteCache.Get(cacheKey) as List<ChannelPartnerPage>;

            if (items == null)
            {
                var filterBuilder = GetChannelPartnerFilter(country, productArea);

                var result = SearchClient.Instance.Search<ChannelPartnerPage>()
                    .Filter(x => x.Ancestors().Match(ContentReference.StartPage.ID.ToString()))
                    .Filter(filterBuilder)
                    .FilterForVisitor()
                    .OrderBy(x => x.Location, null, SortOrder.Ascending, false)
                    .Take(1000)
                    .GetPagesResult(LanguageSelector.AutoDetect());

                items = new List<ChannelPartnerPage>();

                items.AddRange(result);

                _websiteCache.Insert(cacheKey, items, _websiteCache.GetCacheEvictionPolicy());
            }

            return items;
        }

        /// <inheritdoc/>
        public IEnumerable<MarketTagPage> GetAllMarkets()
        {
            var marketTagPageRepository = ServiceLocator.Current.GetInstance<IMarketTagPageRepository>();
            return marketTagPageRepository.GetAllMarketsByStartPage(SiteDefinition.Current.StartPage);
        }


        /// <summary>
        /// Gets the generic pages base on filters. This method is used by Generic Feeds Block.
        /// </summary>
        /// <param name="contentTypeTags">The content type tags.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="marketTags">The market tags.</param>
        /// <param name="searchText">Free search text</param>
        /// <param name="language">The language.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNum">The page number.</param>
        /// <param name="fromDate">From date filter (published date)</param>
        /// <param name="toDate">To date filter (published date)</param>
        public PagedResultModel<PublicContentPage> GetGenericPages(
            AscendingSortedSet<int> contentTypeTags,
            AscendingSortedSet<int> categoryTags,
            AscendingSortedSet<int> marketTags,
            AscendingSortedSet<int> contentInternalTags,
            string searchText,
            CultureInfo language,
            int pageSize = 5,
            int pageNum = 1,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            // Construct the cache key
            var cacheKey =
                $"FindHelper.GetGenericPages_pageSize:{pageSize}_pageNum:{pageNum}_language:{language?.Name}";
            if (categoryTags?.Count > 0)
                cacheKey += $"_categoryTags:{string.Join(",", categoryTags)}";
            if (marketTags?.Count > 0)
                cacheKey += $"_marketTags:{string.Join(",", marketTags)}";
            if (contentTypeTags?.Count > 0)
                cacheKey += $"_contentTypeTags:{string.Join(",", contentTypeTags)}";
            if (contentInternalTags?.Count > 0)
            {
                cacheKey += $"_contentInternalTags:{string.Join(",", contentInternalTags)}";
            }

            if (fromDate.HasValue)
            {
                cacheKey += $"_fromDate:{fromDate}";
            }

            if (toDate.HasValue)
            {
                cacheKey += $"_toDate:{toDate}";
            }

            if (!string.IsNullOrWhiteSpace(searchText))
                cacheKey += $"_searchText:{searchText}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
                return result;

            // Construct query & build filters
            var query = _client.Search<PublicContentPage>(Language.None);

            // Add search text
            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.For(searchText);

            if (contentTypeTags != null && contentTypeTags.Any())
            {
                query = query.Filter(t => BuildContentTypeTagFilter<PublicContentPage>(contentTypeTags));
            }

            if (contentInternalTags != null && contentInternalTags.Any())
            {
                query = query.Filter(t => BuildContentInternalTagsFilter<PublicContentPage>(contentInternalTags));
            }

            if (categoryTags != null && categoryTags.Any())
            {
                query = query.Filter(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));
            }

            // Add location filter & category tag filter
            if (marketTags != null && marketTags.Any())
            {
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(marketTags));
            }

            // Add required master branch language first then override with preferred language
            query = query.Filter(t => t.IsMasterLanguageBranch.Match(true));

            // Add publish date filter
            if (fromDate.HasValue)
                query = query.Filter(t => t.StartPublish.GreaterThan(fromDate.Value));
            if (toDate.HasValue)
                query = query.Filter(t => t.StartPublish.LessThan(toDate.Value));

            query = AddCurrentSiteFilter(query);

            query = AddDefaultOrderAndPaging(query, pageSize, pageNum);

            result = GetPagedResultAllLanguage(query, pageSize, pageNum, language);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<PublicContentPage> GetGenericPagesForPublishApi(IList<int> contentTypeTags, IList<int> categoryTags, IList<int> marketTags, IList<int> internalTags,
            CultureInfo language, SortOrder sortOrder, int pageSize = 5, int pageNum = 1,
            DateTime? fromDate = null, DateTime? toDate = null, DateTime? fromModifiedDate = null)
        {
            // Construct the cache key
            var cacheKey =
                $"FindHelper.GetGenericPages_pageSize:{pageSize}_pageNum:{pageNum}_language:{language?.Name}_categoryTags:";
            if (categoryTags?.Count > 0)
                cacheKey += string.Join(",", categoryTags);
            if (marketTags?.Count > 0)
                cacheKey += $"_marketTags:{string.Join(",", marketTags)}";
            if (contentTypeTags?.Count > 0)
                cacheKey += $"_contentTypeTags:{string.Join(",", contentTypeTags)}";
            if (internalTags?.Count > 0)
                cacheKey += $"_internalTags:{string.Join(",", internalTags)}";

            if (fromDate.HasValue)
            {
                cacheKey += $"_fromDate:{fromDate.ToString()}";
            }

            if (toDate.HasValue)
            {
                cacheKey += $"_toDate:{toDate.ToString()}";
            }

            if (fromModifiedDate.HasValue)
            {
                cacheKey += $"_fromModifiedDate:{fromModifiedDate.ToString()}";
            }

            cacheKey += $"_sortOrder:{sortOrder.ToString()}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
                return result;

            var query = _client.Search<PublicContentPage>(Language.None);

            if (contentTypeTags != null && contentTypeTags.Any())
            {
                query = query.Filter(t => BuildContentTypeTagFilter<PublicContentPage>(contentTypeTags));
            }

            if (internalTags != null && internalTags.Any())
            {
                query = query.Filter(t => BuildContentInternalTagsFilter<PublicContentPage>(internalTags));
            }

            if (categoryTags != null && categoryTags.Any())
            {
                query = query.Filter(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));
            }

            // Add location filter & category tag filter
            if (marketTags != null && marketTags.Any())
            {
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(marketTags));
            }

            // Add publish date filter
            if (fromDate.HasValue)
                query = query.Filter(t => t.StartPublish.GreaterThan(fromDate.Value));

            if (toDate.HasValue)
                query = query.Filter(t => t.StartPublish.LessThan(toDate.Value));

            //Add modified date filter
            if (fromModifiedDate.HasValue)
                query = query.Filter(t => t.Changed.GreaterThan(fromModifiedDate.Value));

            // Add language
            if (language != null)
            {
                query = query.Filter(p => p.ExistingLanguages().MatchCaseInsensitive(language.Name));
            }

            query = query.OrderBy(x => x.StartPublish, SortMissing.Last, sortOrder, true)
                .Skip((pageNum <= 0 ? 0 : pageNum - 1) * pageSize).Take(pageSize);

            result = GetPagedResult(query, pageSize, pageNum);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<PublicContentPage> GetGenericPages(int rootNodeId, IList<int> contentTypeTags,
            IList<int> categoryTags, IList<int> marketTags,
            IList<int> authorTags, string searchText, CultureInfo language, int pageSize = 5, int pageNum = 1,
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Construct the cache key
            var cacheKey =
                $"FindHelper.GetGenericPages_rootNode:{rootNodeId}_pageSize:{pageSize}_pageNum:{pageNum}_language:{language?.Name}_contentTypeTags:";
            if (contentTypeTags?.Count > 0)
                cacheKey += string.Join(",", contentTypeTags);
            if (categoryTags?.Count > 0)
                cacheKey += $"_categoryTags:{string.Join(",", categoryTags)}";
            if (marketTags?.Count > 0)
                cacheKey += $"_marketTags:{string.Join(",", marketTags)}";
            if (authorTags?.Count > 0)
                cacheKey += $"_authorTags:{string.Join(",", authorTags)}";
            if (fromDate.HasValue)
                cacheKey += $"_fromDate:{fromDate.ToString()}";
            if (toDate.HasValue)
                cacheKey += $"_toDate:{toDate.ToString()}";
            if (!string.IsNullOrWhiteSpace(searchText))
                cacheKey += $"_searchText:{searchText}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
                return result;

            // Construct query & build filters
            var query = _client.Search<PublicContentPage>(Language.None);

            // Add search text
            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.For(searchText);

            if (rootNodeId > 0)
                query = query.Filter(t => BuildRootNodeFilter<PublicContentPage>(rootNodeId));

            if (contentTypeTags != null && contentTypeTags.Any())
            {
                query = query.Filter(t => BuildContentTypeTagFilter<PublicContentPage>(contentTypeTags));
            }

            if (categoryTags != null && categoryTags.Any())
            {
                query = query.Filter(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));
            }

            // Add location filter & category tag filter
            if (marketTags != null && marketTags.Any())
            {
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(marketTags));
            }

            if (authorTags != null && authorTags.Any())
            {
                query = query.Filter(t => BuildAuthorTagsFilter<BlogPostPage>(authorTags));
            }

            // Add publish date filter
            if (fromDate.HasValue)
                query = query.Filter(t => t.StartPublish.GreaterThan(fromDate.Value));
            if (toDate.HasValue)
                query = query.Filter(t => t.StartPublish.LessThan(toDate.Value));

            query = AddCurrentSiteFilter(query);

            // Filter out the only master language branch to avoid duplicate in returned items
            query = query.Filter(p => p.IsMasterLanguageBranch.Match(true));

            query = AddDefaultOrderAndPaging(query, pageSize, pageNum);

            result = GetPagedResultAllLanguage(query, pageSize, pageNum);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<PublicContentPage> GetGenericPagesExtend(int rootNodeId, IList<int> contentTypeTags,
            IList<int> contentInternalTags, IList<int> categoryTags, IList<int> marketTags,
            IList<int> authorTags, string searchText, CultureInfo language, bool enablePodcastRss, int pageSize = 5,
            int pageNum = 1, DateTime? fromDate = null, DateTime? toDate = null, bool isGetAll = false)
        {
            // Construct the cache key
            var cacheKey =
                $"FindHelper.GetGenericPagesExtend_rootNode:{rootNodeId}_pageSize:{pageSize}_pageNum:{pageNum}_language:{language?.Name}_contentTypeTags:";
            if (contentTypeTags?.Count > 0)
                cacheKey += string.Join(",", contentTypeTags);
            if (contentInternalTags?.Count > 0)
                cacheKey += $"_contentInternalTags:{string.Join(",", contentInternalTags)}";
            if (categoryTags?.Count > 0)
                cacheKey += $"_categoryTags:{string.Join(",", categoryTags)}";
            if (marketTags?.Count > 0)
                cacheKey += $"_marketTags:{string.Join(",", marketTags)}";
            if (authorTags?.Count > 0)
                cacheKey += $"_authorTags:{string.Join(",", authorTags)}";
            if (fromDate.HasValue)
                cacheKey += $"_fromDate:{fromDate.ToString()}";
            if (toDate.HasValue)
                cacheKey += $"_toDate:{toDate.ToString()}";
            if (!string.IsNullOrWhiteSpace(searchText))
                cacheKey += $"_searchText:{searchText}";

            cacheKey += $"_enablePodcastRss:{enablePodcastRss}";
            cacheKey += $"_isGetAll:{isGetAll}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
                return result;

            // Construct query & build filters
            var query = _client.Search<PublicContentPage>(Language.None);

            // Add search text
            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.For(searchText);

            if (rootNodeId > 0)
                query = query.Filter(t => BuildRootNodeFilter<PublicContentPage>(rootNodeId));

            if (contentTypeTags != null && contentTypeTags.Any())
            {
                query = query.Filter(t => BuildContentTypeTagFilter<PublicContentPage>(contentTypeTags));
            }

            if (contentInternalTags != null && contentInternalTags.Any())
            {
                query = query.Filter(t => BuildContentInternalTagsFilter<PublicContentPage>(contentInternalTags));
            }

            if (categoryTags != null && categoryTags.Any())
            {
                query = query.Filter(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));
            }

            // Add location filter & category tag filter
            if (marketTags != null && marketTags.Any())
            {
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(marketTags));
            }

            if (authorTags != null && authorTags.Any())
            {
                query = query.Filter(t => BuildAuthorTagsFilter<BlogPostPage>(authorTags));
            }

            // Add publish date filter
            if (fromDate.HasValue)
                query = query.Filter(t => t.StartPublish.GreaterThan(fromDate.Value));
            if (toDate.HasValue)
                query = query.Filter(t => t.StartPublish.LessThan(toDate.Value));

            query = query.Filter(t => !t.MatchType(typeof(ProductPage)) | !((ProductPage)t).CanonicalLink.Exists());

            query = AddCurrentSiteFilter(query);

            if (enablePodcastRss)
            {
                query = PodcastFilter(query);
                query = AddPodcastPaging(query, pageSize, pageNum, isGetAll);
            }
            else
            {
                query = AddDefaultOrderAndPaging(query, pageSize, pageNum);
            }

            result = GetPagedResultAllLanguage(query, pageSize, pageNum, null);

            if (isGetAll)
            {
                result.PageNumber = 1;
                result.PageSize = result.TotalMatching;
            }

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<PublicContentPage> GetRelatedTagsContent(int pageSize, int pageNum,
            IList<int> contentTypeTags,
            IList<int> locationTags, int categoryId, CultureInfo language)
        {
            // Construct cache key base on method's parameters
            var cacheKey =
                $"FindHelper.GetRelatedTagContent_pageNum:{pageNum}_pageSize:{pageSize}_language:{(language?.Name)}_contentTypeTags:";
            if (contentTypeTags != null && contentTypeTags.Count > 0)
                cacheKey += string.Join(",", contentTypeTags);
            cacheKey += "_locationTags:";
            if (locationTags != null && locationTags.Count > 0)
                cacheKey += string.Join(",", locationTags);
            cacheKey += "_categoryTags:";
            if (categoryId > 0)
                cacheKey += string.Join(",", categoryId);

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
                return result;

            var query = _client.Search<PublicContentPage>(Language.None);

            // Build filters
            if (categoryId > 0)
                query = query.Filter(t =>
                    BuildCategoryTagsFilter<PublicContentPage>(new List<int> { categoryId }, false));

            if (contentTypeTags != null && contentTypeTags.Any())
                query = query.Filter(t => BuildContentTypeTagFilter<PublicContentPage>(contentTypeTags));

            if (locationTags != null && locationTags.Any())
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(locationTags));

            query = AddCurrentSiteFilter(query);

            query = AddDefaultOrderAndPaging(query, pageSize, pageNum);

            result = GetPagedResultAllLanguage(query, pageSize, pageNum);

            // Insert result to the cache with default policy (expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        /// <summary>
        /// Get latest events based order by the events's start time
        /// </summary>
        public PagedResultModel<EventPage> GetLatestEvents(CultureInfo language, int pageSize = 4,
            bool onlyGetFutureEvent = true)
        {
            var cacheKey =
                $"FindHelper.GetLatestEvents:_language:{language?.Name}_pageSize:{pageSize}_onlyGetFutureEvent:{onlyGetFutureEvent}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<EventPage> result)
                return result;

            var query = language == null
                ? _client.Search<EventPage>()
                : _client.Search<EventPage>(_client.Settings.Languages.GetSupportedLanguage(language))
                    .InLanguageBranch(language.Name);

            if (onlyGetFutureEvent)
            {
                // Only retrieve event with start date greater than or equals today.
                query = query.Filter(t => t.ConvertedEventStartTime.GreaterThan(DateTime.Now.Date));
            }

            query = AddCurrentSiteFilter(query);

            query = query.OrderBy(x => x.ConvertedEventStartTime, null, SortOrder.Descending, false).Take(pageSize);

            result = GetPagedResult(query, pageSize, 1);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<EventPage> GetUpcomingEvents(CultureInfo language, AscendingSortedSet<int> categoryTags, AscendingSortedSet<int> marketTags,
            AscendingSortedSet<int> contentInternalTags, DateTime inputDateTime, int pageSize = 3)
        {
            var cacheKey = $"FindHelper.GetUpcomingEvents:_language:{language?.Name}_datetime:{inputDateTime.ToShortDateString()}_pageSize:{pageSize}";

            if (categoryTags?.Count > 0)
                cacheKey += $"_marketTags:{string.Join(",", categoryTags)}";
            if (marketTags?.Count > 0)
                cacheKey += $"_contentTypeTags:{string.Join(",", marketTags)}";
            if (contentInternalTags?.Count > 0)
                cacheKey += $"_contentInternalTags:{string.Join(",", contentInternalTags)}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<EventPage> result)
            {
                // due to cache key based on current date format 01/06/2009
                // if end date of newest item in cache result is less than inputDateTime, the cache is expired
                // need to remove cache and populate again
                var firstUpComingItem = result.Items.FirstOrDefault();
                if (firstUpComingItem != null && firstUpComingItem.ConvertEndTimeToSelectedTimeZone() <= inputDateTime)
                {
                    _websiteCache.Remove(cacheKey);
                }
                else
                {
                    return result;
                }
            }

            var query = _client.Search<EventPage>(Language.None);

            // Add required master branch language first then override with preferred language
            query = query.Filter(t => t.IsMasterLanguageBranch.Match(true));

            // Add location filter & category tag filter
            if (contentInternalTags != null && contentInternalTags.Any())
                query = query.Filter(t => BuildContentInternalTagsFilter<PublicContentPage>(contentInternalTags));

            if (categoryTags != null && categoryTags.Any())
                query = query.Filter(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));

            if (marketTags != null && marketTags.Any())
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(marketTags));

            // Get upcoming event
            // Only an event that has a start date, end date, timezone and end time greater than current time will be displayed in the Upcoming events.
            query = query.Filter(t=>t.ConvertEndTimeToSelectedTimeZone().GreaterThan(inputDateTime));

            query = AddCurrentSiteFilter(query);

            query = query.OrderBy(x => x.ConvertedEventStartTime, null, SortOrder.Ascending, false).Take(pageSize);

            result = GetPagedResultAllLanguage(query, pageSize, 1, language);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<EventPage> GetPastEvents(CultureInfo language, AscendingSortedSet<int> categoryTags, AscendingSortedSet<int> marketTags,
            AscendingSortedSet<int> contentInternalTags, DateTime inputDateTime, int pageSize = 3)
        {
            var cacheKey = $"FindHelper.GetPastEvents:_language:{language?.Name}_datetime:{inputDateTime.ToShortDateString()}_pageSize:{pageSize}";

            if (categoryTags?.Count > 0)
                cacheKey += $"_marketTags:{string.Join(",", categoryTags)}";
            if (marketTags?.Count > 0)
                cacheKey += $"_contentTypeTags:{string.Join(",", marketTags)}";
            if (contentInternalTags?.Count > 0)
                cacheKey += $"_contentInternalTags:{string.Join(",", contentInternalTags)}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<EventPage> result)
                return result;

            var query = _client.Search<EventPage>(Language.None);

            // Add required master branch language first then override with preferred language
            query = query.Filter(t => t.IsMasterLanguageBranch.Match(true));

            // Add location filter & category tag filter
            if (contentInternalTags != null && contentInternalTags.Any())
                query = query.Filter(t => BuildContentInternalTagsFilter<PublicContentPage>(contentInternalTags));

            if (categoryTags != null && categoryTags.Any())
                query = query.Filter(t => BuildCategoryTagsFilter<PublicContentPage>(categoryTags, false));

            if (marketTags != null && marketTags.Any())
                query = query.Filter(t => BuildMarketTagFilter<PublicContentPage>(marketTags));

            // Get past event
            // Only an event that has a start date, end date, timezone and end time less than current time will be displayed in the past events.
            query = query.Filter(t=>!t.ConvertEndTimeToSelectedTimeZone().Match(DateTime.MinValue));
            query = query.Filter(t=>t.ConvertEndTimeToSelectedTimeZone().LessThan(inputDateTime));

            query = AddCurrentSiteFilter(query);

            query = query.OrderBy(x => x.ConvertedEventStartTime, null, SortOrder.Descending, false)
                .Take(pageSize);

            result = GetPagedResultAllLanguage(query, pageSize, 1, language);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }
        
        /// <summary>
        /// Gets the pages visible for sitemap generation based on siteSettings.
        /// </summary>
        /// <param name="siteSettings">The site settings.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<List<SitemapPageDetail>> GetPagesVisibleForSitemap(SiteSettingsPage siteSettings,
            CancellationToken cancellationToken = default)
        {
            var results = new List<SitemapPageDetail>();
            var pages = _client.Search<PublicContentPage>()
                .ExcludeDeleted()
                .CurrentlyPublished()
                .FilterForEveryone();

            var siteId = siteSettings.SiteId();
            var pageFilter = _client.BuildFilter<PublicContentPage>();

            var nonIndexSearchEngineList = new List<string>()
            {
                Global.RobotConfiguration.NoindexFollow,
                Global.RobotConfiguration.NoindexNofollow
            };
            pageFilter = pageFilter
                .And(t => t.SiteId().Match(siteId))
                .And(p => !p.SearchEngineVisibility().In(nonIndexSearchEngineList))
                .And(p => !p.MatchTypeHierarchy(typeof(MarketTagPage)))
                .And(p => p.LinkType.Match(PageShortcutType.Normal))
                .And(p => !p.MatchType(typeof(ProductPage)) | !((ProductPage) p).CanonicalLink.Exists());

            pages = pages.Filter(pageFilter).OrderByDescending(s => s.Saved)
                .ThenBy(s => ((ISearchContent) s).SearchHitUrl);
            const int maximumEpiFindBatch = 1000;
            var contentsQuery = pages.Select(s => new SitemapPageDetail
            {
                Changed = s.Changed,
                Saved = s.Saved,
                ContentTypeId = s.ContentTypeID,
                Language = s.Language.Name,
                StartPublish = s.StartPublish,
                Url = ((ISearchContent) s).SearchHitUrl,
                ContentTypeTag = s.ContentTypeTag,
                ExcludeFromSiteMap = s.ExcludeFromSiteMap,
                MetaTitle = s.MetaTitle,
                MetaDescription = s.MetaDescription,
                Heading = s.Heading,
                PageName = s.PageName,
                ContentLink = s.ContentLink
            });
            var batch = await contentsQuery.Take(maximumEpiFindBatch).GetResultAsync();
            var totalNumberOfPages = batch.TotalMatching;
            var totalPaging = (int) Math.Ceiling((decimal) totalNumberOfPages) / maximumEpiFindBatch;
            results.AddRange(batch);

            if (totalPaging < 2)
            {
                return results;
            }

            var resultsArray = new SearchResults<SitemapPageDetail>[totalPaging + 1];
            resultsArray[0] = batch;
            
            Task FetchContents(int i)
            {
                // force run task in background
                return Task.Run(async () =>
                {
                    try
                    {
                        await InjectServicesHelper.EpiFindFetchingSemaphore.WaitAsync(cancellationToken);
                        cancellationToken.ThrowIfCancellationRequested();
                        var offset = i * maximumEpiFindBatch;
                        var data = await contentsQuery.Skip(offset).Take(maximumEpiFindBatch).GetResultAsync();
                        resultsArray[i] = data;
                    }
                    finally
                    {
                        InjectServicesHelper.EpiFindFetchingSemaphore.Release();
                    }
                }, cancellationToken);
            }

            var stopwatch=Stopwatch.StartNew();
            await Task.WhenAll(Enumerable.Range(1, totalPaging).Select(FetchContents));
            stopwatch.Stop();
            
            Console.WriteLine($"Total fetching time for site {siteSettings.ContentLink.ID} take: {stopwatch.Elapsed}");
            return resultsArray.SelectMany(s => s).ToList();
        }

        public static List<PublicContentPage> Pages { get; set; } = new();

        public IEnumerable<BlogPostPage> GetBlogPostPagesByAllLanguage()
        {
            int totalNumberOfPages;
            var pages = SearchClient.Instance
                .Search<BlogPostPage>(Language.All);

            var batch = pages.Take(1000).GetContentResult();
            foreach (var page in batch)
            {
                yield return page;
            }

            totalNumberOfPages = batch.TotalMatching;

            var nextBatchFrom = 1000;
            while (nextBatchFrom < totalNumberOfPages)
            {
                batch = pages.Skip(nextBatchFrom).Take(1000).GetContentResult();
                foreach (var page in batch)
                {
                    yield return page;
                }

                nextBatchFrom += 1000;
            }
        }


        /// <summary>
        /// Gets the related podcast from find index base on category, topic & hash tags.
        /// The podcast list are sorted by publish date desc.
        /// </summary>
        /// <param name="currentPageId">The id of the current page.</param>
        /// <param name="seriesId">The series id of the current page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="hashTags">The hash tags.</param>
        /// <param name="marketList">The list of globalization markets.</param>
        /// <param name="language">The language.</param>
        /// <param name="episodeNumber">The episode number of the current page.</param>
        /// <returns></returns>
        public PagedResultModel<PodcastPage> GetRelatedPodcast(int currentPageId, int seriesId, int pageSize, IList<int> categoryTags,
            IList<string> hashTags, IList<int> marketList, CultureInfo language, int episodeNumber)
        {
            // Construct cache key base on method's parameters
            var cacheKey =
                $"FindHelper.GetRelatedPodcast_currentPageId:{currentPageId}_pageSize:{pageSize}_language:{language?.Name}_episodeNumber:{episodeNumber}_categoryTags:";

            if (categoryTags != null && categoryTags.Count > 0)
                cacheKey += string.Join(",", categoryTags);

            cacheKey += "_hashTags:";

            if (hashTags != null && hashTags.Count > 0)
                cacheKey += string.Join(",", hashTags);

            if (marketList != null && marketList.Count > 0)
                cacheKey += string.Join(",", marketList);

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<PodcastPage> result)
                return result;

            // Search in all languages.
            var query = _client.Search<PodcastPage>(Language.None);

            query = query.OrderByDescending(x => x.EpisodeNumber);

            if (marketList != null && marketList.Any())
                query = query.Filter(t => BuildLocationTagFilter<PodcastPage>(marketList));

            // Exclude current podcast page from query.
            query = ExcludeCurrentPageFilter(query, currentPageId);

            query = AddCurrentSiteFilter(query);

            // Filter out the only master language branch to avoid duplicate in returned items
            query = query.Filter(p => p.IsMasterLanguageBranch.Match(true));

            query = AddDefaultOrderAndPaging(query, pageSize, 1);

            //Find same hash tag and category tag podcast
            var sameTagQuery = query;

            var tagFilter = _client.BuildFilter<PodcastPage>();

            if (categoryTags != null && categoryTags.Any())
            {
                tagFilter = tagFilter.Or(t => BuildCategoryTagsFilter<PodcastPage>(categoryTags, false));
            }

            if (hashTags != null && hashTags.Any())
            {
                tagFilter = tagFilter.Or(t => BuildHashTagsFilter(hashTags));
            }

            sameTagQuery = sameTagQuery.Filter(t => tagFilter);

            //Find same series podcast
            query = query.Filter(t => t.SeriesTag.ID.Match(seriesId));
            query = query.Filter(t => t.EpisodeNumber.LessThan(episodeNumber));

            query = query.OrderBy(x => x.EpisodeNumber, SortMissing.Last, SortOrder.Descending, true).Take(pageSize);

            result = GetPagedResultAllLanguageForRelatedPodcast(query, pageSize, 1, language);

            //if no same series item found, find same tag instead
            if (result.TotalMatching <= 0)
            {
                sameTagQuery = sameTagQuery.Filter(t => t.EpisodeNumber.LessThan(episodeNumber));
                sameTagQuery = sameTagQuery.OrderBy(x => x.EpisodeNumber, SortMissing.Last, SortOrder.Descending, true).Take(pageSize);
                result = GetPagedResultAllLanguageForRelatedPodcast(sameTagQuery, pageSize, 1, language);
            }

            // Insert result to the cache with default policy (expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        /// <summary>
        /// Get the marketplace product pages from Find's index base on specified features
        /// </summary>
        /// <param name="searchText"></param>
        /// <param name="features"></param>
        /// <param name="sorting"></param>
        /// <param name="searchType"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <returns></returns>
        public PagedResultModel<MarketplaceProductPage> GetMarketplaceProduct(string searchText, List<KeyValuePair<string, string>> features, string sorting, string searchType, int pageSize = 12,
            int pageNum = 1)
        {
            // Construct the cache key
            var cacheKey =
                $"FindHelper.GetMarketplaceProduct_pageSize:{pageSize}_pageNum:{pageNum}";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                cacheKey = $"{cacheKey}_query:{searchText}";
            }
            if (!string.IsNullOrWhiteSpace(sorting))
            {
                cacheKey = $"{cacheKey}_sorting:{sorting}";
            }
            if (!string.IsNullOrWhiteSpace(searchType))
            {
                cacheKey = $"{cacheKey}_searchType:{searchType}";
            }
            if (features != null && features.Any())
            {
                cacheKey = $"{cacheKey}_features:{string.Join(",", features)}";
            }

            //Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<MarketplaceProductPage> result)
            {
                return result;
            }

            // Construct query & build filters
            ITypeSearch<MarketplaceProductPage> query = _client.Search<MarketplaceProductPage>(Language.None);

            // Add search text
            switch (searchType)
            {
                case "exact":
                    query = query.For($@"""{searchText}""").WithAndAsDefaultOperator();
                    break;
                case "all":
                    query = query.For($@"{searchText}").WithAndAsDefaultOperator();
                    break;
                default:
                    query = query.AddWildCardQuery(searchText);
                    break;
            }

            //Search marketplace product page in marketplace folder only
            var marketplaceRootPageReference = _settingRepository.SiteSettings.MarketplacePagesContainer;

            if (marketplaceRootPageReference != null)
            {
                query = query.Filter(t => BuildRootNodeFilter<PublicContentPage>(marketplaceRootPageReference.ID));
            }

            if (features != null && features.Any())
            {
                //filter by company
                if (features.Any(i => i.Key.Equals(MarketplaceConstant.CompanyFilterName)))
                {
                    var selectedCompanies = features.Where(i => i.Key.Equals(MarketplaceConstant.CompanyFilterName)).ToList();

                    var companyNameList = selectedCompanies.Select(i => i.Value).ToList();

                    query = query.Filter(x => BuildMarketplaceCompanyFilter<MarketplaceProductPage>(companyNameList));

                    foreach (var company in selectedCompanies)
                    {
                        features.Remove(company);
                    }
                }

                //filter by badge
                if (features.Any(i => i.Key.Equals(MarketplaceConstant.BadgeFilterName)))
                {
                    var selectedBadges = features.Where(i => i.Key.Equals(MarketplaceConstant.BadgeFilterName)).ToList();

                    var badgeIds = _marketplaceBadgeService.GetAllBadges()
                        .Where(i => selectedBadges.Any(j => j.Value.Equals(i.Value.Name)))
                        .Select(i => i.Key)
                        .ToList();

                    query = query.Filter(x => BuildMarketplaceBadgeFilter<MarketplaceProductPage>(badgeIds));

                    foreach (var badge in selectedBadges)
                    {
                        features.Remove(badge);
                    }
                }

                //filter by product type
                if (features.Any(i => i.Key.Equals(MarketplaceConstant.ProductTypeName)))
                {
                    var productTypes = features.Where(i => i.Key.Equals(MarketplaceConstant.ProductTypeName)).ToList();

                    query = query.Filter(x => BuildProductInformationFilter<MarketplaceProductPage>(productTypes));

                    foreach (var type in productTypes)
                    {
                        features.Remove(type);
                    }
                }

                //filter by product category
                if (features.Any(i => i.Key.Equals(MarketplaceConstant.ProductCategoryName)))
                {
                    var productCategories = features.Where(i => i.Key.Equals(MarketplaceConstant.ProductCategoryName)).ToList();

                    query = query.Filter(x => BuildProductInformationFilter<MarketplaceProductPage>(productCategories));

                    foreach (var category in productCategories)
                    {
                        features.Remove(category);
                    }
                }

                //filter by features
                query = query.Filter(x => BuildProductFeaturesFilter<MarketplaceProductPage>(features));
            }

            switch (sorting)
            {
                case "alphabet":
                    query = query.OrderBy(i => i.ProductName);
                    break;
                case "relevance":
                    break;
                default:
                    query = query.OrderByDescending(i => i.Weight);
                    break;
            }

            query = AddCurrentSiteFilter(query);

            query = query.Skip((pageNum <= 0 ? 0 : pageNum - 1) * pageSize).Take(pageSize);

            result = GetPagedResultAllLanguage(query, pageSize, pageNum);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }

        public PagedResultModel<MarketplaceProductPage> GetAllMarketplaceProductByCompany(string companyId)
        {
            // Construct the cache key
            var cacheKey = $"FindHelper.GetMarketplaceProductByCompany_companyId:{companyId}";

            // Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<MarketplaceProductPage> result)
                return result;

            // Construct query & build filters
            var query = _client.Search<MarketplaceProductPage>(Language.None);

            //Search marketplace product page in marketplace folder only
            var marketplaceRootPageReference = _settingRepository.SiteSettings.MarketplacePagesContainer;

            if (marketplaceRootPageReference != null)
            {
                query = query.Filter(t => BuildRootNodeFilter<PublicContentPage>(marketplaceRootPageReference.ID));
            }

            query = query.Filter(x => x.CompanyId.Match(companyId));

            query = AddCurrentSiteFilter(query);

            var searchResult = query.ExcludeDeleted().CurrentlyPublished().FilterOnReadAccess().Take(1000)
                .GetContentResult();

            result = new PagedResultModel<MarketplaceProductPage>
            {
                Items = searchResult.Items,
                TotalMatching = searchResult.TotalMatching
            };

            return result;
        }

        public async Task<PagingModel<RelatedContentDetail>> GetRelatedContentByWordCloud(int currentPageId,
            string wordClouds, CultureInfo language, int pageNumber = 1, int pageSize = 3)
        {

            var stopwatch = Stopwatch.StartNew();
            var  results = new PagingModel<RelatedContentDetail>
            {
                Items = [],
                PageNumber = 1,
                PageSize = pageSize,
                Total = 0
            };
            
            try
            {
                if (string.IsNullOrWhiteSpace(wordClouds) || !language.Name.Equals("en") || pageSize <= 0 ||
                    pageNumber <= 0)
                {
                    return results;
                }

                var wordCloudList = wordClouds.Split(",", StringSplitOptions.RemoveEmptyEntries);
                var wordCloudBoostedSorts = wordCloudList.Select((text,
                        index) => (Text: text, Boost: (double) ((wordCloudList.Length - index) * 10)))
                    .OrderBy(s => s.Text)
                    .ToList();
            
                var wordCloudCacheKey = string.Join(",", wordCloudBoostedSorts.Select(s => $"{s.Text}:{s.Boost}"));
                var cacheKey =
                    $"FindHelper.GetRelatedContentByWordCloud_Type:{nameof(RelatedContentDetail)}_language:{language?.Name}_wordCloud:{wordCloudCacheKey}_pageSize:{pageSize}_pageNumber:{pageNumber}";

                var dateRate = _settingRepository.SiteSettings.DateRate > 0 ? _settingRepository.SiteSettings.DateRate : 1;
                cacheKey += $"_dateRate:{dateRate}";

                var plpRate = _settingRepository.SiteSettings.PrioritizedLandingPageRate > 0 ? _settingRepository.SiteSettings.PrioritizedLandingPageRate : 1;
                cacheKey += $"_prioritizedLandingPageRateRate:{plpRate}";
                if (_websiteCache.TryGet(cacheKey, out results))
                {
                    results.QuerySourceType = QuerySourceType.Cache;
                    return results;
                }

                // Only support language for word cloud
                var query = _client.Search<PublicContentPage>(Language.English);

                // make sure word cloud criterial is always dominating
                query = query.WithRelevantContentsByWordCloud(wordCloudBoostedSorts, 1000);

                //exclude data which defined in site setting
                query = ExcludeCurrentPageFilter(query, currentPageId).FilterOnCurrentSite()
                    .Filter(t =>
                        ExcludeContentTypeTagFilter<PublicContentPage>(_settingRepository.SiteSettings
                            .WordCloudContentTypeExclusionArea));

                query = query.Filter(t =>
                    ExcludeAncestorsFilter<PublicContentPage>(_settingRepository.SiteSettings
                        .WordCloudPageExclusionArea));

                query = query.ExcludeDeleted().CurrentlyPublished().FilterOnReadAccess();
                
                //Boosting for Find filter
                query = query.BoostMatching(t => t.StartPublish.After(DateTime.Now.AddYears(-1)), dateRate);
                query = query.BoostMatching(t => t.IsPrioritizedLandingPage.Match(true), plpRate);

                var queryResults = await query.Paging(pageNumber, pageSize)
                    .OrderByScore()
                    .WithLog()
                    .GetContentResultAsync();
                    
                var items = new List<RelatedContentDetail>();
                foreach (var contentPage in queryResults)
                {
                    var item = new RelatedContentDetail
                    {
                       ContentPage = contentPage,
                    };
                    
                    items.Add(item);
                    var searchHit = queryResults.SearchResult.Hits.FirstOrDefault(s =>
                        s.Document.ContentLink == contentPage.ContentLink);
                    item.Score = searchHit?.Score;
                }
            
                results= new PagingModel<RelatedContentDetail>
                {
                    Items = items,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Total = queryResults.TotalMatching,
                    QuerySourceType = QuerySourceType.Find
                };
                // Insert result to the cache with default policy(expired on new content publish).
                _websiteCache.Insert(cacheKey, results, _websiteCache.GetCacheEvictionPolicy());
            
                return results;
            }
            finally
            {
                stopwatch.Stop();
                results.QueryTime = stopwatch.ElapsedMilliseconds;
            }
        }

        /// <summary>
        /// Get the rApp product pages from Find's index base on specified features
        /// </summary>
        /// <param name="searchText"></param>
        /// <param name="features"></param>
        /// <param name="sorting"></param>
        /// <param name="searchType"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <returns></returns>
        public async Task<PagedResultModel<ProductPage>> GetRAppProduct(string searchText, List<KeyValuePair<string, string>> features, string sorting, string searchType, int pageSize = 12,
            int pageNum = 1)
        {
            // Construct the cache key
            var cacheKey = $"FindHelper.GetRAppProduct_pageSize:{pageSize}_pageNum:{pageNum}";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                cacheKey = $"{cacheKey}_query:{searchText}";
            }
            if (!string.IsNullOrWhiteSpace(sorting))
            {
                cacheKey = $"{cacheKey}_sorting:{sorting}";
            }
            if (!string.IsNullOrWhiteSpace(searchType))
            {
                cacheKey = $"{cacheKey}_searchType:{searchType}";
            }
            if (features != null && features.Any())
            {
                cacheKey = $"{cacheKey}_features:{string.Join(",", features)}";
            }

            //Try to get value from the cache.
            cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
            if (_websiteCache.Get(cacheKey) is PagedResultModel<ProductPage> result)
            {
                return result;
            }

            // Construct query & build filters
            var query = _client.Search<ProductPage>(Language.None);

            // Add search text
            switch (searchType)
            {
                case "exact":
                    query = query.For($@"""{searchText}""").WithAndAsDefaultOperator();
                    break;
                case "all":
                    query = query.For($"{searchText}").WithAndAsDefaultOperator();
                    break;
                default:
                    query = query.AddWildCardQuery(searchText);
                    break;
            }

            //Search product page in product catalog folder only
            var productPagesContainer = _settingRepository.SiteSettings.ProductPagesContainer;

            if (productPagesContainer != null)
            {
                query = query.Filter(t => BuildRootNodeFilter<PublicContentPage>(productPagesContainer.ID));
            }

            // Search on Classification is not null
            query = query.Filter(t => t.RAppFilterCollection.Exists());
            
            if (features != null && features.Any())
            {
                var filterDictionary = features.ToRAppFilterDictionary();

                foreach (var filter in filterDictionary)
                {
                    query = query.Filter(x => BuildRAppFilter<ProductPage>(filter.Key, filter.Value));    
                }
            }

            query = AddCurrentSiteFilter(query);

             result = await GetPagedResultAllLanguageForRAppProduct(query, sorting, pageSize, pageNum);

            // Insert result to the cache with default policy(expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }
        
        #endregion
    }
}