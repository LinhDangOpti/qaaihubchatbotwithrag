using Ericsson.Core.Models.Search;

namespace Ericsson.GstSearch.Models
{
    public class GstAutocompleteRequest : IGstAutocompleteRequest
    {
        public string Username { get; set; }

        public string NOPId { get; set; }

        public string Query { get; set; }

        public int UserMarketId { get; set; }
    }
}