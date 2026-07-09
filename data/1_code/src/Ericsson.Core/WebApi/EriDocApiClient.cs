using Ericsson.Configuration;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Ericsson.Core.WebApi.Models.Dds;
using Polly.Registry;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Ericsson.Core.WebApi
{
    /// <summary>
    /// Class to get an access token from api client by doing oauth call.
    /// </summary>
    public class EriDocApiClient : ApiClient, IApiClient<EriDoc>
    {
        public EriDocApiClient(IApiHelper apiHelper, IWebsiteLogger logger,
            ICachingProviderFactory cachingProviderFactory,
            IBaseDdsService<ApiAccessToken> apiAccessTokenService, IReadOnlyPolicyRegistry<string> policyRegistry,
            GeneralConfiguration generalConfiguration, IHttpClientFactory httpClientFactory)
            : base(apiHelper, logger, cachingProviderFactory, apiAccessTokenService, policyRegistry,
                generalConfiguration, httpClientFactory)
        {
        }

        protected override string AccessTokenCacheKey => Global.TokenCacheKeys.Eridoc;

        protected override HttpRequestMessage ConstructTokenRequestMessage(string tokenUrl, string clientId,
            string clientSecret, ApiConfiguration apiConfig)
        {
            var reqUri = new Uri(tokenUrl);
            var requestTokenMessage = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = reqUri,
                Content = new StringContent($"grant_type=client_credentials&scope={apiConfig.Scope}")
            };

            requestTokenMessage.Content.Headers.ContentType =
                new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded") { CharSet = "UTF-8" };

            var encodedPair = ApiHelper.Base64Encode($"{clientId}:{clientSecret}");
            requestTokenMessage.Headers.TryAddWithoutValidation("Authorization", $"Basic {encodedPair}");
            return requestTokenMessage;
        }
    }
}