using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models.GenericList
{
    public class GenericListingRequest : BaseListingQuery, ILocationFilter
    {
        public int PageId { get; set; }
        [BindNever]
        public override int PageSize { get; set; } = Global.PageSizes.GenericListingPageSize;
        public int? UserMarket { get; set; }
        public string Locs { get; set; }
        [BindNever]
        public IList<int> LocIds { get; set; }
        public bool DisableLocationDetect { get; set; }

        public string Cats { get; set; }
        [BindNever]
        public IList<int> CatIds { get; set; }

        public string FromDate { get; set; }
        [BindNever]
        public DateTime? FromDateTime { get; set; }
        public string ToDate { get; set; }
        [BindNever]
        public DateTime? ToDateTime { get; set; }
    }
}
