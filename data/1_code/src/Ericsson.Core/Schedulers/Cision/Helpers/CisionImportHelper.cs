using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Models.Dds.Cision;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Cision.Interfaces;
using Ericsson.Core.Schedulers.Cision.Models.Service;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;

namespace Ericsson.Core.Schedulers.Cision.Helpers
{
    /// <summary>
    /// Implementation of ICisionImportHelper interface. This class is used by Cision Import schedule job to import Press Release from Cision into the CMS.
    /// </summary>
    /// <seealso cref="Ericsson.Core.Schedulers.Cision.Interfaces.ICisionImportHelper" />
    public class CisionImportHelper: ICisionImportHelper
    {
        public const int PageSize = 50;

        private readonly IWebsiteLogger _logger;
        private readonly IBaseDdsService<CisionFeedConfig> _ddsService;
        private readonly IContentRepository _contentRepo;
        private readonly ICisionFeedReaderHelper _feedReaderHelper;
        private readonly ICisionPageCreatorHelper _pageCreatorHelper;
        private readonly IPressReleaseSearchHelper _pressReleaseSearchHelper;

        public CisionImportHelper(IBaseDdsService<CisionFeedConfig> ddsService, 
            IWebsiteLogger logger, IContentRepository contentRepo, 
            ICisionFeedReaderHelper feedReaderHelper, ICisionPageCreatorHelper pageCreatorHelper,
            IPressReleaseSearchHelper pressReleaseSearchHelper)
        {
            _logger = logger;
            _ddsService = ddsService;
            _contentRepo = contentRepo;
            _feedReaderHelper = feedReaderHelper;
            _pageCreatorHelper = pageCreatorHelper;
            _pressReleaseSearchHelper = pressReleaseSearchHelper;
        }

        /// <summary>
        /// Imports press release from from all cision feeds configured in Cision Admin config plugin.
        /// Only press releases published after the start date parameter are imported.
        /// </summary>
        /// <param name="startDateUtc">The start date UTC.</param>
        /// <param name="cancellationTokenSource">The cancellation token source.</param>
        /// <param name="onStatusChanged">The on status changed.</param>
        /// <param name="exportedPages">The exported pages.</param>
        /// <param name="errors">The errors.</param>
        /// <param name="deletedPages">The deleted pages.</param>
        /// <param name="importedPressReleasePages">The imported press release pages.</param>
        public void ImportFromCision(DateTime startDateUtc, CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> exportedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<PressReleasePage> importedPressReleasePages)
        {

            var feedConfigurations = _ddsService.ListAll();
            if (!feedConfigurations.Any())
            {
                var message = "There isn't any Cision feed configured in Admin menu.";
                _logger.Error(message);
                errors.Enqueue(message);
                return;
            }

            var pressReleasesUpdated = new ConcurrentQueue<string>();

            foreach (var feedConfiguration in feedConfigurations)
            {
                if (_contentRepo.TryGet(new ContentReference(feedConfiguration.SiteSettingPageId), out SiteSettingsPage settingsPage))
                {
                    // Periodically check for job stop signal
                    if (cancellationTokenSource.IsCancellationRequested)
                        return;

                    if (!string.IsNullOrWhiteSpace(feedConfiguration.FeedUrl))
                    {
                        ImportSingleFeed(feedConfiguration, settingsPage, startDateUtc, cancellationTokenSource,
                            onStatusChanged, exportedPages, errors, deletedPages, pressReleasesUpdated,
                            importedPressReleasePages);
                    }
                    else
                    {
                        var message = "Cision feed url is empty.";
                        _logger.Error(message);
                        errors.Enqueue(message);
                    }
                }
                else
                {
                    var message = $"Site settings page Id is not correct. Content with Id '{feedConfiguration.SiteSettingPageId}' is not a site settings page.";
                    _logger.Error(message);
                    errors.Enqueue(message);
                }
            }
        }

        /// <summary>
        /// Imports press releases from a single cision feed configured in Cision Admin config plugin.
        /// Only press releases published after the start date parameter are imported.
        /// </summary>
        /// <param name="feedConfig">The feed configuration.</param>
        /// <param name="settingsPage">The settings page.</param>
        /// <param name="startDateUtc">The start date UTC.</param>
        /// <param name="cancellationTokenSource">The cancellation token source.</param>
        /// <param name="onStatusChanged">The on status changed.</param>
        /// <param name="exportedPages">The exported pages.</param>
        /// <param name="errors">The errors.</param>
        /// <param name="deletedPages">The deleted pages.</param>
        /// <param name="pressReleasesUpdated">The press releases updated.</param>
        /// <param name="importedPressReleasePages">The imported press release pages.</param>
        public void ImportSingleFeed(CisionFeedConfig feedConfig, SiteSettingsPage settingsPage, DateTime startDateUtc, CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> exportedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages, ConcurrentQueue<string> pressReleasesUpdated,
            ConcurrentBag<PressReleasePage> importedPressReleasePages)
        {
            var totalhits = 0;
            var pageIndex = 1;
            var startDateUtcStr = startDateUtc.ToUniversalTime().ToString("s") + "Z";
            var feedUrl = $"{feedConfig.FeedUrl}&startDate={startDateUtcStr}&pageSize={PageSize}&pageIndex={pageIndex}&__t={Guid.NewGuid()}";

            var feedData = _feedReaderHelper.LoadFeed<CisionFeed>(feedUrl);

            if (feedData == null || feedData.Releases.Count == 0)
                return;

            var pressReleasePagesFromDb =
                _pressReleaseSearchHelper.SearchPressReleasePages(settingsPage.PressReleaseContainer,
                    startDateUtc);

            // Import by pages
            while (totalhits < int.Parse(feedData.TotalHits))
            {
                // Periodically check for job stop signal
                if (cancellationTokenSource.IsCancellationRequested)
                    return;

                if (totalhits > 0)
                    feedData = _feedReaderHelper.LoadFeed<CisionFeed>(
                        $"{feedConfig.FeedUrl}&startDate={startDateUtcStr}&pageSize={PageSize}&pageIndex={pageIndex}&__t={Guid.NewGuid()}");

                totalhits += feedData.Releases.Count;
                pageIndex++;

                var existingPressReleasePages = pressReleasePagesFromDb != null
                    ? new ConcurrentQueue<PressReleasePage>(pressReleasePagesFromDb)
                    : new ConcurrentQueue<PressReleasePage>();

                _logger.Information(
                    $"{existingPressReleasePages.Count} press releases found from DB which are published after {startDateUtc}");

                _pageCreatorHelper.ImportPressReleasesFromCision(settingsPage, feedData,
                    existingPressReleasePages, settingsPage.PressReleaseContainer, feedConfig.Language, settingsPage.PressReleaseTag, cancellationTokenSource,
                    onStatusChanged, exportedPages, errors, startDateUtc, pressReleasesUpdated, importedPressReleasePages);
            }
        }
    }
}
