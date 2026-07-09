#nullable enable
using System;
using System.Threading;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs.Models;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs.Services
{
    /// <summary>
    /// Content mail owner service
    /// </summary>
    public interface IContentOwnerMailService
    {
        /// <summary>
        /// Run update content mail owner
        /// </summary>
        /// <param name="onMessage">Message handler, using for job</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Update mail owner result</returns>
        public UpdateMailOwnerResult PopulateContentMail(Action<string>? onMessage = null,
            CancellationToken cancellationToken = default);

    }
}