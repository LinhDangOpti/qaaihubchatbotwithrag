using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Filters;
using EPiServer.Security;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.Cision.Interfaces;
using Ericsson.Core.Schedulers.Cision.Models.Service;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using Ericsson.Core.Services.Interfaces.Logging;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Schedulers.Cision.Helpers
{
    /// <summary>
    /// The implementation of ICisionPageCreatorHelper interface. This class is used by Cision Import schedule job to import Press Release from Cision into the CMS.
    /// </summary>
    /// <seealso cref="Ericsson.Core.Schedulers.Cision.Interfaces.ICisionPageCreatorHelper" />
    public class CisionPageCreatorHelper: ICisionPageCreatorHelper
    {
        private readonly IWebsiteLogger _logger;
        private readonly ICisionFeedReaderHelper _feedReaderHelper;
        private readonly IContentRepository _contentRepository;
        private readonly ICisionVariable _cisionVariable;
        private readonly ContentAssetHelper _contentAssetHelper;
        private readonly ContentLocator _contentLocator;
        private readonly IPressReleaseSearchHelper _pressReleaseSearchHelper;

        private const int AttemptsToPublish = 5;
        private readonly object _lockToCreateContainer = new object();
        private readonly object _lockToAddMissedPage = new object();
        private const string MainLanguage = "en";

        public CisionPageCreatorHelper(IWebsiteLogger logger, ICisionFeedReaderHelper feedReaderHelper, 
            IContentRepository contentRepository, ICisionVariable cisionVariable,
            ContentAssetHelper contentAssetHelper, ContentLocator contentLocator,
            IPressReleaseSearchHelper pressReleaseSearchHelper)
        {
            _logger = logger;
            _feedReaderHelper = feedReaderHelper;
            _contentRepository = contentRepository;
            _cisionVariable = cisionVariable;
            _contentAssetHelper = contentAssetHelper;
            _contentLocator = contentLocator;
            _pressReleaseSearchHelper = pressReleaseSearchHelper;
        }

        /// <summary>
        /// Validates the release entry before importing to EPiServer CMS.
        /// </summary>
        /// <param name="pressRelease">The press release.</param>
        /// <param name="allExistingPressReleasePages">All existing press release pages.</param>
        /// <param name="rootContainer">The container of press release pages.</param>
        /// <param name="language">The language.</param>
        /// <param name="errors">The errors.</param>
        /// <param name="importedPRs">The imported press release page.</param>
        /// <param name="existingPressReleasePage">The existing press release page (if a page with the same Id is already existed in CMS).</param>
        /// <returns></returns>
        public bool ValidateReleaseEntryForImport(Release pressRelease,
            ConcurrentQueue<PressReleasePage> allExistingPressReleasePages,
            ContentReference rootContainer,
            string language, ConcurrentQueue<string> errors,
            ConcurrentBag<PressReleasePage> importedPRs, out PressReleasePage existingPressReleasePage)
        {
            //search existing press release page using Find
            var pressReleasePagesById = allExistingPressReleasePages
                ?.Where(w => w.GUID == pressRelease.Id && ((ILocalizable)w).Language.Name == language)
                .ToList();

            //Because of cache, sometime Find does not get latest press release pages, so we need to get it from database to prevent duplication imported
            if (pressReleasePagesById == null || !pressReleasePagesById.Any())
            {
                pressReleasePagesById = _pressReleaseSearchHelper.GetPressReleasePages(rootContainer, pressRelease.Id, language);
            }

            if (pressReleasePagesById?.Count == 0 && pressRelease.LanguageVersions.Version != null)
            {
                pressReleasePagesById = allExistingPressReleasePages.Where(w => w.LangCommonId == pressRelease.LanguageVersions.CommonId 
                                                                             && w.GUID == pressRelease.LanguageVersions.Version.ReleaseId).ToList();
            }

            if (pressReleasePagesById?.Count == 0)
            {
                pressReleasePagesById = importedPRs.Where(p => p.LangCommonId == pressRelease.LanguageVersions.CommonId 
                                                               && ((ILocalizable)p).Language.Name != language).ToList();
            }

            // Output the existing press release page matching the current release record.
            if (pressReleasePagesById != null && pressReleasePagesById.Any())
                existingPressReleasePage = pressReleasePagesById.FirstOrDefault();
            else
                existingPressReleasePage = null;

            if (pressReleasePagesById != null && pressReleasePagesById.Count > 1)
            {
                var message =
                    $"Several pages ({string.Join(", ", pressReleasePagesById.Select(s => s.ContentLink.ID))}) were found by Cision ID: {pressRelease.Id}";
                errors.Enqueue(message);
                _logger.Error(message);

                return false;
            }
            
            return true;
        }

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
        public void ImportPressReleasesFromCision(SiteSettingsPage siteSettingsPage, CisionFeed feed, ConcurrentQueue<PressReleasePage> existingPressReleasePages,
            PageReference container, string language, PageReference pressReleaseTag,
            CancellationTokenSource tokenSource, Action<string> changeStatus,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors,
            DateTime startImportDateUtc, ConcurrentQueue<string> updatedPages, ConcurrentBag<PressReleasePage> importedPRs)
        {
            // Make sure that press release container has been configured
            if (ContentReference.IsNullOrEmpty(container))
            {
                var message = $"Property {nameof(container)} '{container}' not set \n";
                _logger.Error(message);
                errors.Enqueue(message);
                return;
            }

            // Set the real name of the Container in the log file
            var initMessage =
                $"Import under container '{_contentRepository.Get<PageData>(container).PageName}', ID: {container.ID} \n";
            changeStatus.Invoke(initMessage);
            _logger.Information(initMessage);

            // Loop through the feed and find the press releases with newer publish date.
            var pressReleasesToImport = feed.Releases
                .Where(w => w.LanguageCode == language &&
                            DateTime.Parse(w.PublishDateUtc, CultureInfo.InvariantCulture, DateTimeStyles.None) >=
                            startImportDateUtc);

            // Cannot execute in parallel threads because of database deadlock problem.
            foreach (var release in pressReleasesToImport)
            {
                CreateOrUpdatePressReleasePageForCision(siteSettingsPage, release,
                    tokenSource.Token, existingPressReleasePages, container, language, pressReleaseTag,
                    importedPages, errors, changeStatus, updatedPages, importedPRs);
            }
        }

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
        public void CreateOrUpdatePressReleasePageForCision(SiteSettingsPage siteSettingsPage, Release pressRelease, CancellationToken cancellationToken,
            ConcurrentQueue<PressReleasePage> existingPressReleasesFromDb,
            ContentReference rootContainer, string language, PageReference pressReleaseTag,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<PressReleasePage> importedPRs)
        {
            // Periodically check for cancel signal
            if (cancellationToken.IsCancellationRequested)
                return;

            if (ValidateReleaseEntryForImport(pressRelease, existingPressReleasesFromDb, rootContainer, language, errors, importedPRs,
                out var pressReleasePage))
            {
                // Periodically check for cancel signal
                if (cancellationToken.IsCancellationRequested)
                    return;

                // Flag to check if the existing press release page need a new language version.
                bool createNewLanguageVersion = false;

                if (pressReleasePage != null)
                {
                    if (pressReleasePage.ExistingLanguages.Any(cult => string.Equals(cult.Name, language, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        pressReleasePage = pressReleasePage.GetPageLanguage(language) as PressReleasePage;
                    }
                    else
                    {
                        // Need to handle the other language version not exist here
                        createNewLanguageVersion = true;
                    }
                }

                // Need to handle when other language version not exist, or updated here
                if (pressReleasePage != null && !createNewLanguageVersion)
                {
                    updatedPages.Enqueue($"{pressReleasePage.ContentLink.ID}_{((ILocalizable)pressReleasePage).Language.Name}");

                    if (string.Equals(pressRelease.PublishDateUtc, pressReleasePage.FlastmodeDate,
                            StringComparison.CurrentCultureIgnoreCase) && string.Equals(
                            pressRelease.LastChangeDateUtc, pressReleasePage.PRLastChangedDate,
                            StringComparison.CurrentCultureIgnoreCase))
                    {
                        return;
                    }
                }

                var pressReleaseFeedData = _feedReaderHelper.LoadFeed<Release>($"{pressRelease.DetailUrl}?__t={Guid.NewGuid()}");

                // Periodically check for cancel signal
                if (cancellationToken.IsCancellationRequested)
                    return;

                if (pressReleaseFeedData == null)
                {
                    var message =
                        $"Feed url '{pressRelease.DetailUrl}' wasn't deserialized or downloaded. (Root container: '{rootContainer}')";
                    errors.Enqueue(message);
                    _logger.Error(message);
                    return;
                }

                if (pressReleasePage == null)
                {
                    var monthContainer = GetPageLocationForCision(pressRelease, rootContainer, language, errors);
                    if (ContentReference.IsNullOrEmpty(monthContainer))
                    {
                        var message = $"{pressRelease.Id} wasn't imported under '{rootContainer.ID}' container";
                        _logger.Error(message);
                        errors.Enqueue(message);
                        return;
                    }

                    pressReleasePage = _contentRepository.GetDefault<PressReleasePage>(monthContainer,
                        _cisionVariable.PressReleasePageTypeId, new CultureInfo(language));
                }
                else
                {
                    // Only create a new page in different language if the flag create new language version is false.
                    if (!createNewLanguageVersion)
                    {
                        pressReleasePage =
                        (PressReleasePage)
                        _contentRepository.Get<PressReleasePage>(pressReleasePage.ContentLink,
                            new CultureInfo(((ILocalizable)pressReleasePage).Language.Name)).CreateWritableClone();
                    }
                }

                if (pressReleasePage.ContentLink.ID != default(int))
                {
                    var languageBranchesAvailable = _contentRepository.GetLanguageBranches<PageData>(pressReleasePage.ContentLink);
                    var branchesAvailable = languageBranchesAvailable as IList<PageData> ?? languageBranchesAvailable.ToList();
                    if (!branchesAvailable.Any(pageData => string.Equals(pageData.Language.Name, language, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        var pageUrl = pressReleasePage.URLSegment;
                        pressReleasePage = _contentRepository.CreateLanguageBranch<PressReleasePage>(pressReleasePage.ContentLink, new LanguageSelector(language));
                        pressReleasePage.URLSegment = pageUrl;
                    }
                }

                pressReleasePage.PageName = pressReleasePage.Heading = pressReleaseFeedData.Title;
                pressReleasePage.GUID = pressReleaseFeedData.Id;
                pressReleasePage.IsRegulatory = pressReleaseFeedData.IsRegulatory.ToLower(CultureInfo.InvariantCulture);
                pressReleasePage.HuginDetailUrl = pressRelease.DetailUrl;

                pressReleasePage.SearchEngineVisibility = RobotConfiguration.IndexFollow;

                pressReleasePage.FlastmodeDate = pressReleaseFeedData.PublishDateUtc;
                pressReleasePage.PRLastChangedDate = pressReleaseFeedData.LastChangeDateUtc;

                pressReleasePage.LangCommonId = !string.IsNullOrEmpty(pressReleaseFeedData.LanguageVersions.CommonId)
                    ? pressReleaseFeedData.LanguageVersions.CommonId
                    : null;

                pressReleasePage.HuginJointId = pressReleaseFeedData.LanguageVersions.Version != null
                    ? pressReleaseFeedData.LanguageVersions.Version.ReleaseId
                    : string.Empty;

                pressReleasePage.ContentTypeTag = !PageReference.IsNullOrEmpty(pressReleaseTag)
                    ? pressReleaseTag
                    : null;

                // Add category tags base on content tags of release item
                var enumerableRangeAttribute =
                    typeof(PressReleasePage).GetProperty(nameof(PressReleasePage.ContentTags))
                            .GetCustomAttribute(typeof(EnumerableRangeAttribute)) as
                        EnumerableRangeAttribute;

                IList<ContentReference> contentTags;
                if (enumerableRangeAttribute != null)
                {
                    contentTags = GetExistingTagPagesForCisionCategories(siteSettingsPage, pressReleasePage, pressReleaseFeedData,
                        enumerableRangeAttribute.MaxLimit);
                }
                else
                {
                    contentTags = GetExistingTagPagesForCisionCategories(siteSettingsPage, pressReleasePage, pressReleaseFeedData);
                }
                pressReleasePage.ContentTags = contentTags;

                // add hashtags
                pressReleasePage.HashTags = pressReleaseFeedData.Keywords?.Keyword.Count > 0
                    ? pressReleaseFeedData.Keywords?.Keyword.Select(keyword => keyword.Value) : Enumerable.Empty<string>();


                // Add description/puff-text
                pressReleasePage.Preamble = !string.IsNullOrWhiteSpace(pressReleaseFeedData.Intro)
                    ? pressReleaseFeedData.Intro.Replace("\n", "<br/>") : null;

                pressReleasePage.PreambleHtml = !string.IsNullOrWhiteSpace(StringHelpers.StripHTML(pressReleaseFeedData.HtmlIntro))
                    ? new XhtmlString(pressReleaseFeedData.HtmlIntro)
                    : null;

                pressReleasePage.MetaDescription = !string.IsNullOrWhiteSpace(pressReleaseFeedData.Intro) ?
                    pressReleaseFeedData.Intro.Trim().Trim(Environment.NewLine.ToCharArray()) : pressReleaseFeedData.Title;

                pressReleasePage.ShareDescription = !string.IsNullOrWhiteSpace(pressReleaseFeedData.Intro) ?
                    pressReleaseFeedData.Intro.Trim().Trim(Environment.NewLine.ToCharArray()) : pressReleaseFeedData.Title;

                // Add Main body
                pressReleasePage.MainBody = pressReleaseFeedData.HtmlBody != null
                    ? new XhtmlString(pressReleaseFeedData.HtmlBody)
                    : null;

                // Add publishing date
                pressReleasePage.StartPublish = DateTime.Parse(pressReleaseFeedData.PublishDateUtc,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None);

                // Update Market tags for Press Releases
                UpdateMarketTagFor(siteSettingsPage, pressReleasePage);

                // Clear files for this page first
                pressReleasePage.Files?.Clear();

                try
                {
                    var currentAttempt = 0;
                    var pagePublished = false;
                    do
                    {
                        currentAttempt++;
                        try
                        {
                            _contentRepository.Save(pressReleasePage, SaveAction.Publish, AccessLevel.NoAccess);

                            // Add files/images
                            AttachFilesToMediaPageForCision(
                                pressReleasePage,
                                pressReleaseFeedData,
                                errors);

                            pagePublished = true;
                            importedPRs.Add(pressReleasePage);
                        }
                        catch (InvalidOperationException operationException)
                        {
                            if (currentAttempt == AttemptsToPublish)
                                _logger.Error($"{pressRelease.Id} wasn't imported. Exception: {operationException}");
                            else
                                _logger.Information($"{pressRelease.Id} attempt '{currentAttempt}' to publish page");
                        }
                    } while (currentAttempt < AttemptsToPublish && !pagePublished);

                    if (pagePublished)
                    {
                        var message =
                            $"Cision scheduler has imported/updated: '{pressReleasePage.PageName}' with PageID: '{pressReleasePage.PageLink}' and CisionID: '{pressRelease.Id}' \n";
                        changeStatus.Invoke(message);
                        importedPages.Enqueue(message);
                        _logger.Information(message);
                    }
                }
                catch (ValidationException ve)
                {
                    var message = $"{pressRelease.Id} wasn't imported.";
                    var pageWithTheSameUrl = UrlUsesByPage(ve.Message, existingPressReleasesFromDb);

                    errors.Enqueue(pageWithTheSameUrl.HasValue
                        ? $"{message} {ve.Message} Page '{pageWithTheSameUrl.Value}' will be deleted"
                        : $"{message} {ve.Message}");

                    _logger.Error($"{message} Exception: {ve}");
                }
                catch (Exception e)
                {
                    var message = $"{pressRelease.Id} wasn't imported.";
                    errors.Enqueue($"{message} {e.Message}");
                    _logger.Error($"{message} Exception: {e}");
                }

                try
                {
                    changeStatus.Invoke($"Imported '{importedPRs.Count}' press release pages. Errors: {errors.Count}");
                }
                catch (Exception e)
                {
                    _logger.Information($"Scheduler job exception in the OnStatusChanged. Exception: {e}");
                }
            }
        }

        /// <summary>
        /// Gets the press release page location (press release container page) for the cision release.
        /// This location is calculated base on publish date of the cision release item.
        /// </summary>
        /// <param name="pressRelease">The press release.</param>
        /// <param name="rootContainer">The root container.</param>
        /// <param name="language">The language.</param>
        /// <param name="errors">The errors.</param>
        /// <returns></returns>
        private ContentReference GetPageLocationForCision(Release pressRelease, ContentReference rootContainer,
            string language, ConcurrentQueue<string> errors)
        {
            var publishedDateUtc = DateTime.Parse(pressRelease.PublishDateUtc, CultureInfo.InvariantCulture,
                DateTimeStyles.None);

            var yearContainer = GetOrCreatePageByName(rootContainer, publishedDateUtc.Year, language);
            if (ContentReference.IsNullOrEmpty(yearContainer))
            {
                var message =
                    $"Year container for '{pressRelease.PublishDateUtc}' wasn't found under {rootContainer.ID} by '{publishedDateUtc.Year}' name (Press release id: {pressRelease.Id})";
                errors.Enqueue(message);
                _logger.Error(message);
                return ContentReference.EmptyReference;
            }

            var monthContainer = GetOrCreatePageByName(yearContainer, publishedDateUtc.Month, language);
            if (ContentReference.IsNullOrEmpty(monthContainer))
            {
                var message =
                    $"Month container for '{pressRelease.PublishDateUtc}' wasn't found under {rootContainer.ID} by '{publishedDateUtc.Month}' name (Press release id: {pressRelease.Id})";
                errors.Enqueue(message);
                _logger.Error(message);
                return ContentReference.EmptyReference;
            }

            return monthContainer;
        }

        /// <summary>
        /// Method that returns a press release container page under a parent container based on a name
        /// if it doesn't exist, it will create it based on the name given
        /// </summary>
        private ContentReference GetOrCreatePageByName(ContentReference parent, int childName, string language)
        {
            language = language == "sv" ? "en" : language;

            // Loop through all child container pages and find the one with given name
            foreach (var child in _contentRepository.GetChildren<PageData>(parent, new LanguageSelector(language)))
                if (string.Compare(child.PageName, childName.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
                    return child.PageLink;

            lock (_lockToCreateContainer)
            {
                return CreateChildUnderContainer(parent, childName, language);
            }
        }

        /// <summary>
        /// This method creates a press release container page under a parent, based on a given name.
        /// If the given name is already existed, return the content reference of that container.
        /// The given name should be the year or month.
        /// </summary>
        /// <param name="parent">The parent.</param>
        /// <param name="childName">Name of the child.</param>
        /// <param name="language"></param>
        /// <returns></returns>
        private ContentReference CreateChildUnderContainer(ContentReference parent, int childName, string language)
        {
            // If press release container page type hasn't been set in CisionVariable, return empty reference
            if (_cisionVariable.DateContainerPageTypeId == default(int))
                return ContentReference.EmptyReference;

            ContentReference destinationPageReference = null;
            PageData destinationPage = null;

            // Loop through all child to find the container with given name
            foreach (var child in _contentRepository.GetChildren<PageData>(parent, LanguageSelector.MasterLanguage()))
            {
                if (string.Compare(child.PageName, childName.ToString(), StringComparison.OrdinalIgnoreCase) != 0)
                    continue;

                destinationPage = child;
                destinationPageReference = child.PageLink;
                break;
            }

            try
            {
                // If no container with given name existed, create one under the parent node.
                if (destinationPage == null)
                {
                    // First add the first language of the year container, then loop through other language of the start page.
                    var mainCultureInfo = new CultureInfo(MainLanguage);
                    var containerPage = _contentRepository.GetDefault<PageData>(parent,
                        _cisionVariable.DateContainerPageTypeId, mainCultureInfo);

                    containerPage.PageName = childName.ToString();
                    containerPage.Property[MetaDataProperties.PageChildOrderRule].Value = FilterSortOrder.Index;

                    // If the container is a press release month container
                    if (childName <= 12)
                    {
                        containerPage.Property[MetaDataProperties.PagePeerOrder].Value =
                            12 - childName == 0 ? 10 : (12 - childName) * 20; 
                    }

                    // If the container is a press release year container
                    if (childName > 1000 && childName < 9999)
                    {
                        containerPage.Property[MetaDataProperties.PagePeerOrder].Value = 
                            9999 / 3 - childName - (childName - 2000) * 5;
                    }

                    destinationPageReference = _contentRepository.Save(containerPage, SaveAction.Publish,
                        AccessLevel.NoAccess);
                    destinationPage = _contentRepository.Get<PageData>(destinationPageReference, mainCultureInfo);
                }

                if (language == MainLanguage)
                    return destinationPageReference;

                var languageExists = destinationPage.ExistingLanguages
                    .Select(s => s.TwoLetterISOLanguageName)
                    .Contains(language);

                if (!languageExists)
                {
                    var langSel = new CultureInfo(language);
                    var yearPage = _contentRepository.CreateLanguageBranch<PageData>(destinationPageReference, langSel);
                    yearPage.PageName = childName.ToString();

                    _contentRepository.Save(yearPage, SaveAction.Publish, AccessLevel.NoAccess);
                }

                return destinationPageReference;
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to create press release container '{childName}' in parent'{parent.ID}': {ex}");
                return ContentReference.EmptyReference;
            }
        }

        /// <summary>
        /// Gets the existing tag pages (Content Tags) for cision categories.
        /// </summary>
        /// <param name="pressReleasePage">The press release page.</param>
        /// <param name="pressReleaseFullData">The press release item from Cision.</param>
        /// <param name="maxLimit">The maximum limit of tag pages.</param>
        /// <returns></returns>
        private IList<ContentReference> GetExistingTagPagesForCisionCategories(SiteSettingsPage siteSettingsPage, PressReleasePage pressReleasePage, 
            Release pressReleaseFullData, int maxLimit = 3)
        {
            if (pressReleasePage.ContentTags?.Count == maxLimit)
            {
                return pressReleasePage.ContentTags;
            }

            var tagPages = _contentLocator.GetDescendentPages<TagPage>(siteSettingsPage.TagContainer,
                CultureInfo.InvariantCulture);
            var matchedTags = tagPages.Where(tagPage => pressReleaseFullData.Categories.Category.Distinct().Any(category => 
                tagPage.Name.Equals(category.Code, StringComparison.InvariantCultureIgnoreCase))).ToList();

            if (!matchedTags.Any()) return pressReleasePage.ContentTags;

            // Initialize property if it is null
            if (pressReleasePage.ContentTags == null)
                pressReleasePage.ContentTags = new List<ContentReference>();

            // Add content tag into the list until it reach max limit of 3 content tags
            if (pressReleasePage.ContentTags?.Count < maxLimit)
            {
                foreach (var tagPage in matchedTags)
                {
                    if (maxLimit > pressReleasePage.ContentTags?.Count)
                    {
                        pressReleasePage.ContentTags.Add(tagPage.ContentLink);
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return pressReleasePage.ContentTags;
        }

        /// <summary>
        /// Updates the market tags for the press release page base on its languages after import.
        /// </summary>
        /// <typeparam name="TPage">The type of the page.</typeparam>
        /// <param name="page">The page.</param>
        private void UpdateMarketTagFor<TPage>(SiteSettingsPage siteSettings, TPage page) where TPage : PublicContentPage
        {
            var marketsTagged = page.MarketVisible;

            var swedishMarketTagPageId = siteSettings.SwedenMarketTagPage?.ID;
            var globalMarketTagPageId = siteSettings.GlobalMarketTagPage?.ID;
            if (string.Equals(page.Language.Name, "sv"))
            {
                if (marketsTagged != null && marketsTagged.All(m => m.ID != swedishMarketTagPageId))
                {
                    marketsTagged.Add(new ContentReference(Convert.ToInt32(swedishMarketTagPageId), true));
                    if (marketsTagged.All(m => m.ID != globalMarketTagPageId))
                    {
                        var globalMarketContentReference = new ContentReference(Convert.ToInt32(globalMarketTagPageId), true);
                        marketsTagged.Add(globalMarketContentReference);
                    }
                    page.MarketVisible = marketsTagged;
                }
                else if (marketsTagged == null)
                {
                    marketsTagged = new List<ContentReference>();
                    var globalMarketContentReference = new ContentReference(Convert.ToInt32(globalMarketTagPageId), true);
                    marketsTagged.Add(globalMarketContentReference);
                    marketsTagged.Add(new ContentReference(Convert.ToInt32(swedishMarketTagPageId), true));
                    page.MarketVisible = marketsTagged;
                }
            }
            else
            {
                if (marketsTagged != null && marketsTagged.All(m => m.ID != globalMarketTagPageId))
                {
                    marketsTagged.Add(new ContentReference(Convert.ToInt32(globalMarketTagPageId), true));
                    page.MarketVisible = marketsTagged;
                }
                else if (marketsTagged == null)
                {
                    marketsTagged = new List<ContentReference>();
                    var globalMarketContentReference = new ContentReference(Convert.ToInt32(globalMarketTagPageId), true);
                    marketsTagged.Add(globalMarketContentReference);
                    page.MarketVisible = marketsTagged;
                }
            }
        }

        /// <summary>
        /// Attaches the files to press release page.
        /// </summary>
        /// <param name="pressReleasePage">The press release page.</param>
        /// <param name="pressRelease">The release record from Cision.</param>
        /// <param name="errors">The errors list</param>
        private void AttachFilesToMediaPageForCision(PressReleasePage pressReleasePage, Release pressRelease,
            ConcurrentQueue<string> errors)
        {
            // Process document records of release item
            var documentCollection = new PropertyLinkCollection {Links = new LinkItemCollection()};

            // Only proceed if there are any files
            if (pressRelease.Documents != null)
            {
                // Loop through all the document record of release item
                foreach (var file in pressRelease.Documents)
                {
                    LinkItem linkItem;
                    try
                    {
                        linkItem = new LinkItem
                        {
                            Href = file.URL,
                            Text = !string.IsNullOrEmpty(file.LinkText)
                                ? file.LinkText
                                : Path.GetExtension(file.FileName)?.Replace(".", string.Empty).ToUpper() ?? file.URL
                        };
                    }
                    catch (Exception e)
                    {
                        var message = $"Document wasn't added to page (press release: '{pressRelease.Id}').";
                        _logger.Error($"{message} Exception: {e}");
                        errors.Enqueue($"{message} {e.Message}");
                        continue;
                    }

                    documentCollection.Links.Add(linkItem);
                }
            }

            pressReleasePage.Files = documentCollection.Links;

            // Variable to hold the first extracted image
            ContentReference listImage = null;
            var imageDescription = string.Empty;
            var imageTitle = string.Empty; 

            var allowSetListImage = AllowSetImage(pressReleasePage.ListImage);

            // Check if current release has ListImage
            if (!ContentReference.IsNullOrEmpty(pressReleasePage.ListImage))
            {
                var oldListImage = _contentRepository.Get<IContent>(pressReleasePage.ListImage);
                if (oldListImage is ImageFile)
                {
                    allowSetListImage = true;
                }
            }

            // Loop through all the images
            var imageCollection = new List<ContentReference>();
            if (pressRelease.Images != null && pressRelease.Images.Any())
            {
                // Cet or create content asset folder for this page
                var cisionContainer = _contentAssetHelper.GetOrCreateAssetFolder(pressReleasePage.ContentLink);

                // Create sub folder base on language
                var languageContainer = _contentRepository.GetChildren<ContentFolder>(cisionContainer.ContentLink).FirstOrDefault(c => c.Name == pressRelease.LanguageCode);
                if (languageContainer == null)
                {
                    languageContainer = _contentRepository.GetDefault<ContentFolder>(cisionContainer.ContentLink);
                    languageContainer.Name = pressRelease.LanguageCode;

                    _contentRepository.Save(languageContainer, SaveAction.Publish, AccessLevel.NoAccess);
                }

                // Delete all images under this folder
                _contentRepository.DeleteChildren(languageContainer.ContentLink, true, AccessLevel.NoAccess);

                // Loop and add images to page
                foreach (var image in pressRelease.Images)
                {
                    try
                    {
                        var extension = Path.GetExtension(image.DownloadUrl);

                        // Download image and save to blob storage
                        using (var client = new WebClient())
                        {
                            using (var stream = client.OpenRead(image.DownloadUrl))
                            {
                                var newImage = MediaHelpers.SaveImageFile(stream, extension, image.Title, image.Description, languageContainer.ContentLink);

                                // Set listImage & main image to first cision image
                                if (listImage == null)
                                {
                                    listImage = newImage.ContentLink;

                                    // Alt text is required so we'll need to default to a value if description and title are not available.
                                    imageDescription = !string.IsNullOrWhiteSpace(image.Description) ? image.Description : 
                                        (!string.IsNullOrWhiteSpace(image.Title) ? image.Title : "Main image");
                                    imageTitle = image.Title;
                                }

                                // Add image to collection
                                imageCollection.Add(newImage.ContentLink);
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        var message = $"Image wasn't added to page (press release: '{pressRelease.Id}').";
                        _logger.Error($"{message} Exception: {e}");
                        errors.Enqueue($"{message} {e.Message}");
                    }
                }
            }

            // Set Cision image if it's ImageFile, otherwise QBankMedia will remain
            if (allowSetListImage)
            {
                pressReleasePage.ListImage = listImage;
            }

            // Update related images for this press release page
            pressReleasePage.Images = imageCollection;

            // Finally, save the page again
            _contentRepository.Save(pressReleasePage, SaveAction.Publish | SaveAction.ForceCurrentVersion,
                AccessLevel.NoAccess);
        }

        /// <summary>
        /// Check if the Cision import job could set the image to a content reference property of Press Release Page.
        /// Image can only be set if the content reference property is null, or if it is an ImageFile (not QBank image - QBank image indicates that editor has manually updated the image).
        /// </summary>
        /// <param name="reference">The reference.</param>
        /// <returns></returns>
        private bool AllowSetImage(ContentReference reference)
        {
            // Check if current release has ListImage
            if (!ContentReference.IsNullOrEmpty(reference))
            {
                var oldListImage = _contentRepository.Get<IContent>(reference);
                if (oldListImage is ImageFile)
                {
                    return true;
                }

                return false;
            }

            return true;
        }

        /// <summary>
        /// Identify the Id of the existing press release page with the same URL with an imported page.
        /// The message is the exception message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="pressReleasePagesAll">The press release pages all.</param>
        /// <returns></returns>
        private int? UrlUsesByPage(string message, ConcurrentQueue<PressReleasePage> pressReleasePagesAll)
        {
            // Identify if the message is an exception from a page with duplicated Name in URL.
            if (message != null && !message.StartsWith("\"Name in URL\" with value ", StringComparison.Ordinal))
                return null;

            if (message != null)
            {
                // Split the message to get the page Id
                var messageGroups = message.Split('(').ToList().LastOrDefault();
                var pageIdString = messageGroups?.Split(')').ToList().FirstOrDefault();
                if (string.IsNullOrWhiteSpace(pageIdString))
                    return null;

                try
                {
                    // Locate the existing press release page with the retrieved page Id
                    if (int.TryParse(pageIdString, out var pageId))
                    {
                        var pageData = _contentRepository.Get<PressReleasePage>(new ContentReference(pageId));
                        lock (_lockToAddMissedPage)
                        {
                            if (pressReleasePagesAll.FirstOrDefault(
                                    w => w.ContentLink.CompareToIgnoreWorkID(pageData.ContentLink)) == null)
                            {
                                pressReleasePagesAll.Enqueue(pageData);
                                return pageId;
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger.Error($"Page wasn't processed. Exception: {e}");
                }
            }
            return null;
        }
    }
}
