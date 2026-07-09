#nullable enable
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Services.Interfaces.Repository.RecentlyChangedContents
{
    /// <summary>
    /// Recently changed content write repository
    /// </summary>
    public interface IRecentlyChangedContentWriteRepository
    {

        /// <summary>
        /// Add changed contents to database
        /// </summary>
        /// <param name="addContents">Contents need to add to database</param>
        /// <param name="cancellationToken"></param>
        /// <returns>List added contents</returns>
        public Task<IList<RecentlyChangedContent>?> AddChangedContentsAsync(IList<RecentlyChangedContent> addContents,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Add Single Changed content
        /// </summary>
        /// <param name="addContent">Content need to add to database</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Added content</returns>
        public Task<RecentlyChangedContent?> AddChangedContentAsync(RecentlyChangedContent addContent,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove changed contents by ids
        /// </summary>
        /// <param name="deleteIds">ids need to remove</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Number of removed items</returns>
        public Task<int> RemoveChangedContentsAsync(ICollection<long> deleteIds,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove changed contents satisfy filter
        /// </summary>
        /// <param name="from">From date</param>
        /// <param name="to">To date</param>
        /// <param name="contentEventType">Content event type (Saved or Published)</param>
        /// <param name="contentDeviceType">Content Device that trigger content changed (Client, System...)</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Number of removed items</returns>
        public Task<int> RemoveChangedContentsAsync(DateTime? from = null, DateTime? to = null,
                    ContentEventType? contentEventType = null, ContentDeviceType? contentDeviceType = null, CancellationToken cancellationToken = default);
        
        /// <summary>
        /// Remove contents by specific filter expression
        /// </summary>
        /// <param name="filterFunc">Filter content expression</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Number of removed items</returns>
        public Task<int> RemoveChangedContentsAsync(Expression<Func<RecentlyChangedContent, bool>> filterFunc,
            CancellationToken cancellationToken = default);
    }
}
