namespace Ericsson.Core.Models.Search
{
    public interface IWebsiteSearchRequest
    {
        string Username { get; set; }
        string NOPId { get; set; }
        string Query { get; set; }
        string Language { get; set; }
        int PerPage { get; set; }
        int Page { get; set; }
        string Sort { get; set; }
        string Location { get; set; }
    }
}
