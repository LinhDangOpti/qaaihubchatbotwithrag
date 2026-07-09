using Newtonsoft.Json;

namespace Ericsson.Core.Services.Interfaces.QbankApiServices
{
    public class GeometryInfoResponse
    {
        [JsonProperty("geometry")]
        public Coordinates Coordinates { get; set; }

        [JsonProperty("definitions")]
        public GeometryDefinition Definitions { get; set; }

        [JsonProperty("readableType")]
        public string ReadableType { get; set; }
    }
}
