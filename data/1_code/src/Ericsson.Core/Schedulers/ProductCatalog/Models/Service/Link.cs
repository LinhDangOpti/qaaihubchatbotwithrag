using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class Link
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("urlText")]
        public string UrlText { get; set; }
    }
}
