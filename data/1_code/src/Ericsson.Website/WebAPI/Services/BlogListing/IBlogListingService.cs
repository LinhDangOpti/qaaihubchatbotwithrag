using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.WebApi.Models.BlogListing;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using EPiServer.Core;

namespace Ericsson.Website.WebAPI.Services.BlogListing
{
    public interface IBlogListingService : IRequestCacheKeyBuilder<BlogListingRequest>
    {
        /// <summary>
        /// Get all contributors from epi find without hitting database
        /// </summary>
        /// <param name="contributorRootId">root contributor</param>
        /// <param name="language">language to filter</param>
        /// <returns></returns>
        Task<List<ContributorDetail>> GetOrSetAllContributors(ContentReference contributorRootId, string language);
        
        ListWithPagingModel<PublicContentModel> BuildApiModel(BlogListingRequest blogListingRequest,
            bool shouldCache = true);

        /// <summary>
        /// Gets the blog posts by paged search from Find's index base on specified category tags, content tags, author tags, topic tags and language.
        /// The blog posts are sorted by publish date desc.
        /// </summary>
        /// <param name="requestCacheKey"></param>
        /// <param name="rootNodeId">The id of the root node.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNum">The page number.</param>
        /// <param name="queryText">The text to search for</param>
        /// <param name="categoryTags">The category tags.</param>
        /// <param name="contentTypeTags">The content type tags.</param>
        /// <param name="authorTags">The author tags.</param>
        /// <param name="marketTags"></param>
        /// <returns></returns>
        PagedResultModel<PublicContentPage> GetBlogPosts(string requestCacheKey, int rootNodeId, int pageSize,
            int pageNum, string queryText, IList<int> categoryTags, IList<int> contentTypeTags, IList<int> authorTags,
            IList<int> marketTags);

        PagedResultModel<PublicContentPage> GetBlogPosts(BlogListingRequest blogListingRequest);
    }
}
