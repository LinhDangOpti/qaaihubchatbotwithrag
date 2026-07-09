using System.Collections.Generic;

namespace Ericsson.Core.Models.Search
{
    public class GstSearchResult : IGstSearchResult
    {
        public IGstSearchRequest Request { get; set; }

        public IList<IWebsiteSearchHit> Hits { get; set; }

        public int TotalHits { get; set; }
    }
}