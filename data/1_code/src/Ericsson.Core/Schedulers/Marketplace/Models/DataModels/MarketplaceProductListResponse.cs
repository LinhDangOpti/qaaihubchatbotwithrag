using System.Collections.Generic;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.Marketplace.Models.DataModels
{
    public class MarketplaceProductListResponse
    {
        [JsonProperty("paginationData")]
        public PaginationData PaginationData { get; set; }

        [JsonProperty("products")]
        public List<MarketplaceProduct> Products { get; set; }
    }
}