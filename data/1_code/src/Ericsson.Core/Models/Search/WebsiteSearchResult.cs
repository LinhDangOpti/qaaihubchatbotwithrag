using System.Collections.Generic;

namespace Ericsson.Core.Models.Search
{
    public class WebsiteSearchResult : IWebsiteSearchResult
    {
        public IWebsiteSearchRequest Request { get; set; }

        public IList<IWebsiteSearchHit> Hits { get; set; }

        public int TotalHits { get; set; }
    }
}