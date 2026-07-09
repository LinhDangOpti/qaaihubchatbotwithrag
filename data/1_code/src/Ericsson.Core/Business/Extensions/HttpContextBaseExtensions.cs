using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Business.Extensions
{
    /// <summary>
    /// Extension method to modify http context
    /// </summary>
    public static class HttpContextExtensions
    {
        private const string NoCache = "no-cache, no-store, must-revalidate, max-age=0";

        public static HttpContext SetStatusCode(this HttpContext context, int statusCode)
        {
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            return context;
        }

        public static HttpContext RedirectPermanent(this HttpContext context, string url)
        {
            context.Response.Clear();
            context.Response.Redirect(url, true);
            return context;
        }

        /// <summary>
        /// Set & add no-store, no-cache Response header to clear all caches (Server, CDN, client)
        /// </summary>
        public static void SetResponseNocacheNostore(this HttpContext context)
        {
            context.SetResponseCacheControl(NoCache);
        }

        /// <summary>
        /// Set Edge-Cache-Tag for outgoing response to instruct CDNs to cache the response with specified tag
        /// </summary>
        public static void SetResponseEdgeCacheTag(this HttpContext context, string edgeCacheTag)
        {
            // CF headers
            //context.Response.Headers["Cache-Tag"] = StringHelpers.GetActualEdgeCacheTagHeader(edgeCacheTag);
        }

        /// <summary>
        /// Set Cache-Control header along with related headers for CDN like Cloudflare.
        /// </summary>
        /// <param name="contex"></param>
        /// <param name="value"></param>
        public static void SetResponseCacheControl(this HttpContext context, string value)
        {
            context.Response.Headers[Global.ResponseHeaders.CacheControl] = value;
            context.Response.Headers[Global.ResponseHeaders.CdnCacheControl] = value;
        }
        
        public static bool IsEdge(this HttpContext httpContext)
        {
            if (httpContext == null || !httpContext.Request.Headers.ContainsKey(Global.ResponseHeaders.UserAgent))
                return false;

            string userAgent = httpContext.Request.Headers[Global.ResponseHeaders.UserAgent].ToString();
            return userAgent.Contains("Edg/");
        }
    }
}