using System.Collections.Generic;
using Ericsson.Core.Models.Search;
using Newtonsoft.Json;

namespace Ericsson.GstSearch.Models
{
    public class AutocompleteResponse
    {
        [JsonProperty("query")]
        public string Query { get; set; }

        [JsonProperty("queryString")]
        public string QueryString { get; set; }

        [JsonProperty("suggestions")]
        public IList<Suggestion> Suggestions { get; set; }

        [JsonProperty("errorMessages")]
        public IList<ErrorMessage> ErrorMessages { get; set; }
    }

    public class Suggestion : IAutocompleteSuggestion
    {
        [JsonProperty("_count")]
        public int Count { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }
}