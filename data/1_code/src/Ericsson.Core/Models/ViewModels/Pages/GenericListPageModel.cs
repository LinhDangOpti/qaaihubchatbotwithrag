using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    /// <summary>
    /// View model for Generic List Page
    /// </summary>
    /// <seealso cref="GenericListPage" />
    public class GenericListPageModel : PageViewModel<GenericListPage>
    {
        /// <summary>
        /// Gets or sets the list of selectable categories.
        /// </summary>
        /// <value>
        /// The categories.
        /// </value>
        public IEnumerable<SelectListItem> Categories { get; set; }

        /// <summary>
        /// Gets or sets the initial list of items when the page is loaded for the first time.
        /// Subsequence listing action on the page is done through Ajax call to WebAPI.
        /// This implementation is used to support Search Engine Indexing of the site.
        /// The object type should be ListWithPagingModel&lt;PublicContentModel&gt;
        /// </summary>
        /// <value>
        /// The initial list.
        /// </value>
        public object InitialList { get; set; }

        public IEnumerable<SelectListItem> Locations { get; set; }

        public int GlobalMarketId { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericListPageModel"/> class.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        public GenericListPageModel(GenericListPage currentPage) : base(currentPage)
        {
            Categories = Enumerable.Empty<SelectListItem>();
            Locations = Enumerable.Empty<SelectListItem>();
        }
    }
}