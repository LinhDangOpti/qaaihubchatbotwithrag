using Ericsson.Core.Models.Search;

namespace Ericsson.Website.WebApi.Models.Gst
{
    /// <summary>
    /// Model class for Search API controllers.
    /// </summary>
    /// <seealso cref="WebApiModel" />
    public class GstAutocompleteModel : WebApiModel
    {
        public IGstAutocompleteResult AutocompleteResult { get; set; }
    }
}