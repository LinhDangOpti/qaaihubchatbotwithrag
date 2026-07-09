using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Polly;

namespace Ericsson.Core.WebApi.Helpers
{
    /// <summary>This class contains extension methods to retrieve items from Polly context.</summary>
    public static class PollyContextExtensions
    {
        /// <summary>Try get the logger from Poly context</summary>
        /// <param name="context">The context.</param>
        /// <param name="logger">The logger.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public static bool TryGetLogger(this Context context, out IWebsiteLogger logger)
        {
            if (context.TryGetValue(PollyConstants.Logger, out var loggerObject) && loggerObject is IWebsiteLogger theLogger)
            {
                logger = theLogger;
                return true;
            }

            logger = null;
            return false;
        }

        /// <summary>Try get the API client from Polly Context.</summary>
        /// <param name="context">The context.</param>
        /// <param name="apiClient">The API client.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public static bool TryGetApiClient(this Context context, out IApiClient<BaseClientType> apiClient)
        {
            if (context.TryGetValue(PollyConstants.ApiClient, out var apiClientObject) && apiClientObject is IApiClient<BaseClientType> theApiClient)
            {
                apiClient = theApiClient;
                return true;
            }

            apiClient = null;
            return false;
        }

        /// <summary>Try get the API configuration from Polly Context.</summary>
        /// <param name="context">The context.</param>
        /// <param name="apiConfiguration">The API configuration.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public static bool TryGetApiConfiguration(this Context context, out ApiConfiguration apiConfiguration)
        {
            if (context.TryGetValue(PollyConstants.ApiConfiguration, out var apiConfigurationObject) && apiConfigurationObject is ApiConfiguration theApiConfiguration)
            {
                apiConfiguration = theApiConfiguration;
                return true;
            }

            apiConfiguration = null;
            return false;
        }
    }
}
