using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    /// <summary>
    /// View model for Latest News Page
    /// </summary>
    /// <seealso cref="LatestNewsPage" />
    public class LatestNewsPageModel : PageViewModel<LatestNewsPage>
    {
        /// <summary>
        /// Gets or sets the list of selectable categories.
        /// </summary>
        /// <value>
        /// The categories.
        /// </value>
        public IEnumerable<SelectListItem> Categories { get; set; }

        /// <summary>
        /// Gets or sets the list of selectable locations (Page's location is the Visible for Market tag property).
        /// </summary>
        /// <value>
        /// The locations.
        /// </value>
        public IEnumerable<SelectListItem> Locations { get; set; }

        /// <summary>
        /// Gets or sets the global market identifier.
        /// </summary>
        /// <value>
        /// The global market identifier.
        /// </value>
        public int GlobalMarketId { get; set; }

        /// <summary>
        /// Gets or sets the initial list of items when the page is loaded for the first time.
        /// Subsequence listing action on the page is done through Ajax call to WebAPI.
        /// This implementation is used to support Search Engine Indexing of the site.
        /// The object type should be ListWithPagingModel&lt;NewsPageModel&gt;
        /// </summary>
        /// <value>
        /// The initial list.
        /// </value>
        public object InitialList { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="LatestNewsPageModel"/> class.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        public LatestNewsPageModel(LatestNewsPage currentPage) : base(currentPage)
        {
            Locations = Enumerable.Empty<SelectListItem>();
            Categories = Enumerable.Empty<SelectListItem>();
        }
    }
}