using System;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis
{
    public class ExtranetSite
    {
        public long Id { set; get; }
        public string SiteName { get; set; }
        public Uri SiteUrl { get; set; }
        public bool IsRead { get; set; }
        public ICollection<ExtranetSitesDocDetailsResponseModel> Documents { get; set; }
    }
}