using System;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis
{
    public class ExtranetSitesDocDetailsResponseModel
    {
        public string DocTitle { get; set; }
        public DateTime? LastModifiedTime { get; set; }
        public Uri LinkingUrl { get; set; }
        public string ModifiedBy { get; set; }
        public Uri ParentLink { get; set; }
    }
}