using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models.LatestNews
{
    public class LatestNewsRequest: BaseListingQuery, ILocationFilter
    {
        [BindNever]
        public override int PageSize { get; set; } = Global.PageSizes.NewsListingPageSize;
        public string Cats { get; set; }
        [BindNever] public IList<int> CatIds { get; set; }
        public string Locs { get; set; }
        [BindNever] public IList<int> LocIds { get; set; }
        public string TypeFilters { get; set; }
        [BindNever] public IList<int> TypeIds { get; set; }
        public string FromDate { get; set; }
        [BindNever] public DateTime? FromDateTime { get; set; }
        public string ToDate { get; set; }
        [BindNever] public DateTime? ToDateTime { get; set; }
        public int? UserMarket { get; set; }
        public bool DisableLocationDetect { get; set; }
    }
}
