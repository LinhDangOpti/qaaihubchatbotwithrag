using Microsoft.ApplicationInsights;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Middleware
{
    /// <summary>
    /// Track exception to Application Insight
    /// </summary>
    public class AiExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly TelemetryClient _telemetryClient;

        public AiExceptionHandlerMiddleware(RequestDelegate next, TelemetryClient telemetryClient)
        {
            _next = next;
            _telemetryClient = telemetryClient;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _telemetryClient.TrackException(ex);
                throw;
            }
        }
    }
}
