using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Cache;
using Ericsson.Configuration.CachingRules;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.ServiceLocation;

namespace Ericsson.Core.Services.Implementations.Caching
{
    /// <summary>
    /// Default cache implementation in the website.
    /// </summary>
    /// <seealso cref="T:Ericsson.Infrastructure.Caching.IWebsiteCache" />
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Singleton)]
    public class WebsiteCache : IWebsiteCache
    {
        private readonly IWebsiteLogger _log;
        private readonly IContentCacheKeyCreator _contentCacheKeyCreator;
        private readonly IContentCacheVersion _contentCacheVersion;
        private readonly IContentLoader _contentLoader;
        private readonly CachingRuleSection _cachingRuleSection;
        private static readonly object Lock = new object();


        public WebsiteCache(IWebsiteLogger log, CachingRuleSection cachingRuleSection,
            IContentCacheKeyCreator contentCacheKeyCreator, IContentCacheVersion contentCacheVersion, IContentLoader contentLoader)
        {
            _log = log;
            _cachingRuleSection = cachingRuleSection;
            _contentCacheKeyCreator = contentCacheKeyCreator;
            _contentCacheVersion = contentCacheVersion;
            _contentLoader = contentLoader;
        }

        /// <inheritdoc />
        public void Remove(string key)
        {
            CacheManager.Remove(key);
        }

        /// <inheritdoc />
        public void Insert(string key, object value, string cachingRuleName)
        {
            // Only insert the value if it is not null
            if (value == null) return;

            var cachingRule = _cachingRuleSection.Rules.FirstOrDefault(t => t.Name == cachingRuleName);

            if (cachingRule != null && Enum.TryParse(typeof(CacheTimeoutType), cachingRule.TimeoutType, true, out var result))
            {
                if (result != null)
                {
                    var cacheEvictionPolicy = new CacheEvictionPolicy(new TimeSpan(0, 0, cachingRule.TimeSpanSeconds),
                        (CacheTimeoutType)result);
                    lock (Lock)
                    {
                        CacheManager.Insert(key, value, cacheEvictionPolicy);
                    }
                }
            }
            else
            {
                _log.Warning($"CachingRule {cachingRuleName} was not found. Will not cache the data with key {key}");
            }
        }

        /// <inheritdoc />
        public void Insert(string key, object value, CacheEvictionPolicy dependencies)
        {
            // Only insert the value if it is not null
            if (value == null) return;

            lock (Lock)
            {
                try
                {
                    CacheManager.Insert(key, value, dependencies);
                }
                catch (Exception exception)
                {
                    _log.Error(exception, $"Failed to insert cache with these information: key: {key}, value: {value}.");
                }
            }
        }

        /// <inheritdoc />
        public object Get(string key)
        {
            return CacheManager.Get(key);
        }

        /// <inheritdoc />
        public bool TryGet<T>(string key, out T cacheItem)
        {
            bool foundKey;
            var cacheObject = Get(key);
            if (cacheObject != null)
            {
                cacheItem = (T)cacheObject;
                foundKey = true;
            }
            else
            {
                cacheItem = default(T);
                foundKey = false;
            }

            return foundKey;
        }

        /// <inheritdoc />
        public CacheEvictionPolicy GetCacheEvictionPolicy()
        {
            // IContentCacheKeyCreator.VersionKey must exists in the cache. Otherwise 
            // the entries are not cached (the key is removed when a remote server content is updated).
            // Version call ensures that the key is present
            // ReSharper disable once UnusedVariable
            var version = _contentCacheVersion.Version;
            return new CacheEvictionPolicy(new[] { _contentCacheKeyCreator.VersionKey });
        }

        /// <inheritdoc />
        public CacheEvictionPolicy GetCacheEvictionPolicy(TimeSpan timelimit, CacheTimeoutType cacheTimeoutType)
        {
            return new CacheEvictionPolicy(timelimit, cacheTimeoutType);
        }

        /// <inheritdoc />
        public CacheEvictionPolicy GetCacheEvictionPolicy(ContentReference reference)
        {
            return new CacheEvictionPolicy(null, new[] { _contentCacheKeyCreator.CreateCommonCacheKey(reference) });
        }

        /// <inheritdoc />
        public CacheEvictionPolicy GetCacheEvictionPolicy(ContentReference[] references)
        {
            if (references != null && references.Any())
            {
                var keys = references.Where(t => !ContentReference.IsNullOrEmpty(t))
                    .Select(t => _contentCacheKeyCreator.CreateCommonCacheKey(t));
                return new CacheEvictionPolicy(null, keys);
            }
            else
            {
                return GetCacheEvictionPolicy();
            }
        }

        /// <inheritdoc />
        public CacheEvictionPolicy GetCacheEvictionPolicy(IEnumerable<ContentReference> roots,
            IEnumerable<ContentReference> references)
        {
            var ancestorKeys = roots != null && roots.Any() ? roots.Select(GetMasterKeyForAncestor).ToList() : new List<string>();
            var referenceKeys = references != null && references.Any() ? references.Where(t => !ContentReference.IsNullOrEmpty(t))
                .Select(t => _contentCacheKeyCreator.CreateCommonCacheKey(t)).ToList() : new List<string>();

            referenceKeys.AddRange(ancestorKeys);

            if (referenceKeys.Any())
                return new CacheEvictionPolicy(null, referenceKeys);

            return GetCacheEvictionPolicy();
        }

        /// <summary>
        /// Invalidate cache entry when editor changed a content item (invalidate the cache entry that depends on its ancestors).
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EPiServer.ContentEventArgs"/> instance containing the event data.</param>
        public void OnContentEvent(object sender, EPiServer.ContentEventArgs e)
        {
            if (e == null) return;
            
            if (e.ContentLink != null && e.ContentLink != ContentReference.EmptyReference)
            {
                InvalidateCacheForContent(e.ContentLink);
            }

            if (e.TargetLink != null && e.TargetLink != ContentReference.EmptyReference)
            {
                InvalidateCacheForContent(e.TargetLink);
            }
        }

        private void InvalidateCacheForContent(ContentReference contentLink)
        {
            CacheManager.Remove(GetMasterKeyForAncestor(contentLink));

            CacheManager.Remove(_contentCacheKeyCreator.CreateCommonCacheKey(contentLink));
            
            var ancestors = _contentLoader.GetAncestors(contentLink);
            
            foreach (var ancestor in ancestors)
            {
                CacheManager.Remove(GetMasterKeyForAncestor(ancestor.ContentLink));
            }
        }

        private string GetMasterKeyForAncestor(ContentReference parent)
        {
            return $"Descendants:{parent.ID}";
        }
    }
}
