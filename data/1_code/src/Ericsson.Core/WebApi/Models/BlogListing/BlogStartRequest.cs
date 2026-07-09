using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models.BlogListing
{
    /// <summary>
    /// Blog listing request 
    /// </summary>
    public class BlogListingRequest : BaseListingQuery, ILocationFilter
    {
        [BindProperty(Name = "page")]
        public override int PageNum { get; set; } = 1;
        [BindProperty(Name = "id")]
        public int RootPageId { get; set; }
        [BindNever]
        public override int PageSize { get; set; } = Global.PageSizes.BlogListingPageSize;
        public string Authors { get; set; }
        [BindNever] public IList<int> AuthorIds { get; set; }
        public string Cats { get; set; }
        [BindNever] public IList<int> CatIds { get; set; }
        public int? UserMarket { get; set; }
        public string Locs { get; set; }
        [BindNever] public IList<int> LocIds { get; set; }
        public bool DisableLocationDetect { get; set; }
        public string Channel { get; set; }

        [BindNever]
        public IList<int> ContentTypeTagIds { get; set; }
    }
}
