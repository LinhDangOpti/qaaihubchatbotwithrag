using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using EPiServer.Framework.Cache;
using Ericsson.Configuration.Kaltura;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Helpers;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models.Dds;
using Newtonsoft.Json;
using Polly.Registry;
using Polly.Timeout;
using Ericsson.Core.WebApi.Models.Kaltura;
using Polly;
using Newtonsoft.Json.Linq;

namespace Ericsson.Core.WebApi
{
    public class KalturaClient : IKalturaClient
    {
        private static KalturaSection KalturaConfig;
        protected readonly IBaseDdsService<ApiAccessToken> ApiAccessTokenService;
        protected readonly IWebsiteCache WebsiteCache;
        protected readonly IWebsiteLogger Logger;

        private const int Expiry = 84600;

        /// <summary>
        /// The token request timeout Polly policy
        /// </summary>
        private readonly AsyncTimeoutPolicy _tokenTimeoutPolicy;

        private static readonly string KalturaSessionName = "Kaltura_Session";

        private readonly IHttpClientFactory _httpClientFactory;

        public KalturaClient(KalturaSection kalturaConfig, 
            IBaseDdsService<ApiAccessToken> apiAccessTokenService, 
            IWebsiteLogger logger,
            IReadOnlyPolicyRegistry<string> policyRegistry,
            ICachingProviderFactory cachingProviderFactory, 
            IHttpClientFactory httpClientFactory)
        {
            KalturaConfig = kalturaConfig;
            ApiAccessTokenService = apiAccessTokenService;
            WebsiteCache = cachingProviderFactory.Create();
            Logger = logger;
            _httpClientFactory = httpClientFactory;

            // Token request timeout Polly policy
            _tokenTimeoutPolicy = policyRegistry.Get<AsyncTimeoutPolicy>(Global.PollyStrategies.ApiGatewayTokenStrategy);
        }

        public async Task<KalturaMediaEntry> GetMediaAsync(string entryId, int version = -1, bool useCache = false)
        {
            if(string.IsNullOrEmpty(entryId))
                return null;
            
            var kalturaMediaCacheKey = string.Format(Global.CacheKeys.GetKalturaMediaEntry, entryId, version);

            if (useCache && WebsiteCache.Get(kalturaMediaCacheKey) is KalturaMediaEntry kalturaMedia)
            {
                return kalturaMedia;
            }

            var kalturaSession = await StartWidgetSession();
                
            if(string.IsNullOrEmpty(kalturaSession))
                return null;
                
            var request = new MediaGetRequest
            {
                EntryId = entryId,
                Version = version,
                KS = kalturaSession
            };

            var mediaGetRequestMessage = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(KalturaConfig.GetMediaUrl),
                Content = new StringContent(JsonConvert.SerializeObject(request))
            };

            mediaGetRequestMessage.Content.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

            try
            {
                using var httpClient = _httpClientFactory.CreateClient();
                    
                // Create polly context
                var context = new Context($"{GetType().Name}.{nameof(GetMediaAsync)}-{Guid.NewGuid()}",
                    new Dictionary<string, object>
                    {
                        { PollyConstants.ApiClient, this },
                        { PollyConstants.Logger, Logger }
                    });

                var response = await _tokenTimeoutPolicy
                    .ExecuteAsync(async ctx => await httpClient.SendAsync(mediaGetRequestMessage), context);

                if (!response.IsSuccessStatusCode)
                {
                    Logger.Error($"Provider: {GetType().Name} - StatusCode: {response.StatusCode} - ReasonPhrase: {response.ReasonPhrase}] - Could not get data.\n{response.Content}");
                }
                else
                {
                    var responseString = response.Content.ReadAsStringAsync();
                    var responseObject = JObject.Parse(responseString.Result);
                    var serializedResponse = JsonConvert.SerializeObject(responseObject);

                    if (!string.IsNullOrWhiteSpace(serializedResponse))
                    {
                        var kalturaMediaEntry = JsonConvert.DeserializeObject<KalturaMediaEntry>(serializedResponse);
                        
                        WebsiteCache.Insert(kalturaMediaCacheKey, kalturaMediaEntry, 
                            WebsiteCache.GetCacheEvictionPolicy(TimeSpan.FromSeconds(Global.Timeout.OneHour), CacheTimeoutType.Absolute));

                        return kalturaMediaEntry;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, ex.Message);
            }

            return null;
        }

        private async Task<string> StartWidgetSession()
        {
            var session = GetMemoryCachedSession();
            if (string.IsNullOrWhiteSpace(session))
            {
                var dbToken = GetDbCachedSession();
                session = dbToken?.Item1;
                if (!string.IsNullOrWhiteSpace(session))
                {
                    SaveSessionToMemory(session, dbToken.Item2);
                }
            }

            // If token not exist (or not valid) in memory & DB, request token from API gateway.
            if (string.IsNullOrWhiteSpace(session))
            {
                session = await GetSessionAsync();
            }

            return session;
        }

