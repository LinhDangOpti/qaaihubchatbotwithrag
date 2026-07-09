#nullable disable

using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Business.RecentlyChangedContent;
using System.Linq.Expressions;

namespace Ericsson.Core.Services.Interfaces.Repository.RecentlyChangedContents
{
    /// <summary>
    /// Recently changed content read only repository
    /// </summary>
    public interface IRecentlyChangedContentReadRepository
    {
        /// <summary>
        /// Get changed contents satisfy filter
        /// </summary>
        /// <param name="from">From date</param>
        /// <param name="to">To date</param>
        /// <param name="contentEventType">Content event type (Saved or Published)</param>
        /// <param name="contentDeviceType">Content Device that trigger content changed (Client, System...)</param>
        /// <param name="languageCode">content language</param>
        /// <param name="editBy">edit by</param>
        /// <param name="contentId">content id</param>
        /// <param name="cancellationToken"></param>
        /// <returns>List recently changed content from database</returns>
        public Task<List<RecentlyChangedContent>> GetChangedContentsAsync(DateTime? from, DateTime? to, ContentEventType? contentEventType = null, ContentDeviceType? contentDeviceType = null, string? languageCode = null, string? editBy = null, string? contentId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get changed contents by filter expression
        /// </summary>
        /// <param name="filter">Content filter</param>
        /// <param name="cancellationToken"></param>
        /// <returns>List recently changed content from database</returns>
        public Task<List<RecentlyChangedContent>> GetChangedContentsAsync(Expression<Func<RecentlyChangedContent, bool>> filter, CancellationToken cancellationToken = default);
    }
}
