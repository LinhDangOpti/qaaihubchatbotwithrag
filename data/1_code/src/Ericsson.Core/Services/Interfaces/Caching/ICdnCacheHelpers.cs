using EPiServer;
using EPiServer.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    /// <summary>
    /// Helpers interface for Akamai CDN related events when content change occurred.
    /// </summary>
    public interface ICdnCacheHelpers
    {
        /// <summary>
        /// Purges the akamai cache for the specified content.
        /// </summary>
        /// <param name="content">The content.</param>
        Task AddToPurgingQueueAsync(IContent content, ContentEventArgs e);

        /// <summary>
        /// Purges the Akamai cache for a specified page.
        /// </summary>
        /// <param name="page">The page.</param>
        Task AddToPurgingQueueAsync(PageData page, ContentEventArgs e);

        /// <summary>
        /// Purges the Akamai cache for the specified block (all public content pages which reference the block).
        /// </summary>
        /// <param name="block">The block.</param>
        Task AddToPurgingQueueAsync(BlockData block);

        /// <summary>
        /// Purges the Akamai cache for the specified media data.
        /// </summary>
        /// <param name="mediaData">The media data</param>
        Task AddToPurgingQueueAsync(MediaData mediaData);

        /// <summary>
        /// Purges the akamai cache for a list of pages corresponding with the content event args.
        /// </summary>
        /// <param name="pages">The pages.</param>
        Task AddToPurgingQueueAsync(List<PageData> pages, ContentEventArgs e);
    }
}
