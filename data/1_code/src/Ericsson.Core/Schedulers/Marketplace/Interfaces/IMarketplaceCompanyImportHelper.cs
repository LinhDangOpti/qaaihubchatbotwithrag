using System;
using System.Collections.Concurrent;
using System.Threading;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface IMarketplaceCompanyImportHelper
    {
        /// <summary>
        /// Import company from partner list api.
        /// </summary>
        /// <param name="cancellationTokenSource">The cancellation token source for cancelling the import process.</param>
        /// <param name="onStatusChanged">Callback function for notifying the status changes during the import process.</param>
        /// <param name="importedPages">A concurrent queue to store the imported pages.</param>
        /// <param name="errors">A concurrent queue to store the error messages encountered during the import process.</param>
        /// <param name="deletedPages">A concurrent queue to store the deleted pages.</param>
        /// <param name="importedCompanyPages">A concurrent queue to store the imported company pages.</param>
        /// <param name="siteSettings">The site settings page to use during the import process.</param>
        void ImportFromMarketplace(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<CompanyPage> importedCompanyPages, SiteSettingsPage siteSettings);
    }
}