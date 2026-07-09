using System.Collections.Generic;

namespace Ericsson.Core.Models.Search
{
	public interface IWebsiteSearchResult
	{
        IWebsiteSearchRequest Request { get; set; }

        IList<IWebsiteSearchHit> Hits { get; set; }

		int TotalHits { get; set; }
    }
}