using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Cision.Models.Service;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Ericsson.Core.Schedulers.Cision.Interfaces
{
    /// <summary>
    /// Interface for cision page creator helper class. Implementation of this interface should provide methods to create press release pages base on content from cision XML feeds.
    /// </summary>
    public interface ICisionPageCreatorHelper
    {
        /// <summary>
        /// Imports the press releases (by pages) from cision into EPiServer CMS.
        /// </summary>
        /// <param name="siteSettingsPage">The site settings page.</param>
        /// <param name="feed">The feed.</param>
        /// <param name="existingPressReleasePages">The existing press release pages.</param>
        /// <param name="container">The container.</param>
        /// <param name="language">The language.</param>
        /// <param name="pressReleaseTag">The press release tag.</param>
        /// <param name="tokenSource">The token source.</param>
        /// <param name="changeStatus">The change status queue.</param>
        /// <param name="importedPages">The imported pages.</param>
        /// <param name="errors">The errors queue.</param>
        /// <param name="startImportDateUtc">The start import date UTC.</param>
        /// <param name="updatedPages">The updated pages.</param>
        /// <param name="importedPRs">The imported press releases.</param>
        void ImportPressReleasesFromCision(SiteSettingsPage siteSettingsPage, CisionFeed feed, ConcurrentQueue<PressReleasePage> existingPressReleasePages,
            PageReference container, string language, PageReference pressReleaseTag,
            CancellationTokenSource tokenSource, Action<string> changeStatus,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors,
            DateTime startImportDateUtc, ConcurrentQueue<string> updatedPages,
            ConcurrentBag<PressReleasePage> importedPRs);

        /// <summary>
        /// Creates the or update press release page for a single cision release item.
        /// </summary>
        /// <param name="siteSettingsPage">The site settings page.</param>
        /// <param name="pressRelease">The press release.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <param name="existingPressReleasesFromDb">The existing press releases from database.</param>
        /// <param name="rootContainer">The root container.</param>
        /// <param name="language">The language.</param>
        /// <param name="pressReleaseTag">The press release tag.</param>
        /// <param name="importedPages">The imported pages.</param>
        /// <param name="errors">The error queue.</param>
        /// <param name="changeStatus">The change status queue.</param>
        /// <param name="updatedPages">The updated pages.</param>
        /// <param name="importedPRs">The imported press releases.</param>
        void CreateOrUpdatePressReleasePageForCision(SiteSettingsPage siteSettingsPage, Release pressRelease, CancellationToken cancellationToken,
            ConcurrentQueue<PressReleasePage> existingPressReleasesFromDb,
            ContentReference rootContainer, string language, PageReference pressReleaseTag,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<PressReleasePage> importedPRs);
    }
}
