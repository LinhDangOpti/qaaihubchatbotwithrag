using EPiServer.Framework.Cache;
using Ericsson.Configuration.SsoSettings;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.CookieAuthentication;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Services
{
    public class CookieInformationService : ICookieInformationService
    {
        private readonly IWebsiteCache _websiteCache;
        private readonly IRedisCacheHelpers _redisCacheHelpers;
        private readonly IWebsiteLogger _websiteLogger;
        private readonly SsoSettingsSection _ssoSettingsSection;
        
        private const string ClaimSessionCacheFormat = "_claim_session_{0}";
        
        public const string ClaimCookieSessionId = "_claim_session_Id";

        private CacheEvictionPolicy CookieSessionCacheEvictionPolicy => new(_ssoSettingsSection.OpenIdConnectCookieExpiration, CacheTimeoutType.Sliding);

        /// <summary>
        /// max time to wait for connect from redis
        /// </summary>
        private readonly TimeSpan _redisTimeout = TimeSpan.FromMilliseconds(1500);

        public CookieInformationService(
            ICachingProviderFactory cachingProviderFactory,
            IRedisCacheHelpers redisCacheHelpers,
            IWebsiteLogger websiteLogger,
            SsoSettingsSection ssoSettingsSection)
        {
            _websiteCache = cachingProviderFactory.Create();
            _redisCacheHelpers = redisCacheHelpers;
            _websiteLogger = websiteLogger;
            this._ssoSettingsSection = ssoSettingsSection;
        }

        public async Task CreateCustomStoreCookieKey(CookieSigningInContext signingInContext)
        {
            if (signingInContext?.Principal?.Identity is not ClaimsIdentity claimsIdentity)
                return;
            // create random session key for single user session, each login session will have different key
            var random = new Random().Next(1, 9);
            var userUniqueId = $"{claimsIdentity.GetSignum() ?? string.Empty}_{DateTime.Now:yyyy.MM.dd HH:mm:ss:ffff}_{random}";
            var currentSessionCacheKey = string.Format(ClaimSessionCacheFormat, userUniqueId);
            
            // add session key to user claim and then send it back to client as authentication cookie
            // this session key will be use for getting user claims from memory through cache
            claimsIdentity.AddCustomClaim(ClaimCookieSessionId, currentSessionCacheKey);

            var ticket = new AuthenticationTicket(signingInContext.Principal, signingInContext.Properties,
                signingInContext.Scheme.Name);
            await InsertCache(currentSessionCacheKey, ticket.Clone());
        }

        public async Task InsertCache(string key, AuthenticationTicket data, bool toLocal = true, bool toRedis = true)
        {
            try
            {
                // need to insert claims with session key to memory
                if (toLocal)
                {
                    _websiteCache.Remove(key);
                    _websiteCache.Insert(key, data, CookieSessionCacheEvictionPolicy);
                }

                // insert to redis in case multiple instances when the key isn't created in other instances it'll look up in redis database
                if (toRedis)
                {
                    await InsertCacheToRedis(key, data).WaitAsync(_redisTimeout);
                }
            }
            catch (TimeoutException timeoutException)
            {
                _websiteLogger.Error(timeoutException, $"Have error when get data from redis: timeout error");
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "Save cookie authentication ticket fail");
            }
        }

        public async Task<AuthenticationTicket> GetCache(string key, bool updateLocalFromRedisWhenMissing = true)
        {
            var errorCacheKey = $"error_{key}";
            var websiteCache = GetWebsiteCache(key);
            if (websiteCache != null)
            {
                return websiteCache;
            }

            try
            {
                // stop when has error
                if (SessionHasError(errorCacheKey))
                {
                    return null;
                }

                websiteCache = await ReCreateAuthenticationTicketFromRedis(key).WaitAsync(_redisTimeout);

            }
            catch (TimeoutException timeoutException)
            {
                _ = RemoveRedisCache(key);
                _websiteLogger.Error(timeoutException, $"Have error when get data from redis: timeout error");
            }
            catch (Exception e)
            {
                _ = RemoveRedisCache(key);
                _websiteLogger.Error(e, "get cache error");
            }

            if (websiteCache == null)
            {
                // markup current session has error
                _websiteCache.Insert(errorCacheKey, 1, new CacheEvictionPolicy(TimeSpan.FromMinutes(5), CacheTimeoutType.Absolute));
            }
            else if (updateLocalFromRedisWhenMissing && !SessionHasError(errorCacheKey))
            {
                _websiteCache.Remove(key);
                _websiteCache.Insert(key, websiteCache, CookieSessionCacheEvictionPolicy);
            }

            return websiteCache;

        }

        private async Task RemoveRedisCache(string key)
        {
            try
            {
                await _redisCacheHelpers.Delete(key);
            }
            catch (Exception exception)
            {
                _websiteLogger.Error(exception, "RemoveRedisCache error");
            }
        }

        private bool SessionHasError(string errorCacheKey)
        {
            return _websiteCache.TryGet<int>(errorCacheKey, out var existedCacheItem) && existedCacheItem == 1;
        }

        public async Task<bool> RemoveCache(string key)
        {
            try
            {
                _websiteCache.Remove(key);
                await _redisCacheHelpers.Delete(key).WaitAsync(_redisTimeout);
                return true;
            }
            catch (TimeoutException timeoutException)
            {
                _websiteLogger.Error(timeoutException, $"Have error when get data from redis: timeout error");
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "Cookie Custom Authentication ticket remove fail");
            }

            return false;
        }

        /// <summary>
        /// Get authentication ticket directly from memory cache
        /// </summary>
        /// <param name="key">user session key </param>
        /// <returns>authentication ticket of current user</returns>
        private AuthenticationTicket GetWebsiteCache(string key)
        {
            return _websiteCache.TryGet<AuthenticationTicket>(key, out var webCache) ? webCache : null;
        }

        /// <summary>
        /// Re-create user authentication in case the user information has been remove from memory
        /// Usually use when user request suddenly switched instances
        /// </summary>
        /// <param name="key">user session key</param>
        /// <returns>Authentication ticket of current user</returns>
        private async Task<AuthenticationTicket> ReCreateAuthenticationTicketFromRedis(string key)
        {
            try
            {
                var existedTicket = await _redisCacheHelpers.Get<AuthenticationTicketReduce>(key);
                if (existedTicket != null)
                {
                    var claimPrincipal = new ClaimsPrincipal(new ClaimsIdentity(existedTicket.ClaimList.Select(m => m.CreateClaim()), existedTicket.AuthenticationType));

                    var rebuildTicket = new AuthenticationTicket(claimPrincipal, existedTicket.Properties, existedTicket.AuthenticationScheme);
                    return rebuildTicket;
                }
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "Cookie Custom Authentication ticket recreate from redis fail");
            }
            return null;

        }

        /// <summary>
        /// Insert user authentication ticket to redis
        /// </summary>
        /// <param name="key">user session key</param>
        /// <param name="data">Current user session authentication data</param>
        /// <returns></returns>
        private async Task<AuthenticationTicket> InsertCacheToRedis(string key, AuthenticationTicket data)
        {
            try
            {
                if (data.Principal.Identity is ClaimsIdentity claimsIdentity)
                {
                    var listClaims = claimsIdentity.Claims.Select(claim => new ClaimReduce(claim)).ToList();

                    // to store data in redis, need to serialize data as json string
                    // but origin authentication ticket can't be serialized as json string so we need to store nescessary information 
                    var redisData = new AuthenticationTicketReduce()
                    {
                        AuthenticationType = claimsIdentity.AuthenticationType,
                        Properties = data.Properties,
                        ClaimList = listClaims,
                        AuthenticationScheme = data.AuthenticationScheme
                    };
                    await _redisCacheHelpers.Set(key, redisData, _ssoSettingsSection.OpenIdConnectCookieExpiration);
                }

                return data;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
