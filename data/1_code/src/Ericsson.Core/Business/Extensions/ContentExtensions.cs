using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.DataAccess;
using EPiServer.Filters;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Helpers;
using EPiServer.Framework.Web;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Configuration.Kaltura;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using EnumsNET;
using EPiServer.Cms.Shell;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess.Internal;
using EPiServer.Framework.Cache;
using Ericsson.Core.Services.ContextCacheBehaviors;
using Microsoft.AspNetCore.Http;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Business.Extensions
{
    /// <summary>
    /// Extension methods for content
    /// </summary>
    public static class ContentExtensions
    {
        private static IContentRepository ContentRepository => ServiceLocator.Current.GetInstance<IContentRepository>();
        private static ISettingRepository SettingRepository => ServiceLocator.Current.GetInstance<ISettingRepository>();

        private static IContentVersionRepository ContentVersionRepository => ServiceLocator.Current.GetInstance<
            IContentVersionRepository>();

        private static IContentCacheRemover ContentCacheRemover => ServiceLocator.Current.GetInstance<
            IContentCacheRemover>();

        private static IWebsiteLogger WebsiteLogger => ServiceLocator.Current.GetInstance<
            IWebsiteLogger>();

        private static ILanguageBranchRepository LanguageBranchRepository =>
            ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();

        private static KalturaSection KalturaSection => ServiceLocator.Current.GetInstance<KalturaSection>();

        private static ISynchronizedObjectInstanceCache ObjectInstanceCache =>
            ServiceLocator.Current.GetInstance<ISynchronizedObjectInstanceCache>();


        /// <summary>
        /// Filters content which should not be visible to the user. 
        /// </summary>
        public static IEnumerable<T> FilterForDisplay<T>(this IEnumerable<T> contents, bool requirePageTemplate = false,
            bool requireVisibleInMenu = false)
            where T : IContent
        {
            var accessFilter = new FilterAccess();
            var publishedFilter = new FilterPublished();
            contents = contents.Where(x => !publishedFilter.ShouldFilter(x) && !accessFilter.ShouldFilter(x));
            if (requirePageTemplate)
            {
                var templateFilter = ServiceLocator.Current.GetInstance<FilterTemplate>();
                templateFilter.TemplateTypeCategories = TemplateTypeCategories.Request;
                contents = contents.Where(x => !templateFilter.ShouldFilter(x));
            }

            if (requireVisibleInMenu)
            {
                contents = contents.Where(x => VisibleInMenu(x));
            }

            return contents;
        }

        private static bool VisibleInMenu(IContent content)
        {
            if (!(content is PageData page))
            {
                return true;
            }

            return page.VisibleInMenu;
        }

        /// <summary>
        /// Gets the page listing heading (with fall back to Page Name if all listing headline properties are empty).
        /// </summary>
        /// <param name="publicPage">The public page.</param>
        /// <returns></returns>
        public static string GetPageListingHeading(this PublicContentPage publicPage)
        {
            if (publicPage is ListablePage listable && !string.IsNullOrWhiteSpace(listable.ListHeading))
                return listable.ListHeading;

            if (publicPage != null && !string.IsNullOrWhiteSpace(publicPage.Heading))
                return publicPage.Heading;

            return publicPage?.Name;
        }

        /// <summary>
        /// Gets the navigation heading of a public content page (use in breadcrumb, left menu).
        /// </summary>
        /// <param name="publicPage">The public page.</param>
        /// <returns></returns>
        public static string GetNavigationHeading(this PublicContentPage publicPage)
        {
            if (publicPage is ListablePage listable && !string.IsNullOrWhiteSpace(listable.ListHeading))
                return listable.ListHeading;

            // custom heading for SpeakerPage
            if (publicPage is SpeakerPage speakerPage)
            {
                if (speakerPage.SpeakerName is {IsEmpty: false})
                {
                    return StringHelpers.StripHtmlWithHtmlDecode(speakerPage.SpeakerName.ToString());
                }
                
                if (!string.IsNullOrEmpty(speakerPage.MetaTitle))
                {
                    return speakerPage.MetaTitle;
                }
            }

            if (publicPage != null && !string.IsNullOrWhiteSpace(publicPage.Heading))
                return publicPage.Heading;

            return publicPage?.Name;
        }

        /// <summary>
        /// Get ListingImage if any, if not then fallback to MainImage or given custom image property
        /// </summary>
        public static ExtendedImageReference GetListingImageWithFallback(this PublicContentPage publicPage)
        {
            string caption = publicPage.Heading.Fallback(publicPage.Name);
            if (publicPage is IHasListImage listablePage && !ContentReference.IsNullOrEmpty(listablePage.ListImage))
            {
                return new ExtendedImageReference(
                    listablePage.ListImage,
                    listablePage.ListImage.GetQBankAltText()
                        .Fallback(listablePage.ListImageAltText)
                        .Fallback(listablePage.ListImage.GetMediaName())
                        .Fallback(" "),
                    listablePage.ListHeading.Fallback(),
                    caption);
            }

            string listHeading = publicPage.Heading.Fallback(publicPage.Name);
            if (publicPage is IHasMainImage pgHasMainImage && !ContentReference.IsNullOrEmpty(pgHasMainImage.MainImage))
            {
                caption = pgHasMainImage.ImageCaption.Fallback(publicPage.Heading).Fallback(publicPage.Name);
                return new ExtendedImageReference(
                    pgHasMainImage.MainImage,
                    pgHasMainImage.AltText.Fallback(pgHasMainImage.MainImage.GetMediaName()),
                    listHeading,
                    caption);
            }

            if (!ContentReference.IsNullOrEmpty(publicPage.ShareImage))
            {
                return new ExtendedImageReference(
                    publicPage.ShareImage,
                    publicPage.ShareImage.GetQBankAltText().Fallback(publicPage.ShareImageAlt.Fallback(" ")),
                    listHeading,
                    caption);
            }

            if (!ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.ListingImageFallback))
            {
                return new ExtendedImageReference(
                    SettingRepository.SiteSettings.ListingImageFallback,
                    SettingRepository.SiteSettings.ListingImageFallbackAltText.Fallback(),
                    listHeading,
                    caption);
            }

            return null;
        }

        /// <summary>
        /// Get ListingImage and ListingHeading, fallback to MainImage or fallback to the <see cref="SiteSettingsPage"/>'s ListingImageFallback and Heading
        /// </summary>
        public static Tuple<ExtendedImageReference, string> GetListingImageHeading(this PublicContentPage publicPage)
        {
            var imgLink = GetListingImageWithFallback(publicPage);
            var heading = string.Empty;
            if (publicPage is ListablePage listablePage)
            {
                heading = listablePage.ListHeading;
            }
            else if (publicPage is MarketplaceProductPage marketplaceProductPage)
            {
                heading = !string.IsNullOrEmpty(marketplaceProductPage.ProductName)
                    ? marketplaceProductPage.ProductName
                    : marketplaceProductPage.Name;
            }
            else if (publicPage != null)
            {
                heading = publicPage.Heading.Fallback(publicPage.Name);
            }

            return new Tuple<ExtendedImageReference, string>(imgLink, heading);
        }

        /// <summary>
        /// Determines whether this content is published.
        /// </summary>
        /// <param name="content">The content.</param>
        /// <returns>
        ///   <c>true</c> if the specified content is published; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsContentPublished(this IContent content)
        {
            var repository = ServiceLocator.Current.GetInstance<IPublishedStateAssessor>();
            return repository.IsPublished(content, PagePublishedStatus.Published);
        }

        /// <summary>
        /// Custom start publish date of Ericsson site (to handle start time on event page).
        /// </summary>
        /// <param name="content">The content.</param>
        /// <returns></returns>
        public static DateTime? EricssonStartPublish(this IContent content)
        {
            if (content is IVersionable versionable)
            {
                if (versionable is EventPage eventPage)
                    return eventPage.ConvertedEventStartTime == DateTime.MinValue
                        ? eventPage.StartPublish
                        : eventPage.ConvertedEventStartTime;

                return versionable.StartPublish;
            }

            return null;
        }

        /// <summary>
        /// Custom start publish.
        /// </summary>
        /// <param name="content">The content.</param>
        /// <returns></returns>
        public static DateTime? GetStartPublish(this IContent content)
        {
            return content is IVersionable versionable ? versionable.StartPublish : null;
        }

        /// <summary>
        /// Determines whether the specified content has not been modified for the given months.
        /// </summary>
        /// <param name="content">The content.</param>
        /// /// <param name="months">The months.</param>
        /// <returns></returns>
        public static bool HasNotBeenModifiedFor(this IContent content, int months)
        {
            if (content is IChangeTrackable iChangeTrackable)
            {
                return DateTime.Now.AddMonths(months) > iChangeTrackable.Saved;
            }

            return false;
        }


        /// <summary>
        /// Get the displayed hash tags (when the page is displayed, the hash tags will have spaces removed).
        /// </summary>
        /// <param name="publicContentPage">The public content page.</param>
        /// <returns></returns>
        public static IEnumerable<string> DisplayHashTags(this PublicContentPage publicContentPage)
        {
            return publicContentPage.HashTags?.Select(t => t.Replace(" ", string.Empty));
        }

        /// <summary>
        /// Returns page's language version's visible market IDs
        /// for the master version it is distinct of combination of all versions' visible market IDs
        /// </summary>
        public static IEnumerable<ContentReference> VisibleAssignedMarketIDs(this PublicContentPage page)
        {
            if (!page.IsMasterLanguageBranch)
                return page.MarketVisible ?? Enumerable.Empty<ContentReference>();

            // load & merge language branches
            var langVersions = ContentRepository.GetLanguageBranches<PublicContentPage>(page.ContentLink);
            return langVersions.Where(p => p.Status == VersionStatus.Published)
                .SelectMany(p => p.MarketVisible ?? [])
                .Distinct();
        }

        /// <summary>
        /// Return true if given content has any Xhtml, ContentArea uses visitor group
        /// </summary>
        public static bool ContainsPersonalizedContent(this IContent content)
        {
            if (content == null)
                return false;

            var areaProps = content.GetType().GetProperties()
                .Where(p => typeof(XhtmlString).IsAssignableFrom(p.PropertyType));

            var areas = areaProps.Select(prop => prop.GetValue(content) as XhtmlString)
                .Where(a => a != null && !a.IsEmpty);
            if (!areas.Any())
                return false;

            var hasPersc = false;
            foreach (var ca in areas)
            {
                var cfs = ca.Fragments.Where(f => f is ContentFragment).Cast<ContentFragment>().ToList();

                if (cfs.Any(f => !string.IsNullOrWhiteSpace(f.ContentGroup)))
                {
                    hasPersc = true;
                    break;
                }

                // any FormContainer item contained
                foreach (var f in cfs)
                {
                    if (f.GetContent(true) is EPiServer.Forms.Implementation.Elements.FormContainerBlock)
                    {
                        hasPersc = true;
                        break;
                    }
                }

                if (hasPersc)
                    break;
            }

            return hasPersc;
        }

        // The data-groups attribute contains the added VGs' Guid,
        // e.g data-groups="487017ea-99a0-450f-94ff-2567833811d6,7778dde8-6b2f-4922-99eb-a47d65baae59"
        private static readonly Regex rgxDataGrps = new Regex("(data-groups=\"){1}([0-9A-Fa-f\\-]{36},?)*",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        /// <summary>
        /// Return a separated string from the added VGs, a value shows that the content contain a Form or not
        /// </summary>
        public static IEnumerable<KeyValuePair<string, string>> GetAddedDataGroupPairs(this IContent content,
            out bool containsForm)
        {
            containsForm = false;
            var dgrpsPairs = new List<KeyValuePair<string, string>>();

            foreach (var ca in GetNonEmptyXHtmls(content))
            {
                var cfs = ca.Fragments.Where(f => f is ContentFragment).Cast<ContentFragment>()
                    .Where(f => !string.IsNullOrWhiteSpace(f.ContentGroup)).ToList();

                Match grpMatch;
                // extract data-groups attribute value from each InternalString, & any FormContainer contained
                // Note: the Everyone has data-groups of null/empty                          
                foreach (var fgm in cfs)
                {
                    // e.g. <div data-classid="36f4349b-8093-492b-b616-05d8964e4c89" data-contentgroup="group_1568193012652" ...
                    // ... data-groups="487017ea-99a0-450f-94ff-2567833811d6,7778dde8-6b2f-4922-99eb-a47d65baae59">{}</div>
                    //var itnalString = fgm.InternalFormat;
                    grpMatch = rgxDataGrps.Match(fgm.InternalFormat);
                    if (grpMatch.Success)
                    {
                        dgrpsPairs.Add(new KeyValuePair<string, string>(fgm.ContentGroup,
                            grpMatch.Value?.Replace("data-groups=\"", "")));
                    }

                    if (!containsForm)
                    {
                        containsForm =
                            fgm.GetContent(true) is EPiServer.Forms.Implementation.Elements.FormContainerBlock;
                    }
                }
            }

            return dgrpsPairs;
        }

        /// <summary>
        /// Return a separated string of Guid of added VGs, a value shows that the content contain a Form or not
        /// </summary>
        public static IEnumerable<string> GetAddedDataGroupIds(this IContent content, out bool containsForm)
        {
            containsForm = false;
            var vgIds = new List<string>();
            Match grpMatch;
            StringFragmentCollection fgms;

            // extract data-groups attribute value from each InternalString, & any FormContainer contained
            foreach (var ca in GetNonEmptyXHtmls(content))
            {
                fgms = ca.Fragments;
                var allCfs = fgms.Where(f => f is ContentFragment).Cast<ContentFragment>().ToList();

                // ContentFragment which is personalized has non-empty ContentGroup, e.g. data-contentgroup="group_1568193012652" ...
                var cfs = allCfs.Where(c => !string.IsNullOrWhiteSpace(c.ContentGroup)).ToList();

                // PersonalizedContentFragment is placed in Xhtml has empty ContentGroup, e.g. data-contentgroup="" ...
                var pfs = fgms.Where(f => f is PersonalizedContentFragment).Concat(cfs).ToList();

                // Note: the Everyone VG has data-groups of null/empty                          
                foreach (var fgm in pfs)
                {
                    // e.g. <div data-classid="36f4349b-8093-492b-b616-05d8964e4c89" data-contentgroup="group_1568193012652" ...
                    // ... data-groups="487017ea-99a0-450f-94ff-2567833811d6,7778dde8-6b2f-4922-99eb-a47d65baae59">{}</div>
                    grpMatch = rgxDataGrps.Match(fgm.InternalFormat);
                    if (grpMatch.Success)
                    {
                        vgIds.Add(grpMatch.Value?.Replace("data-groups=\"", ""));
                    }
                }

                // un-personalized ContentFragment which its content might be a Form
                if (!containsForm)
                {
                    var unpfs = allCfs.Where(f => !cfs.Contains(f));
                    foreach (var fgm in unpfs)
                    {
                        if (fgm.GetContent(true) is EPiServer.Forms.Implementation.Elements.FormContainerBlock)
                        {
                            containsForm = true;
                            break;
                        }
                    }
                }
            }

            return vgIds;
        }

        private static IEnumerable<XhtmlString> GetNonEmptyXHtmls(IContent content)
        {
            if (content != null)
            {
                var areaProps = content.GetType().GetProperties()
                    .Where(p => typeof(XhtmlString).IsAssignableFrom(p.PropertyType)).ToList();

                foreach (var ap in areaProps)
                {
                    var val = ap.GetValue(content) as XhtmlString;
                    if (val != null && !val.IsEmpty)
                        yield return val;
                }
            }
        }

        /// <summary>
        /// Search attachment and read content of which has length < 20MB
        /// </summary>
        /// <param name="mediaData"></param>
        /// <returns></returns>
        public static Attachment SearchGenericMedia(this GenericMedia mediaData)
        {
            if (ContentIndexer.Instance.Conventions.ShouldIndexAttachmentConvention.ShouldIndexAttachment(mediaData)
                    .HasValue &&
                ContentIndexer.Instance.Conventions.ShouldIndexAttachmentConvention.ShouldIndexAttachment(mediaData)
                    .Value)
            {
                if (mediaData.BinaryData.IsNotNull() && (mediaData is PdfFile || mediaData is OfficeFile))
                {
                    try
                    {
                        using (var stream = mediaData.BinaryData.OpenRead())
                        {
                            if (stream.Length < 20971520)
                            {
                                return new Attachment(() => mediaData.BinaryData.OpenRead());
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        return null;
                    }
                }
            }

            return null;
        }

        public static string GetSeriesName(this PodcastPage podcastPage)
        {
            ContentRepository.TryGet(podcastPage.SeriesTag, out TagPage seriesTag);

            return seriesTag == null
                ? ""
                : (!string.IsNullOrWhiteSpace(seriesTag.Heading) ? seriesTag.Heading : seriesTag.Name);
        }

        public static PublicContentPage GetSeries(this PodcastPage podcastPage)
        {
            var ancestors = ContentRepository.GetAncestors(podcastPage.ContentLink);

            return ancestors.FirstOrDefault() as PublicContentPage;
        }

        public static string GetAudioUrl(this PodcastPage podcastPage)
        {
            var videoId = podcastPage.QBankKalturaId ?? podcastPage.AudioId;

            return string.Format(WebApiConstants.PodcastVideoUrl, KalturaSection.PartnerId, videoId);
        }

        /// <summary>
        /// run modified content
        /// </summary>
        /// <param name="content">content need to update</param>
        /// <param name="modifiedAction">action that update content information</param>
        /// <param name="errorMessage"></param>
        /// <param name="keepModifiedDate">keep modified date, which mean can change modified date of content to any time</param>
        /// <param name="saveAction">save action - equivalent to Episerver SaveAction</param>
        /// <param name="accessLevel">access level - equivalent to Episerver AccessLevel</param>
        /// <param name="caller"></param>
        /// <typeparam name="T">Specific of content type</typeparam>
        /// <returns>true if update content without any error</returns>
        public static bool ModifiedContent<T>(this T content, Action<T> modifiedAction, out string errorMessage,
            bool keepModifiedDate,
            SaveAction saveAction = SaveAction.Patch, AccessLevel accessLevel = AccessLevel.NoAccess,
            [CallerMemberName] string caller = "") where T : ContentData
        {
            errorMessage = string.Empty;
            if (content is not IContent || content.CreateWritableClone() is not T writeableContent)
            {
                return false;
            }

            if (modifiedAction == null)
            {
                return false;
            }

            modifiedAction.Invoke(writeableContent);
            return InternalModifiedContent(writeableContent as IContent, keepModifiedDate, out errorMessage, saveAction,
                accessLevel);
        }

        /// <summary>
        /// Save content with specific action
        /// </summary>
        /// <param name="writeableContent">writeable content</param>
        /// <param name="keepModifiedDate">keep modified date, which mean can change modified date of content to any time</param>
        /// <param name="errorMessage"></param>
        /// <param name="saveAction">save action - equivalent to Episerver SaveAction</param>
        /// <param name="accessLevel">access level - equivalent to Episerver AccessLevel</param>
        /// <param name="caller"></param>
        /// <returns>true if update content without any error</returns>
        private static bool InternalModifiedContent(this IContent writeableContent, bool keepModifiedDate,
            out string errorMessage, SaveAction saveAction = SaveAction.Patch,
            AccessLevel accessLevel = AccessLevel.NoAccess,
            [CallerMemberName] string caller = "")
        {
            try
            {
                errorMessage = string.Empty;
                var httpContext = ServiceLocator.Current.GetInstance<IHttpContextAccessor>().HttpContext;
                var contentMessage =
                    $"Start saving content {writeableContent.ContentLink} - {keepModifiedDate} - {saveAction.AsString()} - {caller}";
                if (httpContext == null)
                {
                    contentMessage += $" - call by system";
                }
                else
                {
                    contentMessage +=
                        $" - call by client {httpContext.Request.Path} - {httpContext.User.Identity?.Name}";
                }

                WebsiteLogger.Error(contentMessage);
                // if we want to change modified date of page content which is not allowed by default
                using (new ContentCacheBehaviorScope(keepModifiedDate))
                {
                    ContentRepository.Save(writeableContent, saveAction, accessLevel);
                    return true;
                }
            }
            catch (Exception e)
            {
                errorMessage = e.Message;
                WebsiteLogger.Error(e, $"Update word cloud for content {writeableContent.ContentLink.ID} fail");
                return false;
            }
        }

        /// <summary>
        /// make sure content always is newest content in database before saving
        /// cache of content will be clear then getting latest content from database
        /// should use for job
        /// </summary>
        /// <param name="content">content need top update</param>
        /// <param name="modifiedAction">action that update content information</param>
        /// <param name="latestContent">latest content from database</param>
        /// <param name="callBy">method that call this function</param>
        /// <param name="keepModifiedDate">keep modified date, which mean can change modified date of content to any time</param>
        /// <param name="saveAction"></param>
        /// <param name="accessLevel"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool SaveWithLatestPublishedVersion<T>(this T content,
            Action<T> modifiedAction,
            out T latestContent,
            [CallerMemberName] string callBy = "",
            bool keepModifiedDate = true,
            SaveAction saveAction = SaveAction.Patch,
            AccessLevel accessLevel = AccessLevel.NoAccess) where T : ContentData, ILocalizable, IContent
        {
            latestContent = content;
            try
            {
                var latestPublishedVersion =
                    ContentVersionRepository.LoadPublished(content.ContentLink, content.Language.Name);
                var loader = ServiceLocator.Current.GetInstance<ContentLoadDB>();
                var directlyContentFromDb =
                    loader.LoadVersion(latestPublishedVersion.ContentLink, GetLanguageId(content.Language));
                if (directlyContentFromDb is not T updateContent)
                {
                    return false;
                }

                latestContent = updateContent;

                WebsiteLogger.Error(
                    $"Save content with latest version {callBy}, {DateTime.UtcNow}, old Content {content.ContentLink}, new content: {latestContent.ContentLink}, lang: {content.Language}");

                return ModifiedContent(updateContent, modifiedAction, out var errorMessage, keepModifiedDate,
                    saveAction, accessLevel, callBy);
            }
            catch (Exception e)
            {
                WebsiteLogger.Error(e, $"Save latest content error: {callBy}");
                return false;
            }
        }

        private static int GetLanguageId(CultureInfo language)
        {
            if (language == null || language.Equals(CultureInfo.InvariantCulture))
            {
                return -1;
            }

            var languageBranch = LanguageBranchRepository.Load(language);
            return languageBranch?.ID ?? -1;
        }

        /// <summary>
        /// Load latest content version (Published version )
        /// </summary>
        /// <param name="content">Content need to load latest published version</param>
        /// <typeparam name="T">Type of content</typeparam>
        /// <returns>Latest version of content</returns>
        public static T LoadLatestPublishedContent<T>(this T content) where T : ContentData, ILocalizable, IContent
        {
            // load draft or published version of current content
            var latestVersion = ContentVersionRepository.LoadPublished(content.ContentLink, content.Language.Name);
            var loader = ServiceLocator.Current.GetInstance<ContentLoadDB>();
            var directlyContentFromDb =
                loader.LoadVersion(latestVersion.ContentLink, GetLanguageId(content.Language));
            // otherwise, get latest content version
            return directlyContentFromDb as T;
        }

        /// <summary>
        /// Load latest content version (Publish or latest draft)
        /// </summary>
        /// <param name="content">Content need to load latest version</param>
        /// <typeparam name="T">Type of content</typeparam>
        /// <returns>Latest version of content</returns>
        public static T LoadLatestContent<T>(this T content) where T : IContent
        {
            // load draft or published version of current content
            var latestVersion = ContentVersionRepository.LoadCommonDraft(content.ContentLink, content.LanguageBranch());

            // if latest version is exactly the same data with content => content is latest version => return content
            if (latestVersion.ContentLink.Equals(content.ContentLink))
            {
                return content;
            }

            // otherwise, get latest content version
            return ContentRepository.Get<T>(latestVersion.ContentLink);
        }

        public static DateTime ConvertEndTimeToSelectedTimeZone(this EventPage eventPage)
        {
            try
            {
                if (string.IsNullOrEmpty(eventPage.TimeZone)
                    || eventPage.ConvertedEventStartTime == DateTime.MinValue
                    || eventPage.ConvertedEventEndTime == DateTime.MinValue)
                    return DateTime.MinValue;

                var timezoneInfo = TimeZoneInfo.FindSystemTimeZoneById(eventPage.TimeZone);
                return TimeZoneInfo.ConvertTimeToUtc(eventPage.ConvertedEventEndTime, timezoneInfo);
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Check an EventPage is future event
        /// </summary>
        /// <param name="eventPage">the Event page</param>
        /// <returns>Return true if future event, else false</returns>
        public static bool IsFutureEvent(this EventPage eventPage)
        {
            try
            {
                var dateEndDateTimeUtc = eventPage.ConvertEndTimeToSelectedTimeZone();
                return DateTime.UtcNow <= dateEndDateTimeUtc;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Cache property for content types because using reflection within a loop can lead to a decrease in performance
        /// </summary>
        /// <param name="content"></param>
        /// <returns>Dictionary with key as property name and value as property info</returns>
        public static Dictionary<string, PropertyInfo> GetPropertyInfosFromContent(this IContent content)
        {
            var cacheKey = $"{content.ContentTypeID}_PropertyInfos";
            if (ObjectInstanceCache.TryGet<Dictionary<string, PropertyInfo>>(cacheKey, ReadStrategy.Immediate,
                    out var result))
            {
                return result;
            }

            var propertyInfos = content.GetType().GetProperties()
                .ToDictionary(info => info.Name, info => info);
            ObjectInstanceCache.Insert(cacheKey, propertyInfos,
                new CacheEvictionPolicy(TimeSpan.FromDays(30), CacheTimeoutType.Absolute));
            return propertyInfos;
        }

        /// <summary>
        /// Get Kaltura ID from Qbank Media or custom field in content.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static string GetKalturaId(this IContent content)
        {
            if (content is not IHasQBankKalturaPicker qBankKalturaPicker)
            {
                return null;
            }
            
            return !string.IsNullOrEmpty(qBankKalturaPicker.QBankKalturaId)
                ? qBankKalturaPicker.QBankKalturaId
                : qBankKalturaPicker.GetKalturaId();
        }

        public static bool TryGetValidTagPage(this PublicContentPage publicContentPage, out TagPage tagPage,
            bool ignoreSiteSettingCheck = false)
        {
            if (ContentRepository.TryGetPublishedContent(publicContentPage.ContentTypeTag, out TagPage content))
            {
                if (ignoreSiteSettingCheck)
                {
                    tagPage = content;
                    return true;
                }
                
                var siteSettingsPage = SiteSettingHelpers.SettingRepository.GetSiteSettingsForContent(publicContentPage.ContentLink);
                var result = siteSettingsPage.HiddenContentTypeTags?.Contains(content.ContentLink) != true;
                if (result)
                {
                    tagPage = content;
                    return true;
                }
            }

            tagPage = null;
            return false;
        }

        public static string GetValidContentTypeText(this PublicContentPage publicContentPage, bool ignoreSiteSettingCheck = false)
        {
            return publicContentPage.TryGetValidTagPage(out var tagPage, ignoreSiteSettingCheck) ? tagPage.GetTagPageHeading() : string.Empty;
        }
        
        public static string? GetTagPageHeading(this TagPage tagPage)
        {
            return string.IsNullOrWhiteSpace(tagPage.Heading) ? tagPage.Name : tagPage.Heading;
        }

        public static string? GetHeadingWithFallbackToName(this PublicContentPage page)
        {
            return !string.IsNullOrWhiteSpace(page.Heading) ? page.Heading : page.Name;
        }
 
        
        public static string? SearchEngineVisibility(this PublicContentPage publicContentPage)
        {
            return publicContentPage.SearchEngineVisibility;
        }

        public static List<TagPage> GetCategoryTagPages(this PublicContentPage publicContent, CultureInfo cultureInfo, bool onlyPublished)
        {
            return ContentRepository.GetItems<TagPage>(publicContent.ContentTags, cultureInfo, onlyPublished).ToList();
        }

        public static List<string> GetCategoryTagNames(this PublicContentPage publicContent, CultureInfo cultureInfo, bool onlyPublished)
        {
            var tagPages = GetCategoryTagPages(publicContent, cultureInfo, onlyPublished);
            return tagPages.Select(tag => tag.GetTagPageHeading()).ToList();
        }

        public static List<SpeakerPage> GetSpeakerPages(this SessionPage page, CultureInfo cultureInfo, bool onlyPublished)
        {
            return ContentRepository.GetItems<SpeakerPage>(page.Speakers, cultureInfo, onlyPublished).ToList();
        }
        
        public static string GetSessionStartTimeString(this SessionPage page)
        {
            return page.StartDateTime.ToTimezoneFormat(page.TimeZone);
        }
    }
}