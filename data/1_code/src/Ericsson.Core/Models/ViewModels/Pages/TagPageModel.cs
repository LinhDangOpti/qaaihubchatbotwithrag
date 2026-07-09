using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class TagPageModel : PageViewModel<TagPage>
    {
        public IEnumerable<SelectListItem> ContentTypes { get; set; }

        public IEnumerable<SelectListItem> Locations { get; set; }

        [Obsolete("Use the GlobalMarketId instead")]
        public MarketTagPage GlobalLocation { get; set; }

        public int GlobalMarketId { get; set; }

        /// <summary>
        /// Gets or sets the initial list of items when the page is loaded for the first time.
        /// Subsequence listing action on the page is done through Ajax call to WebAPI.
        /// This implementation is used to support Search Engine Indexing of the site.
        /// The object type should be ListWithPagingModel&lt;TagModel&gt;
        /// </summary>
        /// <value>
        /// The initial list.
        /// </value>
        public object InitialList { get; set; }

        public TagPageModel(TagPage currentPage) : base(currentPage)
        {
            ContentTypes = new List<SelectListItem>();
            Locations = new List<SelectListItem>();
        }
    }
}