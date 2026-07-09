using Ericsson.Core.Helpers;
using Newtonsoft.Json;

namespace Ericsson.Core.WebApi.Models.BusinessPortals
{
    /// <summary>
    /// Model class for user's application sent from business portal.
    /// </summary>
    public class Application
    {
        [JsonProperty("systemId")]
        public int SystemId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("linkTitle")]
        public string LinkTitle { get; set; }

        [JsonProperty("groupId")]
        public int GroupId { get; set; }

        [JsonProperty("categoryId")]
        public int? CategoryId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("displayType")]
        public string DisplayType { get; set; }

        [JsonProperty("isLastVisitedApp")]
        public bool IsLastVisitedApp { get; set; }
    }
}
