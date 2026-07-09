using Ericsson.Core;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Website.Extensions
{
    public static class HttpContextBaseExtensions
    {
        public static void DisableIndexing(this HttpContext httpContext)
        {
            httpContext.Response.Headers.Add(Global.ResponseHeaders.XRobotsTag, Global.RobotConfiguration.NoindexNofollow);
        }
    }
}