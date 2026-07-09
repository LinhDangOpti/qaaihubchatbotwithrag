using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.WebApi.Models.BlogListing;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class BlogStartPageModel : PageViewModel<BlogStartPage>
    {
        public IEnumerable<SelectListItem> Categories { get; set; }

        public IEnumerable<SelectListItem> Contributors { get; set; }
        
        public IEnumerable<ContributorDetail> AllContributors { get; set; }

        public IEnumerable<SelectListItem> Locations { get; set; }

        public int GlobalMarketId { get; set; }

        /// <summary>
        /// The content type tag (Blog Post) page Id for filter on
        /// </summary>
        public int BlogPostTagId { get; set; }

        /// <summary>
        /// Gets or sets the initial list of items when the page is loaded for the first time.
        /// Subsequence listing action on the page is done through Ajax call to WebAPI.
        /// This implementation is used to support Search Engine Indexing of the site.
        /// The object type should be ListWithPagingModel&lt;BlogPostModel&gt;
        /// </summary>
        /// <value>
        /// The initial list.
        /// </value>
        public object InitialList { get; set; }

        public BlogStartPageModel(BlogStartPage currentPage) : base(currentPage)
        {
            Contributors = Enumerable.Empty<SelectListItem>();
            Categories = Enumerable.Empty<SelectListItem>();
            Locations = Enumerable.Empty<SelectListItem>();
            BlogPostTagId = -1;
        }
    }
}
