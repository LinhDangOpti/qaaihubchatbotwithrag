using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class Highlight
    {
        [JsonProperty("header")]
        public string Header { get; set; }

        [JsonProperty("highlightTypes")]
        public List<HighlightType> HighlightTypes { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("preambleText")]
        public string PreambleText { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("urlText")]
        public string UrlText { get; set; }
    }
}
