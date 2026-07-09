using System.Collections.Generic;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.Marketplace.Models.DataModels
{
    public class MarketplaceCategoryListResponse
    {
        [JsonProperty("paginationData")]
        public PaginationData PaginationData { get; set; }

        [JsonProperty("categories")]
        public List<MarketplaceCategory> Categories { get; set; }
    }
}