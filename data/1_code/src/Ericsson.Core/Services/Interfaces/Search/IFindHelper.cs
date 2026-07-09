using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Core.Models;
using Ericsson.Core.Models.EpiFinds;
using Ericsson.Core.WebApi.Models.RelatedContents;

namespace Ericsson.Core.Services.Interfaces.Search
{
    /// <summary>
    /// Interface definition for Find helper class. Implementation of this interface should provide Find search & filtering helper methods.
    /// </summary>
    public interface IFindHelper
    {
        /// <summary>
        /// Invokes the generic method of this instance with supplied method name, generic type and arguments.
        /// </summary>
        /// <param name="methodName">Name of the method.</param>
        /// <param name="genericType">The generic method type parameter.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns></returns>
        object InvokeGenericMethod(string methodName, string genericType, object[] arguments);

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
        PagedResultModel<BlogPostPage> GetRelatedBlogPosts(int rootNodeId, int currentPageId, int pageSize, IList<int> categoryTags,
            IList<string> hashTags, IList<int> marketList, int marketSelected, CultureInfo language);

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
        PagedResultModel<T> GetRelatedContentPages<T>(int rootNodeId, int currentPageId, int pageSize,
            IList<int> categoryTags, IList<int> typeTags, IList<string> hashTags, IList<int> marketList, int marketSelected, CultureInfo language) where T : PublicContentPage;

        /// <summary>
        /// Gets the author related blog posts (bottom section on author page). This method default to latest 6 blog posts.
        /// </summary>
        /// <param name="authorTag">The author tag.</param>
        /// <param name="language">The language.</param>
        /// <returns></returns>
        PagedResultModel<AuthorRelatedPage> GetAuthorRelatedContentPages(int authorTag, CultureInfo language);

        /// <summary>
        /// Gets the Find's search paged result with the specified query, page size and current page number.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNum">The page number.</param>
        /// <returns></returns>
        PagedResultModel<T> GetPagedResult<T>(ITypeSearch<T> query, int pageSize, int pageNum) where T : PageData;

        /// <summary>
        /// Get list of <seealso cref="PublicContentPage"/> which have same CategoryTags and ContentTypeTags 
        /// </summary>
        PagedResultModel<T> GetPublicPages<T>(int rootNodeId, int pageSize, int pageNum, IEnumerable<int> categoryTags,
            IEnumerable<int> typeTags, CultureInfo language) where T : PublicContentPage;

        /// <summary>
        /// Select channel partner based on country and product area
        /// </summary>
        /// <param name="country"></param>
        /// <param name="productArea"></param>
        /// <returns></returns>
        IList<ChannelPartnerPage> GetChannelPartners(string country, string productArea);

