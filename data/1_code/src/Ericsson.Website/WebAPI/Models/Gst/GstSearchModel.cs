using Ericsson.Core.Models.Search;

namespace Ericsson.Website.WebApi.Models.Gst
{
    /// <summary>
    /// Model class for Search API controllers.
    /// </summary>
    /// <seealso cref="WebApiModel" />
    public class GstSearchModel : WebApiModel
    {
        public IGstSearchResult SearchResult { get; set; }
    }
}