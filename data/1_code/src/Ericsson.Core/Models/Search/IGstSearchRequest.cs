namespace Ericsson.Core.Models.Search
{
    public interface IGstSearchRequest
    {
        string Username { get; set; }
        string NOPId { get; set; }
        string Query { get; set; }
        string Language { get; set; }
        int PerPage { get; set; }
        int ScrollSize { get; set; }
        int Page { get; set; }
        string Sort { get; set; }
        string Location { get; set; }
        string Criteria { get; set; }
        string Sources { get; set; }
        string Categories { get; set; }
        string ContentTypes { get; set; }
        int UserMarketId { get; set; }
    }
}
