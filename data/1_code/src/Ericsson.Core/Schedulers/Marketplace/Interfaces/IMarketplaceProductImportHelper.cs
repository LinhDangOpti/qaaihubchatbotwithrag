using System;
using System.Collections.Concurrent;
using System.Threading;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface IMarketplaceProductImportHelper
    {
        /// <summary>
        /// Import marketplace product from api
        /// </summary>
        /// <param name="cancellationTokenSource">The cancellation token source.</param>
        /// <param name="onStatusChanged">The action to be invoked when the import status changes.</param>
        /// <param name="importedPages">A concurrent queue to store the imported pages.</param>
        /// <param name="errors">A concurrent queue to store any errors that occur during the import.</param>
        /// <param name="deletedPages">A concurrent queue to store the pages that have been deleted during the import.</param>
        /// <param name="importedProductPages">A concurrent bag to store the imported product pages.</param>
        /// <param name="siteSettings">The site settings page used for the import process.</param>
        void ImportFromMarketplace(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<MarketplaceProductPage> importedProductPages, SiteSettingsPage siteSettings);
    }
}