using Ericsson.Core.Business.Extensions;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Middleware
{
    /// <summary>
    /// Prevent browser to cache ms office file response
    /// </summary>
    public class MsOfficeLinkPrefetchMiddleware
    {
        private readonly RequestDelegate _next;

        public MsOfficeLinkPrefetchMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            if (Is(httpContext, HttpMethods.Get, HttpMethods.Head) && IsMsOffice(httpContext))
            {
                httpContext.Response.StatusCode = StatusCodes.Status200OK;
                httpContext.SetResponseNocacheNostore();
                httpContext.Response.Headers[Constants.Pragma] = "no-cache";
                await httpContext.Response.WriteAsync("OK");
            }
            else
            {
                await _next(httpContext);
            }
        }

        private static bool Is(HttpContext context, params string[] methods)
        {
            var requestMethod = context.Request.Method;
            return methods.Any(method => StringComparer.OrdinalIgnoreCase.Equals(requestMethod, method));
        }

        private static readonly Regex _msOfficeUserAgent = new Regex(
            @"(^Microsoft Office\b)|([\(;]\s*ms-office\s*[;\)])",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static bool IsMsOffice(HttpContext context)
        {
            var headers = context.Request.Headers;

            if (headers.TryGetValue("User-Agent", out var userAgent))
            {
                return _msOfficeUserAgent.IsMatch(userAgent)
                       || !string.IsNullOrWhiteSpace(headers[Constants.XOfficeMajorVersion]);
            }

            return false;
        }
    }
}
