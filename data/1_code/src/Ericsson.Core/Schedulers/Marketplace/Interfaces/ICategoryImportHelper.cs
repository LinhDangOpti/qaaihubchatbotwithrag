using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface ICategoryImportHelper
    {
        /// <summary>
        /// Import categories from category list api
        /// </summary>
        /// <param name="cancellationTokenSource">The cancellation token source used to cancel the operation.</param>
        /// <param name="onStatusChanged">The method to be called when the status changes during the import process.</param>
        /// <param name="errors">The concurrent queue used to store any errors encountered during the import process.</param>
        /// <returns>A list of marketplace categories imported from the marketplace.</returns>
        IList<MarketplaceCategory> ImportFromMarketplace(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> errors);
    }
}