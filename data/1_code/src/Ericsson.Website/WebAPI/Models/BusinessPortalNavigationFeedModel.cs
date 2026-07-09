using Ericsson.Website.WebApi.Models.Entities;
using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models
{
    public class BusinessPortalNavigationFeedModel : WebApiModel
    {
        public IList<NavigationFeedModel> Header { get; set; }
        public FooterFeedModel Footer { get; set; }
        public IList<MarketItemModel> GlobalizationCountries { get; set; }
        public NavigationFeedModel AccountReport { get; set; }
        public List<NavigationFeedModel> ProfileMenuLinks { get; set; }
    }
}