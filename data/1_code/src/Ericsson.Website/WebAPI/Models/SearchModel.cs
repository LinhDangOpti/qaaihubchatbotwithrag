using Ericsson.Core.Models.Search;

namespace Ericsson.Website.WebApi.Models
{
    /// <summary>
    /// Model class for Search API controllers.
    /// </summary>
    /// <seealso cref="WebApiModel" />
    public class SearchModel : WebApiModel
    {
        public IWebsiteSearchResult SearchResult { get; set; }
    }
}