using System.Net.Http;
using Ericsson.Configuration;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models.Dds;
using Polly.Registry;

namespace Ericsson.Core.WebApi
{
    public class MarketplaceApiClient : ApiClient, IApiClient<Marketplace>
    {
        public MarketplaceApiClient(IApiHelper apiHelper, IWebsiteLogger logger,
            ICachingProviderFactory cachingProviderFactory, IBaseDdsService<ApiAccessToken> apiAccessTokenService,
            IReadOnlyPolicyRegistry<string> policyRegistry, GeneralConfiguration generalConfiguration, IHttpClientFactory httpClientFactory) : base(apiHelper,
            logger, cachingProviderFactory, apiAccessTokenService, policyRegistry, generalConfiguration, httpClientFactory)
        {
        }

        protected override string AccessTokenCacheKey => Global.TokenCacheKeys.Marketplace;
    }
}