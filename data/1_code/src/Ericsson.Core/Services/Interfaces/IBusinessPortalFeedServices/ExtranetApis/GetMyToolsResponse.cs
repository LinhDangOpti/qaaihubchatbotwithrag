using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis
{
    public class GetMyToolsResponse
    {
        public IEnumerable<MyToolResponse> ToolList { get; set; } = Enumerable.Empty<MyToolResponse>();
        //public List<MyToolResponse> ToolList { get; set; } = new List<MyToolResponse>();

        public GetLastVisitedAppResponse LastVisitedApplicationData { get; set; }
    }
}