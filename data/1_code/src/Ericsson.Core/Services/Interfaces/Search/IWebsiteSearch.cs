using Ericsson.Core.Models.Search;

namespace Ericsson.Core.Services.Interfaces.Search
{
	public interface IWebsiteSearch
	{
		IWebsiteSearchResult Search(IWebsiteSearchRequest request);
	}
}