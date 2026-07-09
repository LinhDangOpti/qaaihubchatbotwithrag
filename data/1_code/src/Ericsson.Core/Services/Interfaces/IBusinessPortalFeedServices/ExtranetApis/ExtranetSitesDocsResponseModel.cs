using System;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis
{
    public class ExtranetSitesDocsResponseModel
    {
        public Uri SiteUrl { get; set; }
        public string[] Message { get; set; }
        public ICollection<ExtranetSitesDocDetailsResponseModel> Documents { get; set; }

        public ExtranetSitesDocsResponseModel()
        {
            Documents = new HashSet<ExtranetSitesDocDetailsResponseModel>();
        }
    }
}