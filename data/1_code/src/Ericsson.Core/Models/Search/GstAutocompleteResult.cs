using System.Collections.Generic;

namespace Ericsson.Core.Models.Search
{
    public class GstAutocompleteResult: IGstAutocompleteResult
    {
        public string QueryString { get; set; }

        public IList<IAutocompleteSuggestion> Suggestions { get; set; }
    }
}
