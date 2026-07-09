using Ericsson.Core.Models.Search;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Search
{
    public interface IGstSearchProvider
    {
		Task<IGstSearchResult> Search(IGstSearchRequest request);

        Task<IGstAutocompleteResult> Autocomplete(IGstAutocompleteRequest request);
        
        Task ClickTracking(IGstClickTrackingRequest request);
	}
}