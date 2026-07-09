using System.Collections.Generic;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class MarketplaceGenericListPageModel : PageViewModel<MarketplaceGenericListPage>
    {
        public ICollection<MarketplaceFeature> MarketplaceFeatures { get; set; }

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

        public MarketplaceGenericListPageModel(MarketplaceGenericListPage currentPage) : base(currentPage)
        {
        }
    }
}