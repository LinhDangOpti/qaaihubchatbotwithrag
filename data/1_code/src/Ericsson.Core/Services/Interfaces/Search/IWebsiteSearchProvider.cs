using Ericsson.Core.Models.Search;

namespace Ericsson.Core.Services.Interfaces.Search
{
	public interface IWebsiteSearchProvider
	{
		IWebsiteSearchResult Search(IWebsiteSearchRequest request);
	}
}