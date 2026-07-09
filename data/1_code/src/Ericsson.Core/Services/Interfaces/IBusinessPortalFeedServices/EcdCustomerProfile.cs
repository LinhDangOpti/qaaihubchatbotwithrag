using Newtonsoft.Json;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices
{
    public class EcdCustomerProfile
    {
        [JsonProperty("signum")]
        public string Signum { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
    }
}