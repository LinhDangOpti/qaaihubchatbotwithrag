using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Cache;
using Ericsson.Core.Services.Interfaces.Caching;
using System;
using System.Collections.Generic;
using EPiServer.ServiceLocation;

namespace Ericsson.Core.Services.Implementations.Caching
{
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Scoped)]
    public class NoCache : IWebsiteCache
    {
        public void Remove(string key)
        {
            return;
        }

        public void Insert(string key, object value, string cachingRuleName)
        {
            return;
        }

        public void Insert(string key, object value, CacheEvictionPolicy dependencies)
        {
            return;
        }

        public object Get(string key)
        {
            return null;
        }

        public bool TryGet<T>(string key, out T cacheItem)
        {
            cacheItem = default;
            return false;
        }

        public CacheEvictionPolicy GetCacheEvictionPolicy()
        {
            return new CacheEvictionPolicy(TimeSpan.Zero, CacheTimeoutType.Absolute);
        }

        public CacheEvictionPolicy GetCacheEvictionPolicy(TimeSpan timelimit, CacheTimeoutType cacheTimeoutType)
        {
            return null;
        }

        public CacheEvictionPolicy GetCacheEvictionPolicy(ContentReference reference)
        {
            return null;
        }

        public CacheEvictionPolicy GetCacheEvictionPolicy(ContentReference[] references)
        {
            return null;
        }

        public CacheEvictionPolicy GetCacheEvictionPolicy(IEnumerable<ContentReference> roots, IEnumerable<ContentReference> references)
        {
            return null;
        }

        public void OnContentEvent(object sender, ContentEventArgs e)
        {
            return;
        }
    }
}
