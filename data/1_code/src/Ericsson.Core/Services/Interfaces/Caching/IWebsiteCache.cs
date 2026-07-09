using System;
using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Cache;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    /// <summary>
    /// The interface for default cache implementation of the site.
    /// </summary>
    public interface IWebsiteCache
    {
        /// <summary>
        /// Remove item from the cache of all instances (servers).
        /// </summary>
        /// <param name="key"></param>
        void Remove(string key);

        /// <summary>
        /// Inserts the object to the cache with the specified key. Caching time will be determined by the caching rule name (specified in cachingRules section of web.config).
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="cachingRuleName">Name of the caching rule.</param>
        void Insert(string key, object value, string cachingRuleName);

        /// <summary>
        /// Inserts the object to the cache with the specified key and specified eviction policy.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="dependencies">The cache eviction policy.</param>
        void Insert(string key, object value, CacheEvictionPolicy dependencies);

        /// <summary>
        /// Gets the object from cache with the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        object Get(string key);

        /// <summary>
        /// Try to get an object from cache by key.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key">The key.</param>
        /// <param name="cacheItem">The cache item.</param>
        /// <returns>True if object exist in the cache, otherwise false.</returns>
        bool TryGet<T>(string key, out T cacheItem);

        /// <summary>
        /// Gets the default cache eviction policy of the site (by IContentCacheKeyCreator.VersionKey).
        /// </summary>
        /// <returns></returns>
        CacheEvictionPolicy GetCacheEvictionPolicy();

        /// <summary>
        /// Gets the cache eviction policy by timespan and timeout type.
        /// </summary>
        /// <param name="timelimit">The time limit.</param>
        /// <param name="cacheTimeoutType">Type of the cache timeout.</param>
        /// <returns></returns>
        CacheEvictionPolicy GetCacheEvictionPolicy(TimeSpan timelimit, CacheTimeoutType cacheTimeoutType);

        /// <summary>
        /// Gets the cache eviction policy which depends on a specified content.
        /// </summary>
        /// <param name="reference">The content reference.</param>
        /// <returns></returns>
        CacheEvictionPolicy GetCacheEvictionPolicy(ContentReference reference);

        /// <summary>
        /// Gets the cache eviction policy which depends on a number of contents.
        /// </summary>
        /// <param name="references">The array of content reference.</param>
        /// <returns></returns>
        CacheEvictionPolicy GetCacheEvictionPolicy(ContentReference[] references);

        /// <summary>
        /// Gets the cache eviction policy with dependency to the list of root content (any page under these roots change will invalidate th cache), and dependency to the list of content items.
        /// </summary>
        /// <param name="roots">The roots.</param>
        /// <param name="references">The references.</param>
        /// <returns></returns>
        CacheEvictionPolicy GetCacheEvictionPolicy(IEnumerable<ContentReference> roots,
            IEnumerable<ContentReference> references);

        /// <summary>
        /// Invalidate cache entry when editor changed a content item (invalidate the cache entry that depends on its ancestors).
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EPiServer.ContentEventArgs"/> instance containing the event data.</param>
        void OnContentEvent(object sender, EPiServer.ContentEventArgs e);
    }
}
