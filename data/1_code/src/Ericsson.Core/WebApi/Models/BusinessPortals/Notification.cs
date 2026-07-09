using Newtonsoft.Json;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    public class Notification
    {
        public string BulletinId { get; set; }

        public string AccountId { get; set; }

        public string Signum { get; set; }
    }

    public class ReadNotificationResponse
    {
        [JsonProperty("success")]
        public string Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}