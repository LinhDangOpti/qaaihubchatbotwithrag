using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices
{
    public class GetMyToolsReadModel
    {
        public List<MyToolReadModel> ToolList { get; set; } = new List<MyToolReadModel>();
        public LastVisitedAppReadModel LastVisitedApplicationData { get; set; }
    }
}