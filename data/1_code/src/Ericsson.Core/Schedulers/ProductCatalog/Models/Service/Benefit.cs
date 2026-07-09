using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class Benefit
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("sortOrder")]
        public int SortOrder { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }
}
