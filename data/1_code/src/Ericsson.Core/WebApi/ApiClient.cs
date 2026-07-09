#nullable enable
using EPiServer.Framework.Cache;
using Ericsson.Configuration;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Ericsson.Core.WebApi.Models.Dds;
using Polly.Registry;
using Polly.Timeout;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.WebApi
{
    /// <summary>
    /// Class to get an access token from api client by doing oauth call.
    /// </summary>
    public abstract class ApiClient : IApiClient<BaseClientType>
    {
        protected readonly IWebsiteLogger Logger;
        protected readonly IApiHelper ApiHelper;
        protected readonly IWebsiteCache WebsiteCache;
        protected readonly IBaseDdsService<ApiAccessToken> ApiAccessTokenService;
        protected readonly GeneralConfiguration GeneralConfiguration;
        private readonly IHttpClientFactory _httpClientFactory;

        static ApiClient()
        {
            RemoveAllTokensApplication();
        }

        public ApiClient()
        {
            Logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            ApiHelper = ServiceLocator.Current.GetInstance<IApiHelper>();
            WebsiteCache = ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create(true);
            ApiAccessTokenService = ServiceLocator.Current.GetInstance<IBaseDdsService<ApiAccessToken>>();
            GeneralConfiguration = ServiceLocator.Current.GetInstance<GeneralConfiguration>();
            _httpClientFactory = ServiceLocator.Current.GetInstance<IHttpClientFactory>();
            _tokenTimeoutPolicy =
                ServiceLocator.Current.GetInstance<IReadOnlyPolicyRegistry<string>>()
                    .Get<AsyncTimeoutPolicy>(Global.PollyStrategies.ApiGatewayTokenStrategy);
        }

        /// <summary>
        /// The token request timeout Polly policy
        /// </summary>
        private readonly AsyncTimeoutPolicy _tokenTimeoutPolicy;

        protected ApiClient(IApiHelper apiHelper, IWebsiteLogger logger,
            ICachingProviderFactory cachingProviderFactory, IBaseDdsService<ApiAccessToken> apiAccessTokenService,
            IReadOnlyPolicyRegistry<string> policyRegistry,
            GeneralConfiguration generalConfiguration, 
            IHttpClientFactory httpClientFactory)
        {
            Logger = logger;
            ApiHelper = apiHelper;
            WebsiteCache = cachingProviderFactory.Create(true);
            ApiAccessTokenService = apiAccessTokenService;
            GeneralConfiguration = generalConfiguration;
            _httpClientFactory = httpClientFactory;
            
            // Token request timeout Polly policy
            _tokenTimeoutPolicy =
                policyRegistry.Get<AsyncTimeoutPolicy>(Global.PollyStrategies.ApiGatewayTokenStrategy);
        }

        protected abstract string AccessTokenCacheKey { get; }

        /// <summary>Configures the http request message before sending. This method will add the Authorization &amp; Accept headers.</summary>
        /// <param name="message">The message.</param>
        /// <param name="apiConfig">The API configuration.</param>
        /// <param name="accept">The accept.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public async Task<HttpRequestMessage> ConfigureMessage(HttpRequestMessage message, ApiConfiguration apiConfig, string? accept = null)
        {
            //add query parameters if any
            if (apiConfig.QueryParams!= null && apiConfig.QueryParams.Any())
            {
                var queryParams = string.Join("&", apiConfig.QueryParams.Select(q => $"{q.Key}={q.Value}"));
                message.RequestUri = new UriBuilder(new Uri(apiConfig.RequestUri))
                {
                    Query = queryParams
                }.Uri;
            }
            else
            {
                message.RequestUri = new Uri(apiConfig.RequestUri);
            }
            
            if (!string.IsNullOrWhiteSpace(accept))
            {
                message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));
            }

            //Add custom headers if any
            if (apiConfig.Headers != null && apiConfig.Headers.Any())
            {
                foreach (var header in apiConfig.Headers)
                {
                    message.Headers.Add(header.Key, header.Value);
                }
            }
            
            var apiService = apiConfig.ApiService?.ToLowerInvariant();
            if (!GeneralConfiguration.ServicesNeedAuthorization.Contains(apiService))
            {
                return message;
            }
            // Attempt to get cached token from Memory & DB
            var token = await GetToken(apiConfig);

            if (string.IsNullOrWhiteSpace(token))
            {
                return message;
            }
            try
            {
                // Use the token as a bearer in the authentication header of the api call to chosen service
                message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                message.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true };
            }
            catch (Exception e)
            {
                Logger.Error($"Error setting http message header. Exception: {e}");
            }

            return message;
        }

        private static readonly ConcurrentDictionary<string, SemaphoreSlim> GetTokenSemaphoreSlims = new();

        /// <summary>
        /// Perform the API token request & cache the token in DB & server memory.
        /// </summary>
        /// <param name="apiConfig">The API configuration.</param>
        /// <returns></returns>
        public virtual async Task<string> GetToken(ApiConfiguration apiConfig)
        {
            // Need to get DB token again.
            // If DB token changed during that time, other instances may have acquired a new token.
            if (TryGetTokenFromMachine(apiConfig, out var token))
            {
                return token.TokenValue;
            }

            var newToken = await GenerateTokenNoError(apiConfig);
            return newToken?.TokenValue ?? string.Empty;
        }

        public virtual async Task<ApiAccessToken?> GenerateTokenNoError(ApiConfiguration apiConfig,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await GenerateToken(apiConfig, cancellationToken);
            }
            catch (Exception)
            {
                // ignored
                return null;
            }
        }

        public virtual async Task<ApiAccessToken?> GenerateToken(ApiConfiguration apiConfig,
            CancellationToken cancellationToken = default)
        {
            var tokenName = apiConfig.TokenCacheKey;
            var stopwatch = Stopwatch.StartNew();

            Console.WriteLine("---------------------------------------------------------------------------------------------");
            Console.WriteLine(
                $"-------------------Starting Get Token of {tokenName}-{apiConfig.ApiKey} -------------------");
            // due to we have many token getter, we need to create semaphore lock for each token type
            var getTokenSemaphore = GetTokenSemaphoreSlims.GetOrAdd(tokenName, new SemaphoreSlim(1, 1));
            try
            {
                var getTokenTime = DateTime.UtcNow;
                await getTokenSemaphore.WaitAsync(cancellationToken);

                // if previously request has created token, we return token instead
                // get token time less than active token created time mean the token was be refresh by other task at same time
                if (TryGetTokenFromMachine(apiConfig, out var token) && getTokenTime < token.CreatedTime)
                {
                    Logger.Error(
                        $"------------------Token of {tokenName}-{apiConfig.ApiKey} was already populated from last time---------------");
                    return token;
                }
                
                // make sure current token has been remove
                RemoveTokenFromMachine(apiConfig);
                var tokenFromApi = await GetTokenFromApi(apiConfig, cancellationToken);
                if (tokenFromApi?.Succeeded != true)
                {
                    throw new Exception(tokenFromApi?.ResponseError);
                }
                Console.WriteLine("--------------------Token was generated SUCCESSFULLY--------------------------");
                var storeToken = StoreTokenToMachine(apiConfig, tokenFromApi);
                return storeToken;

            }
            catch (Exception e)
            {
                Logger.Error(e, "--------------------Get token with locking error---------------------------------");
                throw;
            }
            finally
            {
                getTokenSemaphore.Release();
                stopwatch.Stop();
                Console.WriteLine($"-------------------Total time for this regenerate token take: {stopwatch.Elapsed}----------");
                Console.WriteLine("---------------------------------------------------------------------------------------------");
            }

        }

        private async Task<AuthorizationResult?> GetTokenFromApi(ApiConfiguration apiConfig,
            CancellationToken cancellationToken = default)
        {
            Logger.Error($"Get token for type {apiConfig.RequestUri} at {DateTime.UtcNow}");

            var tokenUrl = apiConfig.ApiKey;
            var clientId = apiConfig.ClientId;
            var clientSecret = apiConfig.ClientSecret;
            
            var requestTokenMessage = ConstructTokenRequestMessage(tokenUrl, clientId, clientSecret, apiConfig);

            try
            {
                using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
                // Create polly context

                var response = await _tokenTimeoutPolicy
                    .ExecuteAsync(async ctx => await httpClient.SendAsync(requestTokenMessage, cancellationToken), cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync(cancellationToken);
                    if (string.IsNullOrWhiteSpace(responseData))
                    {
                        responseData = $"[{response.StatusCode}]-{response.ReasonPhrase}";
                    }
                    throw new Exception(responseData);
                }

                var result = ApiHelper.ExtractAuthorizationResponseToModel(response);
                Logger.Information($"New token of {apiConfig.TokenCacheKey} was fetched at {DateTime.UtcNow}");
                return result;
            }
            catch (Exception exception)
            {
                Logger.Error(exception, exception.Message);
                return AuthorizationResult.Error(exception.Message);
            }
        }

        /// <summary>Constructs the token request message.
        /// This method can be overriden in derived class as different API endpoints may need different information in token request message.</summary>
        /// <param name="tokenUrl">The token URL.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="clientSecret">The client secret.</param>
        /// <param name="apiConfig">The API configuration.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        protected virtual HttpRequestMessage ConstructTokenRequestMessage(string tokenUrl, string clientId, string clientSecret, ApiConfiguration apiConfig)
        {
            var reqUri = new Uri(tokenUrl);
            var requestTokenMessage = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = reqUri,
                Content = string.IsNullOrEmpty(apiConfig.Scope) ? new StringContent("grant_type=client_credentials") : new StringContent($"grant_type=client_credentials&scope={apiConfig.Scope}")
            };

            requestTokenMessage.Content.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded") { CharSet = "UTF-8" };
            var encodedPair = ApiHelper.Base64Encode($"{clientId}:{clientSecret}");
            requestTokenMessage.Headers.TryAddWithoutValidation("Authorization", $"Basic {encodedPair}");

            return requestTokenMessage;
        }

        /// <summary>
        /// Save the access token to database & server's memory cache.
        /// </summary>
        /// <param name="apiConfiguration"></param>
        /// <param name="result">The toke request result.</param>
        public virtual ApiAccessToken SaveAccessTokenToDb(ApiConfiguration apiConfiguration, AuthorizationResult result)
        {
            // Delete the existing token in DB
            var tokenName = apiConfiguration.TokenCacheKey;

            // Insert the token into database
            // Note: We'll cache the token by expiration time - 60 seconds. The 60 seconds subtracted to account for transfer & saving time.
            var accessToken = result.Response.AccessToken;
            var expires = result.Response.ExpiresIn;

            var apiAccessToken = new ApiAccessToken
            {
                TokenName = tokenName,
                TokenValue = accessToken,
                ExpireDate = DateTime.UtcNow.AddSeconds(expires - 60),
                CreatedTime = DateTime.UtcNow
            };

            ApiAccessTokenService.Save(apiAccessToken);

            return apiAccessToken;
        }

        private void SaveAccessTokenToMemory(ApiConfiguration apiConfiguration, ApiAccessToken accessToken)
        {
            var tokenName = apiConfiguration.TokenCacheKey;
            // Insert a cached version into memory cache for faster access.
            var expiration = accessToken.ExpireDate - DateTime.UtcNow;
            WebsiteCache.Insert(tokenName, accessToken, new CacheEvictionPolicy(expiration, CacheTimeoutType.Absolute));
        }

        public virtual ApiAccessToken? GetDbCachedAccessToken(ApiConfiguration apiConfiguration)
        {
            var tokenName = apiConfiguration.TokenCacheKey;
            // If the web server doesn't have access token im memory, look into DB for access token
            var dbApiAccessToken = ApiAccessTokenService.ListAll().FirstOrDefault(t =>
                string.Equals(t.TokenName, tokenName, StringComparison.InvariantCultureIgnoreCase));

            // DB token expiration time must be minimum 5 mins, otherwise we'll request new token.
            return dbApiAccessToken;
        }
        
        private bool TryGetTokenFromMachine(ApiConfiguration apiConfig, out ApiAccessToken token)
        {
            var tokenName = apiConfig.TokenCacheKey;

            // First, check the web server memory cache to see if it has the API key
            if (WebsiteCache.TryGet(tokenName, out token))
            {
                return true;
            }

            var dbToken = GetDbCachedAccessToken(apiConfig);
            if (dbToken == null)
            {
                return false;
            }

            if (dbToken.ExpireDate <= DateTime.UtcNow.AddMinutes(5))
            {
                return false;
            }

            token = dbToken;
            SaveAccessTokenToMemory(apiConfig, dbToken);
            return true;

        }

        private ApiAccessToken StoreTokenToMachine(ApiConfiguration apiConfiguration, AuthorizationResult token)
        {
            // Save access token to DB & memory
           var dbAccessToken= SaveAccessTokenToDb(apiConfiguration, token);
           SaveAccessTokenToMemory(apiConfiguration, dbAccessToken);

           return dbAccessToken;
        }

        private void RemoveTokenFromMachine(ApiConfiguration apiConfiguration)
        {
            var tokenName = apiConfiguration.TokenCacheKey;
            WebsiteCache.Remove(tokenName);

            var allExistingTokens = ApiAccessTokenService.ListAll()?.Where(t =>
                string.Equals(t.TokenName, tokenName, StringComparison.InvariantCultureIgnoreCase)) ?? [];
            foreach (var existingToken in allExistingTokens)
            {
                ApiAccessTokenService.Delete(existingToken);
            }
        }

        private static void RemoveAllTokensApplication()
        {
            try
            {
                ServiceLocator.Current.GetInstance<IBaseDdsService<ApiAccessToken>>().DeleteAll();
            }
            catch (Exception e)
            {
                InjectServicesHelper.WebLogger.Error(e, "Remove all token of api client error");
            }
        }
        
    }
}