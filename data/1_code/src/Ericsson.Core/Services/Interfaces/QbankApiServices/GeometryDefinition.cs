#nullable enable
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.QbankApiServices
{
    public sealed class GeometryDefinition
    {
        [JsonProperty("hs_title")]
        public string? Title { get; set; }

        [JsonProperty("hs_message")]
        public string? Message { get; set; }

        [JsonProperty("hs_link")]
        public string? Link { get; set; }

        [JsonProperty("hs_media")]
        public ICollection<string> Medias { get; set; } = new HashSet<string>();

        [JsonProperty("ca_organization")]
        public ICollection<string> Organization { get; set; } = new HashSet<string>();

        [JsonProperty("alt_text")]
        public string? AltText { get; set; }

        [JsonProperty("vidoid_kaltura")]
        public string? KalturaVideoId { get; set; }

        [JsonProperty("hotspot_colors")]
        public string? Color { get; set; }
    }
}
