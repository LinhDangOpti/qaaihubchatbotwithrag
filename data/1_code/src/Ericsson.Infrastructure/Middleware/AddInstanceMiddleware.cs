using System.Threading.Tasks;
using Ericsson.Core.ContentProviders.Initialization;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Infrastructure.Middleware;

/// <summary>
/// Add instance id to header response to determine request comes from which instance
/// </summary>
public class AddInstanceMiddleware
{
    private readonly RequestDelegate _requestDelegate;

    public AddInstanceMiddleware(RequestDelegate requestDelegate)
    {
        _requestDelegate = requestDelegate;
    }

    public async Task Invoke(HttpContext httpContext)
    {
        // Add new instance id for each instance
        httpContext.Response.Headers[Constants.InstanceId] = ContentProviderEventInitialization.InstanceIdentify.ToString("N");
        await _requestDelegate(httpContext);
    }
}