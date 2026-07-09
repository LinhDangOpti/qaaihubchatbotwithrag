using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace Ericsson.Infrastructure.Middleware;

public class AddHeadersMiddleware
{
    private readonly RequestDelegate _requestDelegate;

    public AddHeadersMiddleware(RequestDelegate requestDelegate)
    {
        _requestDelegate = requestDelegate;
    }

    public async Task Invoke(HttpContext httpContext)
    {
        // Add referrer policy for all request. This security header was set by CF before but we need to set it from
        // server to work with custom policy from marketo block

        if (!httpContext.Response.Headers.ContainsKey(Constants.ReferrerPolicy))
            httpContext.Response.Headers.Add(Constants.ReferrerPolicy, new StringValues("same-origin"));
        
        await _requestDelegate(httpContext);
    }
}