        private async Task<string> GetSessionAsync()
        {
            var dbSession = GetDbCachedSession();

            if (dbSession != null && !string.IsNullOrWhiteSpace(dbSession.Item1))
            {
                var memorySession = GetMemoryCachedSession();

                if (string.IsNullOrWhiteSpace(memorySession) || !string.Equals(dbSession.Item1, memorySession))
                {
                    SaveSessionToMemory(dbSession.Item1, dbSession.Item2);
                    return dbSession.Item1;
                }
            }

            // Request access token from API gateway.
            var requestParams = new StartWidgetSessionRequest
            {
                WidgetId = $"_{KalturaConfig.PartnerId}", 
                Expiry = Expiry,
            };

            var requestTokenMessage = ConstructTokenRequestMessage(requestParams, KalturaConfig.StartWidgetSessionUrl);

            var widgetSession = string.Empty;

            try
            {
                using var httpClient = _httpClientFactory.CreateClient();
                
                // Create polly context
                var context = new Context($"{GetType().Name}.{nameof(GetSessionAsync)}-{Guid.NewGuid()}",
                    new Dictionary<string, object>
                    {
                        { PollyConstants.ApiClient, this },
                        { PollyConstants.Logger, Logger }
                    });

                var response = await _tokenTimeoutPolicy
                    .ExecuteAsync(async ctx => await httpClient.SendAsync(requestTokenMessage), context);

                if (!response.IsSuccessStatusCode)
                {
                    Logger.Error($"Provider: {GetType().Name} - StatusCode: {response.StatusCode} - ReasonPhrase: {response.ReasonPhrase}] - Could not get data.\n{response.Content}");
                }
                else
                {
                    var result = ExtractAuthorizationResponseToModel(response);
                    widgetSession = result.KS;

                    // Save access token to DB & memory
                    SaveSessionToDb(widgetSession, Expiry);
                    SaveSessionToMemory(widgetSession, TimeSpan.FromSeconds(Expiry - 5));
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, ex.Message);
            }

            return widgetSession;
        }

        private Tuple<string, TimeSpan> GetDbCachedSession()
        {
            // If the web server doesn't have access token im memory, look into DB for access token
            var dbApiAccessToken = ApiAccessTokenService.ListAll().FirstOrDefault(t =>
                string.Equals(t.TokenName, KalturaSessionName, StringComparison.InvariantCultureIgnoreCase));

            // DB token expiration time must be minimum 10 secs, otherwise we'll request new token.
            if (dbApiAccessToken != null && dbApiAccessToken.ExpireDate > DateTime.UtcNow.AddSeconds(10))
            {
                var remainingTime = dbApiAccessToken.ExpireDate.Subtract(DateTime.UtcNow);
                return new Tuple<string, TimeSpan>(dbApiAccessToken.TokenValue, remainingTime.Subtract(TimeSpan.FromSeconds(1)));
            }

            // Return null if access token is not in DB.
            return null;
        }

        /// <summary>
        /// Get the cached Kaltura Session from server memory or database.
        /// </summary>
        /// <returns></returns>
        private string GetMemoryCachedSession()
        {
            // First, check the web server memory cache to see if it has the API key
            if (WebsiteCache.TryGet(KalturaSessionName, out string token))
            {
                return token;
            }

            return null;
        }

        private void SaveSessionToMemory(string session, TimeSpan expiration)
        {
            // Insert a cached version into memory cache for faster access.
            WebsiteCache.Insert(KalturaSessionName, session,
                WebsiteCache.GetCacheEvictionPolicy(expiration, CacheTimeoutType.Absolute));
        }

        /// <summary>
        /// Save the access token to database & server's memory cache.
        /// </summary>
        private void SaveSessionToDb(string session, double expiry)
        {
            var existingSessionInDb = (ApiAccessTokenService.ListAll() ?? new List<ApiAccessToken>())
                .Where(t => string.Equals(t.TokenName, KalturaSessionName, StringComparison.InvariantCultureIgnoreCase));
            
            foreach (var item in existingSessionInDb)
            {
                ApiAccessTokenService.Delete(item);
            }

            // Delete the existing token in server memory cache (across all instances).
            WebsiteCache.Remove(KalturaSessionName);

            var apiAccessToken = new ApiAccessToken
            {
                TokenName = KalturaSessionName,
                TokenValue = session,
                ExpireDate = DateTime.UtcNow.AddSeconds(expiry - 5)
            };

            ApiAccessTokenService.Save(apiAccessToken);
        }

        private HttpRequestMessage ConstructTokenRequestMessage(StartWidgetSessionRequest request, string startWidgetSessionUrl)
        {
            var reqUri = new Uri(startWidgetSessionUrl);
            var requestTokenMessage = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = reqUri,
                Content = new StringContent(JsonConvert.SerializeObject(request))
            };

            requestTokenMessage.Content.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

            return requestTokenMessage;
        }

        private StartWidgetSessionResponse ExtractAuthorizationResponseToModel(HttpResponseMessage response)
        {
            try
            {
                var model = new StartWidgetSessionResponse();
                var responseString = response.Content.ReadAsStringAsync();
                var responseObject = JObject.Parse(responseString.Result);
                var serializedResponse = JsonConvert.SerializeObject(responseObject);
                if (!string.IsNullOrWhiteSpace(serializedResponse))
                {
                    model = JsonConvert.DeserializeObject<StartWidgetSessionResponse>(serializedResponse);
                }
                return model;
            }
            catch (HttpRequestException ex)
            {
                Logger.Error(ex);
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }

            return null;
        }
    }
}
