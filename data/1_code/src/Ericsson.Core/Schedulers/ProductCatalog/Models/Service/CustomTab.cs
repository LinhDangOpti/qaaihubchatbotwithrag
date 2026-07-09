using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class CustomTab
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("sortOrder")]
        public int SortOrder { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
