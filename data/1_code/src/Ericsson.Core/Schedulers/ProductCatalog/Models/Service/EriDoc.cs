using System;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    public class EriDoc
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("documentNumber")]
        public string DocumentNumber { get; set; }

        [JsonProperty("documentType")]
        public string DocumentType { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("objectId")]
        public string ObjectId { get; set; }

        [JsonProperty("revision")]
        public string Revision { get; set; }

        [JsonProperty("size")]
        public long Size { get; set; }
    }
}
