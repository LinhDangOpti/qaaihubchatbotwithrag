using Ericsson.Core;
using Hangfire.Dashboard;
using System.Linq;

namespace Ericsson.Website.Initialization
{
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // Allow all authenticated users to see the Dashboard (potentially dangerous).
            return Global.CmsAdmins.Any(t => httpContext.User.IsInRole(t));
        }
    }
}
