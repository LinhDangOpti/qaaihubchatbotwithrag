using System.Net.Http;
using Ericsson.Configuration;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models.Dds;
using Polly.Registry;

namespace Ericsson.Core.WebApi
{
    /// <summary>
    /// Class to get an access token from api client by doing oauth call.
    /// </summary>
    public class PortalApiClient : ApiClient, IApiClient<Ebiz>
    {
        public PortalApiClient(IApiHelper apiHelper, IWebsiteLogger logger, ICachingProviderFactory cachingProviderFactory,
            IBaseDdsService<ApiAccessToken> apiAccessTokenService, IReadOnlyPolicyRegistry<string> policyRegistry, GeneralConfiguration generalConfiguration, IHttpClientFactory httpClientFactory)
            : base(apiHelper, logger, cachingProviderFactory, apiAccessTokenService, policyRegistry, generalConfiguration, httpClientFactory)
        {
        }

        protected override string AccessTokenCacheKey => Global.TokenCacheKeys.EBusiness;
    }
}