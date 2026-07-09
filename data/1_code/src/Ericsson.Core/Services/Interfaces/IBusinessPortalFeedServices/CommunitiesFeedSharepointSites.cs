using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices
{
    public class CommunitiesFeedSharepointSites
    {
        public ICollection<ExtranetSite> Sites { get; set; }

        public CommunitiesFeedSharepointSites()
        {
            Sites = new HashSet<ExtranetSite>();
        }
    }
}