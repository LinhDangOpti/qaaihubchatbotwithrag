using Ericsson.Core.Services.Implementations;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Middleware
{
    /// <summary>
    /// Override the host located in host name mapper
    /// </summary>
    public class OverwriteHostMiddleware
    {
        private readonly RequestDelegate _next;

        public OverwriteHostMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IHostnameMappingReadService hostnameMappingService)
        {
            HostnameMappingReadModel hostnameMapping = await hostnameMappingService.GetMappingAsync(context.Request.Host.Value);
            if (hostnameMapping != null && hostnameMapping.IsActive)
            {
                context.Request.Host = new HostString(hostnameMapping.ToHost);
                context.Items.Add(CdnSwitcher.IS_COMING_FROM_CF, true);
            }

            // Call the next delegate/middleware in the pipeline.
            await _next(context);
        }
    }
}