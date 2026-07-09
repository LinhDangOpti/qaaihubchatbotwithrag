using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models.TagPage
{
    public class TagPageRequest : BaseListingQuery, ILocationFilter
    {
        [BindProperty(Name = "page")]
        public override int PageNum { get; set; } = 1;
        [BindNever]
        public override int PageSize { get; set; } = Global.PageSizes.TagPageSize;
        public int? UserMarket { get; set; }
        public string Locs { get; set; }
        [BindNever] public IList<int> LocIds { get; set; }
        public bool DisableLocationDetect { get; set; }
        public int CategoryId { get; set; }
        [BindNever]
        public IList<int> TypeIds { get; set; }
        public string Types { get; set; }
    }
}