        /// <summary>
        /// Get all market tag pages from the website.
        /// </summary>
        /// <returns></returns>
        [Obsolete("This method depends on HttpContext. Use IMarketTagPageRespository.GetAllMarketsByStartPage instead.")]
        IEnumerable<MarketTagPage> GetAllMarkets();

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
        PagedResultModel<PublicContentPage> GetGenericPages(
            AscendingSortedSet<int> contentTypeTags,
            AscendingSortedSet<int> categoryTags,
            AscendingSortedSet<int> marketTags,
            AscendingSortedSet<int> internalTags,
            string searchText,
            CultureInfo language,
            int pageSize = 5,
            int pageNum = 1,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        /// <summary>
        /// Gets the generic pages base on filters. This method is used by Generic Feeds Block.
        /// </summary>
        /// <param name="contentTypeTags">The content type tags.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="marketTags">The market tags.</param>
        /// <param name="internalTags"></param>
        /// <param name="searchText">Free search text</param>
        /// <param name="language">The language.</param>
        /// <param name="sortOrder">Sort order based on creation date AC/DESC.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNum">The page number.</param>
        /// <param name="fromDate">From date filter (published date)</param>
        /// <param name="toDate">To date filter (published date)</param>
        /// <param name="fromModifiedDate">From date filter (modified date)</param>
        PagedResultModel<PublicContentPage> GetGenericPagesForPublishApi(IList<int> contentTypeTags, IList<int> categoryTags,
            IList<int> marketTags, IList<int> internalTags, CultureInfo language, SortOrder sortOrder, int pageSize = 5, int pageNum = 1, DateTime? fromDate = null,
            DateTime? toDate = null, DateTime? fromModifiedDate = null);

        /// <summary>
        /// Gets the public pages base on given "content type tags", "category tags", "market tags", "contributor tags", "topic tags"
        /// under a root page (if any) and between a period (if any).
        /// </summary>
        PagedResultModel<PublicContentPage> GetGenericPages(int rootNodeId, IList<int> contentTypeTags, IList<int> categoryTags,
            IList<int> marketTags, IList<int> authorTags,
            string searchText, CultureInfo language, int pageSize = 5, int pageNum = 1, DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Gets the public pages base on given "content type tags", "internal tags", "category tags", "market tags", "contributor tags", "topic tags"
        /// under a root page (if any) and between a period (if any).
        /// </summary>
        PagedResultModel<PublicContentPage> GetGenericPagesExtend(int rootNodeId, IList<int> contentTypeTags, IList<int> contentInternalTags, IList<int> categoryTags,
            IList<int> marketTags, IList<int> authorTags,
            string searchText, CultureInfo language, bool enablePodcastRss, int pageSize = 5, int pageNum = 1, DateTime? fromDate = null, DateTime? toDate = null, bool isGetAll = false);

        /// <summary>
        /// Gets the blog posts by paged search from Find's index base on specified category tags, content tags, author tags, topic tags and language.
        /// The blog posts are sorted by publish date desc.
        /// </summary>
        /// <param name="rootNodeId">The id of the root node.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNum">The page number.</param>
        /// <param name="contentTypeTags">The content type tags.</param>
        /// <param name="locationTags">The topic tags.</param>
        /// <param name="categoryId">The current category</param>
        /// <param name="language">The language.</param>
        /// <returns></returns>
        PagedResultModel<PublicContentPage> GetRelatedTagsContent(int pageSize, int pageNum, IList<int> contentTypeTags, IList<int> locationTags, int categoryId, CultureInfo language);

        PagedResultModel<EventPage> GetLatestEvents(CultureInfo language, int pageSize = 4,
            bool onlyGetFutureEvent = true);

        /// <summary>
        /// Gets the pages visible for sitemap generation based on siteSettings.
        /// </summary>
        /// <param name="siteSettings">The site settings.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<SitemapPageDetail>> GetPagesVisibleForSitemap(SiteSettingsPage siteSettings,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the related podcast from find index base on category, topic & hash tags.
        /// The podcast are sorted by publish date desc.
        /// </summary>
        /// <param name="currentPageId">The id of the current page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="seriesId">>The series id of the current page.</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="hashTags">The hash tags.</param>
        /// <param name="marketList">The list of globalization markets.</param>
        /// <param name="language">The language.</param>
        /// <param name="episodeNumber">The episode number.</param>
        /// <returns></returns>
        PagedResultModel<PodcastPage> GetRelatedPodcast(int currentPageId, int seriesId, int pageSize, IList<int> categoryTags,
            IList<string> hashTags, IList<int> marketList, CultureInfo language, int episodeNumber);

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
        PagedResultModel<MarketplaceProductPage> GetMarketplaceProduct(string searchText, List<KeyValuePair<string, string>> features, string sorting, string searchType, int pageSize = 10,
            int pageNum = 1);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        PagedResultModel<MarketplaceProductPage> GetAllMarketplaceProductByCompany(string companyId);

        public Task<PagingModel<RelatedContentDetail>> GetRelatedContentByWordCloud(int currentPageId,
            string wordClouds, CultureInfo language, int pageNumber = 1, int pageSize = 3);

        /// <summary>
        /// Get upcoming events from specific date
        /// </summary>
        /// <param name="language"></param>
        /// <param name="categoryTags"></param>
        /// <param name="marketTags"></param>
        /// <param name="contentInternalTags"></param>
        /// <param name="inputDateTime"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        PagedResultModel<EventPage> GetUpcomingEvents(CultureInfo language, AscendingSortedSet<int> categoryTags, AscendingSortedSet<int> marketTags,
            AscendingSortedSet<int> contentInternalTags, DateTime inputDateTime, int pageSize = 3);

        /// <summary>
        /// Get pasts events from specific date
        /// </summary>
        /// <param name="language"></param>
        /// <param name="categoryTags"></param>
        /// <param name="marketTags"></param>
        /// <param name="contentInternalTags"></param>
        /// <param name="inputDateTime"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        PagedResultModel<EventPage> GetPastEvents(CultureInfo language, AscendingSortedSet<int> categoryTags, AscendingSortedSet<int> marketTags,
            AscendingSortedSet<int> contentInternalTags, DateTime inputDateTime, int pageSize = 3);
        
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
        Task<PagedResultModel<ProductPage>> GetRAppProduct(string searchText, List<KeyValuePair<string, string>> features, string sorting, string searchType, int pageSize = 10,
            int pageNum = 1);
    }
}
