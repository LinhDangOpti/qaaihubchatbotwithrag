using EPiServer.Framework.Web.Resources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Infrastructure.Provider
{
    /// <summary>
    /// Used to replace app insight client resource when no value found in configuration file
    /// </summary>
    public class CustomAppInsightsClientResource : IClientResourceProvider, IClientResourceRegistrator
    {
        public const string ClientResourceName = "epi.cloudplatform.cms.applicationInsights";
        public const string APPINSIGHTS_INSTRUMENTATIONKEYKEY = "APPINSIGHTS_INSTRUMENTATIONKEY";
        private readonly IEnumerable<ClientResource> _appInsightsClientResource = Enumerable.Empty<ClientResource>();
        private readonly string _applicationInsightKey;

        public CustomAppInsightsClientResource(
          IConfiguration configuration,
          ILogger<CustomAppInsightsClientResource> logger)
        {
            _applicationInsightKey = configuration["APPINSIGHTS_INSTRUMENTATIONKEY"];
            if (_applicationInsightKey == null)
            {
                logger.LogWarning("Missing application insight instrumentation key");
            }
            else
            {
                _appInsightsClientResource =
                    new ClientResource[1]
                    {
                        new()
                        {
                            Name = "epi.cloudplatform.cms.applicationInsights",
                            ResourceType = ClientResourceType.Script,
                            Dependencies = new List<string>(),
                            Path = "/static/js/app.insight.js",
                            Attributes = { { "defer", "true" } }
                        }
                    };
            }

        }

        public IEnumerable<ClientResource> GetClientResources() => _appInsightsClientResource;

        public void RegisterResources(IRequiredClientResourceList requiredResources)
        {
            if (!_appInsightsClientResource.Any())
            {
                return;
            }
            requiredResources
                .RequireHtmlInline(
                    $" <script>window.applicationInsightId='{_applicationInsightKey}'</script><link rel=\"preconnect\" href=\"https://www.js.monitor.azure.com.com/\" crossorigin=\"anonymous\" as=\"script\"><link rel=\"dns-prefetch\" href=\"https://www.js.monitor.azure.com.com/\" >")
                .AtHeader();

            requiredResources.Require("epi.cloudplatform.cms.applicationInsights").AtHeader();
        }
    }
}
