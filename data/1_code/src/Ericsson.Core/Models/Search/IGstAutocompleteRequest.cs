namespace Ericsson.Core.Models.Search
{
    public interface IGstAutocompleteRequest
    {
        string Query { get; set; }

        string NOPId { get; set; }

        string Username { get; set; }
        int UserMarketId { get; set; }
    }
}
