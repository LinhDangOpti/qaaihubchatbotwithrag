using Ericsson.Website.WebApi.Models.Entities;
using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models
{
    /// <summary>
    /// Model class for API controllers to get mega menu in header and footer items.
    /// </summary>
    /// <seealso cref="WebApiModel" />
    public class HeaderFooterFeedModel : WebApiModel
    {
        public IList<NavigationFeedModel> Data { get; set; }
    }
}