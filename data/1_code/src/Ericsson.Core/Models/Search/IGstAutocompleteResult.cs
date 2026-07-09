using System.Collections.Generic;

namespace Ericsson.Core.Models.Search
{
	public interface IGstAutocompleteResult
    {
        string QueryString { get; set; }

        IList<IAutocompleteSuggestion> Suggestions { get; set; }
    }
}