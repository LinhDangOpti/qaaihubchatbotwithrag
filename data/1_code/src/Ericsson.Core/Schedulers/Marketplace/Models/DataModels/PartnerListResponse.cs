using System.Collections.Generic;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.Marketplace.Models.DataModels
{
    public class PartnerListResponse
    {
        [JsonProperty("paginationData")]
        public PaginationData PaginationData { get; set; }

        [JsonProperty("partners")]
        public List<Partner> Partners { get; set; }
    }
}