using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Business;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    /// <summary>
    /// This interface provides ability to send purge command to Cloudflare CDN API to clear the CDN cache.
    /// </summary>
    public interface ICfCacheService
    {
        /// <summary>
        /// Purges the CDN cache for the specified urls.
        /// </summary>
        /// <param name="absoluteUrls">Absolute urls.</param>
        /// <returns>true if succeeded.</returns>
        Task<CfCachePurgeResult> PurgeUrlsAsync(ISet<CfUri> absoluteUrls);

        /// <summary>
        /// Purges the CDN cache for the specified tags, hosts or prefixes.
        /// </summary>
        /// <param name="valueSet">Set of value will be push to CF.</param>
        /// <param name="cachedContentType">it should be tags, hosts or prefixes.</param>
        /// <returns>true if succeeded.</returns>
        Task<CfCachePurgeResult> PurgeAsync(ISet<string> valueSet, CachedContentType cachedContentType);

        /// <summary>
        /// Purge everything from CDN
        /// </summary>
        /// <returns></returns>
        Task<CfCachePurgeResult> PurgeEverythingAsync();
    }
}
