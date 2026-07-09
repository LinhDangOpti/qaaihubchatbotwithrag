using System.Collections.Generic;
using Newtonsoft.Json;

namespace Ericsson.Website.WebApi.Models.Entities
{
    public class BrightEdgeLink
    {
        public IList<BrightEdgeContentModel> Links { get; set; }
    }

    public class BrightEdgeContentModel
    {
        public string Url { get; set; }

        [JsonProperty("anchor_text")]
        public string AnchorText { get; set; }
        
        public string Desc { get; set; }
    }
}