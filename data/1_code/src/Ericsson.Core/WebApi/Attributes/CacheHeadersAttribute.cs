
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.User;
using Ericsson.Core.Business.Extensions;

namespace Ericsson.Core.WebApi.Attributes
{
    /// <summary>
    /// Apply cache control header for an API.
    /// </summary>
    /// <seealso cref="ActionFilterAttribute" />
    public class CacheHeadersFilterAttribute : ActionFilterAttribute
    {
        private readonly Injected<IUserService> _userService;
        /// <summary>
        /// Corresponds to MustRevalidate HTTP header - indicates whether the origin server requires revalidation of a cache entry on any subsequent use when the cache entry becomes stale
        /// </summary>
        public bool MustRevalidate { get; set; }

        /// <summary>
        /// Corresponds to CacheControl MaxAge HTTP header (in seconds)
        /// </summary>
        public int ClientTimeSpan { get; set; }

        /// <summary>
        /// Corresponds to CacheControl NoCache HTTP header
        /// </summary>
        public bool NoCache { get; set; }

        /// <summary>
        /// Corresponds to CacheControl Private HTTP header. Response can be cached by browser but not by intermediary cache
        /// </summary>
        public bool Private { get; set; }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
            ApplyCacheHeaders(context.HttpContext);
        }

        protected virtual void ApplyCacheHeaders(HttpContext httpContext)
        {
            var response  = httpContext?.Response;

            if (response == null) return;

            //no-cache for CMS user
            if (_userService.Service.IsCmsUser())
            {
                httpContext.SetResponseNocacheNostore();
            }
            else
            {
                if (ClientTimeSpan > 0 || MustRevalidate || Private)
                {
                    var cacheControlSb = new StringBuilder($"max-age={ClientTimeSpan}");
                    if (MustRevalidate)
                    {
                        cacheControlSb.Append(",must-revalidate");
                    }

                    cacheControlSb.Append(Private ? ",private" : ",public");
                    response.Headers[Global.ResponseHeaders.CacheControl] = cacheControlSb.ToString();
                }
                else if (NoCache)
                {
                    response.Headers[Global.ResponseHeaders.CacheControl] = "no-cache";
                    response.Headers.Add(Global.ResponseHeaders.Pragma, "no-cache");
                }
            }
        }
    }
}
