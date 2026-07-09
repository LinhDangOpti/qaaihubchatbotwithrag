using Ericsson.Core.Models.Search;

namespace Ericsson.GstSearch.Models
{
    public class GstSearchRequest : IGstSearchRequest
    {
        public string Criteria { get; set; }

        public string Sources { get; set; }

        public string Categories { get; set; }

        public string ContentTypes { get; set; }
        public int UserMarketId { get; set; }

        public string Username { get; set; }

        public string NOPId { get; set; }

        public string Query { get; set; }

        public string Language { get; set; }

        public int Page { get; set; }

        public int PerPage { get; set; }

        public int ScrollSize { get; set; }

        public string Sort { get; set; }

        public string Location { get; set; }

        public GstSearchRequest()
        {
            PerPage = 10;
            Page = 1;
        }
    }
}