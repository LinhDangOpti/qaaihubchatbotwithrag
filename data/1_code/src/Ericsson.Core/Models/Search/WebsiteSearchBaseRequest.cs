namespace Ericsson.Core.Models.Search
{
    public class WebsiteSearchBaseRequest : IWebsiteSearchRequest
    {
        public string Username { get; set; }

        public string NOPId { get; set; }

        public string Query { get; set; }

        public string Language { get; set; }
        
        public int Page { get; set; }

        public int PerPage { get; set; }

        public string Sort { get; set; }

        public string Location { get; set; }

        public WebsiteSearchBaseRequest()
        {
            PerPage = 10;
            Page = 1;
        }
    }
}