#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Core;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;

namespace Ericsson.Core.Services.RecentlyChangedContents
{
    /// <summary>
    /// recently changed content service
    /// </summary>
    public interface IRecentlyChangedContentService
    {

        /// <summary>
        /// Add changed contents to database
        /// </summary>
        /// <param name="contents">CMS Contents changed need to add to database</param>
        /// <param name="contentEventType">Content event type (Saved or Published)</param>
        /// <param name="contentDevice">Content Device that trigger content changed (Client, System...)</param>
        /// <param name="savedTime">Time event was created</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task AppendChangedContentsAsync(IList<IContent> contents, ContentEventType contentEventType, ContentDeviceType contentDevice, DateTime savedTime,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Add changed content to database
        /// </summary>
        /// <param name="content">CMS Content changed need to add to database</param>
        /// <param name="contentEventType">Content event type (Saved or Published)</param>
        /// <param name="context">request that trigger content event type</param>
        /// <param name="savedTime">Time event was created</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task AppendChangedContentAsync(IContent content, ContentEventType contentEventType, ContentDeviceType contentDeviceType, DateTime savedTime, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get changed contents info async by ids
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<IList<RecentlyChangedContentReadModel>> GetChangedContentsAsync(IEnumerable<long> ids,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get recently changed content with specific filter
        /// </summary>
        /// <param name="from">From date</param>
        /// <param name="to">To date</param>
        /// <param name="contentEventType">Content event type (Saved or Published)</param>
        /// <param name="contentDeviceType">Content Device that trigger content changed (Client, System...)</param>
        /// <param name="languageCode">content language</param>
        /// <param name="editBy">edit by</param>
        /// <param name="contentId">content id</param>
        /// <param name="cancellationToken"></param>
        /// <returns>List recently content satisfy filter</returns>
        public Task<IList<RecentlyChangedContentReadModel>> GetChangedContentsAsync(DateTime? from, DateTime? to, ContentEventType? contentEventType = null, ContentDeviceType? contentDeviceType = null, string? languageCode = null, string? editBy = null, string? contentId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove specific recently changed content satisfy filter
        /// </summary>
        /// <param name="from">From date</param>
        /// <param name="to">To date</param>
        /// <param name="contentEventType">Content event type (Saved or Published)</param>
        /// <param name="contentDeviceType">Content Device that trigger content changed (Client, System...)</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Number of item has been removed</returns>
        public Task<int> RemoveChangedContentsAsync(DateTime? from,
           DateTime? to, ContentEventType? contentEventType = null, ContentDeviceType? contentDeviceType = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove recently changed contents by ids
        /// </summary>
        /// <param name="deleteIds">ids need to removed</param>
        /// <param name="cancellationToken"></param>
        /// <returns>number of item has been removed</returns>
        public Task<int> RemoveChangedContentsAsync(ICollection<long> deleteIds,
            CancellationToken cancellationToken = default);
    }
}
