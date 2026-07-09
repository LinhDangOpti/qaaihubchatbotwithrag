using EPiServer.Framework.Cache;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations
{
    /// <summary>
    /// Service used to work with memory cache for host name mapping
    /// </summary>
    public sealed class HostnameMappingMemoryCacheService : IHostnameMappingCacheService
    {
        private const string CACHE_KEY = "ALL_HOSTNAME_MAPPINGS";
        private readonly IWebsiteCache _cacheService;

        public HostnameMappingMemoryCacheService(ICachingProviderFactory cachingProviderFactory)
        {
            this._cacheService = cachingProviderFactory.Create();
        }

        public Task<List<HostnameMappingReadModel>> GetAllAsync()
        {
            try
            {
                _cacheService.TryGet(CACHE_KEY, out List<HostnameMappingReadModel> result);
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                return Task.FromException<List<HostnameMappingReadModel>>(ex);
            }
        }

        public Task PurgeAsync()
        {
            try
            {
                _cacheService.Remove(CACHE_KEY);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                return Task.FromException(ex);
            }
        }

        public Task SetAsync(List<HostnameMappingReadModel> data)
        {
            try
            {
                _cacheService.Insert(CACHE_KEY, data, new CacheEvictionPolicy(TimeSpan.FromDays(1), CacheTimeoutType.Undefined));
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                return Task.FromException(ex);
            }
        }
    }
}
