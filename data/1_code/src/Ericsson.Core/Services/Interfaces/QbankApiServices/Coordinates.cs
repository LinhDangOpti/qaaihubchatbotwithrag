using Newtonsoft.Json;

namespace Ericsson.Core.Services.Interfaces.QbankApiServices
{
    public class Coordinates
    {
        [JsonProperty("x")]
        public double Left { get; set; }

        [JsonProperty("y")]
        public double Top { get; set; }
    }
}
