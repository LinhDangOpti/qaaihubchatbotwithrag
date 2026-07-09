using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class HighlightType
    {
        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
