using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class ErkPlayId
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("kalturaId")]
        public string KalturaId { get; set; }

        [JsonProperty("objectId")]
        public string ObjectId { get; set; }

        [JsonProperty("thumbUrl")]
        public string ThumbUrl { get; set; }
    }
}
