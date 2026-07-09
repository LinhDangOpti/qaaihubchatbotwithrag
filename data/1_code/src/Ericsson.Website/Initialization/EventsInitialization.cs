using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Api;
using EPiServer.Find.Cms;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Metadata;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using EPiBootstrapArea;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Framework.Localization;
using Microsoft.AspNetCore.Http;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Services.RecentlyChangedContents;
using Qbank.Connector.EpiCore.Extend.Models;
using Ericsson.Application.Contracts.User;
using Ericsson.Application.Contracts.YoutubeData;
using static Ericsson.Core.Global;

namespace Ericsson.Website.Initialization
{
    /// <summary>
    /// This initialization module provides handlers for EPiServer content events.
    /// </summary>
    /// <seealso cref="EPiServer.Framework.IInitializableModule" />
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class EventsInitialization : IInitializableModule
    {
        private static IWebsiteLogger _logger;
        private const string TraceEventLogPrefix = "trace_event_log";
        private const string DisplayOption = "data-epi-content-display-option";
        
        private static IWebsiteCache _websiteCache;
        private static IContentRepository _contentRepository;
        private static CloudflareConfiguration _cfConfiguration;
        private static IKalturaClient _kalturaClient;
        private static IContentVersionRepository _contentVersionRepository;
        private static ICfCacheService _cfCacheService;
        private readonly Injected<IUserService> _userService;

        public void Initialize(InitializationEngine context)
        {
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _websiteCache = ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _cfConfiguration = ServiceLocator.Current.GetInstance<CloudflareConfiguration>();
            _kalturaClient = ServiceLocator.Current.GetInstance<IKalturaClient>();
            _contentVersionRepository = ServiceLocator.Current.GetInstance<IContentVersionRepository>();
            _cfCacheService = ServiceLocator.Current.GetInstance<ICfCacheService>();
            
            var events = ServiceLocator.Current.GetInstance<IContentEvents>();
            events.PublishingContent += Events_PublishingContent;
            events.PublishedContent += Events_PublishedContent;
            events.CreatingContent += Events_CreatingContent;
            events.DeletingContent += Events_DeletingContent;
            events.MovingContent += Events_MovingContent;
            events.SavingContent += Events_SavingContent;
            events.SavedContent += Events_SavedContent;

            context.InitComplete += (sender, e) =>
            {
                // run very lastly
                events.MovedContent += Events_MovedContent;
            };
        }

        #region Event Tracing

        #region Saving

        private void Events_SavingContent(object sender, ContentEventArgs e)
        {
            if (e.Content is PublicContentPage publicContentPage)
            {
                ApplyGalleryBlockDisplayOption(publicContentPage);
                
                // word cloud only apply for english version
                if (!publicContentPage.Language.Name.Equals("en"))
                {
                    publicContentPage.WordCloudsDataStr = null;
                }

                //Because of unknown reason, when removing scheduled of other language version. The very first scheduled time is set as published date instead of null
                //Then when publishing the page, the StartPublish date is not correct. This code below fix this problem
                //It should be removed when cause found
                if (e is SaveContentEventArgs { Transition: { CurrentStatus: VersionStatus.DelayedPublish, NextStatus: VersionStatus.CheckedOut } })
                {
                    publicContentPage.StartPublish = null;
                }
            }
            // Populate QBank metadata for Video Page & video blocks if it has QBank Media File
            if (e.Content is IHasQBankKalturaPicker hasQBankKalturaPicker)
            {
                if (!ContentReference.IsNullOrEmpty(hasQBankKalturaPicker.QBankMediaFile))
                {
                    if (_contentRepository.TryGet<QBankMedia>(hasQBankKalturaPicker.QBankMediaFile, out var qbankMedia))
                    {
                        hasQBankKalturaPicker.QBankKalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                    }
                    else
                    {
                        hasQBankKalturaPicker.QBankKalturaId = string.Empty;
                    }
                }
                else
                {
                    hasQBankKalturaPicker.QBankKalturaId = string.Empty;
                }
            }
            
            // Populate data for small carousel block
            if (e.Content is SmallCarouselBlock smallCarouselBlock)
            {
                if (smallCarouselBlock.Tiles?.Any() == true)
                {
                    foreach (var tile in smallCarouselBlock.Tiles)
                    {
                        tile.PopulateDataForTile();
                    }
                }
            }
            
            ClearRemovedBlockFromTinyMce(e.Content);
            SetFallbackImageAltText(e);
        }
        
        private void Events_SavedContent(object sender, ContentEventArgs e)
        {
            TraceEvent(e);
        }

        #endregion

        #region Moving

        private void Events_MovingContent(object sender, ContentEventArgs e)
        {
            // Trigger object cache event to invalidate cache entries
            _websiteCache.OnContentEvent(sender, e);

            var content = _contentRepository.Get<IContent>(e.ContentLink);
            if (_cfConfiguration.PurgeEnabled)
            {
                // If content is being deleted, we need to call CDN Cache Helper synchronously.
                // Otherwise, the content won't be available when Cache Helper is called in background thread.
                TaskHelper.ExecuteAsyncTaskSynchronously<ICdnCacheHelpers>((cdnCacheHelper) => cdnCacheHelper.AddToPurgingQueueAsync(content, e));
            }
            else
            {
                _logger.Information("Skip this step because Cloudflare:PurgeEnabled is false.");
            }
        }
        
        private void Events_MovedContent(object sender, ContentEventArgs e)
        {
            // Purge the market cache when content is moved to the recycle bin.
            if (_cfConfiguration.PurgeEnabled)
            {
                if (e.Content is LocationPage || (e.Content is MarketTagPage &&
                                                  e.TargetLink.ID.Equals(ContentReference.WasteBasket.ID)))
                {
                    _logger.Information("PurgeMarketCacheEvent:MovedContent");
                    PurgeMarketApiCache();
                }
               
            }
            // index in background
            CustomIndexItemOnMoved(e.Content);
        }

        #endregion

        #region Publishing

        private void Events_PublishingContent(object sender, ContentEventArgs e)
        {
            if (e.Content is IEriChangeTrackable changeTrackable)
            {
                changeTrackable.ActualSavedTime = DateTime.UtcNow;
            }
            //re-validate permission. Show error message if current user hasn't access right
            if (!_userService.Service.HasAccessRight(e.Content, e.RequiredAccess, false))
            {
                e.CancelAction = true;
                e.CancelReason = LocalizationService.Current.GetString("/validations/permission/common");
            }

            //prevent editor use "." in url
            if (e.Content is SitePageData)
            {
                var pageData = (PageData)e.Content;
                var urlSegment = pageData.URLSegment;
                pageData.URLSegment = urlSegment.Replace(".", "-");
            }
            
            if (e.Content is EmbeddableApplicationBlock block)
            {
                EmbeddableApplicationBlockHelper.HandlePublishingBlock(block, e);
            }
            // set Width & Height for ImageFile when publishing,
            // there is no reason Width & Height be used if the content has not been published
            // Move QbankMedia logics to CustomQbankInitialization.cs
            else if (e.Content is ImageFile)
            {
                try
                {
                    var mediaData = (MediaData)e.Content;
                    if (mediaData?.BinaryData != null)
                    {
                        var extension = Path.GetExtension(mediaData.BinaryData.ID.AbsolutePath).Replace(".", string.Empty);
                        // Only update dimension if image extension is in allowed list (resizable)
                        if (!string.IsNullOrWhiteSpace(extension) && Global.ResponsiveImage.ResizableImageExtensions.Contains(extension, StringComparer.InvariantCultureIgnoreCase))
                        {
                            // Only update if the dimension properties have not been set
                            if (e.Content.Property.Contains("Width")
                                && (e.Content.Property["Width"].Value == null || (int)e.Content.Property["Width"].Value == 0))
                            {
                                var dimension = MediaHelpers.GetImageDimension(mediaData.BinaryData);

                                e.Content.Property["Width"].Value = dimension.Item1;

                                if (e.Content.Property.Contains("Height"))
                                    e.Content.Property["Height"].Value = dimension.Item2;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex.Message);
                }
            }
            else if (e.Content is ProductPage prg)
            {
                if (e.RequiredAccess == AccessLevel.NoAccess)
                {
                    prg.SetChangedOnPublish = false;
                }
            }

            if (e.Content is PublicContentPage pcp)
            {
                // Save all visitor groups used on page into hidden field.
                // Also check if the page has Episerver form
                var vgIds = pcp.GetAddedDataGroupIds(out var hasForm);
                pcp.HasForm = hasForm;
                pcp.AddedVisitorGroups = vgIds;

                //Prevent lowercase letters in URL to be changed to uppercase letters
                var urlSegment = pcp.URLSegment;
                pcp.URLSegment = urlSegment.ToLower();
            }

            if (e.Content is BarChartBlock barChartBlock)
            {
                if (barChartBlock.InputChartParameters is { IsEmpty: false })
                {
                    var graphData = ExcelHelper.ConvertTableToGraphData(barChartBlock.InputChartParameters.ToString(), e.Content);

                    if (graphData == null)
                    {
                        e.CancelAction = true;
                        e.CancelReason = LocalizationService.Current.GetString("/validations/donutchartblock/invalid_data");;
                    }
                    
                    var jsonObject = JsonConvert.SerializeObject(graphData);

                    var htmlDecode = WebUtility.HtmlDecode(jsonObject);

                    barChartBlock.InputChartParametersBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(htmlDecode));
                }
            }

            if (e.Content is LineChartBlock lineChartBlock)
            {
                if (lineChartBlock.InputChartParameters != null && !lineChartBlock.InputChartParameters.IsEmpty)
                {
                    var graphData = ExcelHelper.ConvertTableToGraphData(lineChartBlock.InputChartParameters.ToString(), e.Content);

                    if (graphData == null)
                    {
                        e.CancelAction = true;
                        e.CancelReason = LocalizationService.Current.GetString("/validations/donutchartblock/invaliddata");;
                    }
                    
                    var jsonObject = JsonConvert.SerializeObject(graphData);

                    var htmlDecode = WebUtility.HtmlDecode(jsonObject);

                    lineChartBlock.InputChartParametersBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(htmlDecode));
                }
            }

            if (e.Content is AreaChartBlock areaChartBlock)
            {
                if (areaChartBlock.InputChartParameters != null && !areaChartBlock.InputChartParameters.IsEmpty)
                {
                    var graphData = ExcelHelper.ConvertTableToGraphData(areaChartBlock.InputChartParameters.ToString(), e.Content);

                    if (graphData == null)
                    {
                        e.CancelAction = true;
                        e.CancelReason = LocalizationService.Current.GetString("/validations/donutchartblock/invaliddata");;
                    }
                    
                    var jsonObject = JsonConvert.SerializeObject(graphData);

                    var htmlDecode = WebUtility.HtmlDecode(jsonObject);

                    areaChartBlock.InputChartParametersBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(htmlDecode));
                }
            }

            if (e.Content is DonutChartBlock donutChartBlock)
            {
                if (donutChartBlock.InputChartParameters != null && !donutChartBlock.InputChartParameters.IsEmpty)
                {
                    var graphData = ExcelHelper.ConvertTableToGraphData(donutChartBlock.InputChartParameters.ToString(), e.Content);

                    if (graphData == null)
                    {
                        e.CancelAction = true;
                        e.CancelReason = LocalizationService.Current.GetString("/validations/donutchartblock/invaliddata");;
                    }
                    
                    var jsonObject = JsonConvert.SerializeObject(graphData);

                    var htmlDecode = WebUtility.HtmlDecode(jsonObject);

                    donutChartBlock.InputChartParametersBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(htmlDecode));
                }
            }

            if (e.Content is BubbleChartBlock bubbleChartBlock)
            {
                if (bubbleChartBlock.InputChartParameters is { IsEmpty: false })
                {
                    var graphData = ExcelHelper.ConvertTableToGraphData(bubbleChartBlock.InputChartParameters.ToString(), e.Content);

                    if (graphData == null)
                    {
                        e.CancelAction = true;
                        e.CancelReason = LocalizationService.Current.GetString("/validations/donutchartblock/invaliddata");;
                    }
                    
                    var jsonObject = JsonConvert.SerializeObject(graphData);

                    var htmlDecode = WebUtility.HtmlDecode(jsonObject);

                    bubbleChartBlock.InputChartParametersBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(htmlDecode));
                }
            }
            
            if (e.Content is PodcastPage currentPodcastPage)
            {
                var kalturaId = currentPodcastPage.AudioId;
                if (string.IsNullOrEmpty(kalturaId))
                    kalturaId = currentPodcastPage.QBankKalturaId;

                var prevPublishedVersion = _contentVersionRepository.List(currentPodcastPage.ContentLink)
                    .Where(i => i.Status == VersionStatus.Published)
                    .MaxBy(i => i.Saved);
                
                PodcastPage prevPodcastPage = null;

                if (prevPublishedVersion != null)
                {
                    prevPodcastPage = _contentRepository.Get<PodcastPage>(prevPublishedVersion.ContentLink);
                }

                if (string.IsNullOrEmpty(kalturaId) ||
                    (prevPodcastPage != null && prevPodcastPage.AudioId == currentPodcastPage.AudioId &&
                     currentPodcastPage.AudioDuration > 0 && currentPodcastPage.AudioLength > 0))
                {
                    if (string.IsNullOrEmpty(kalturaId))
                    {
                        currentPodcastPage.AudioDuration = 0;
                        currentPodcastPage.AudioLength = 0;
                    }
                }
                else
                {
                    var media = _kalturaClient.GetMediaAsync(kalturaId).Result;

                    if (media is { Duration: > 0 } && !string.IsNullOrEmpty(media.DataUrl))
                    {
                        currentPodcastPage.AudioDuration = media.Duration;
                        var fileSize = HttpRequestBaseHelper.GetTotalBytes(new Uri(media.DataUrl)).Result;

                        if (fileSize.HasValue)
                        {
                            currentPodcastPage.AudioLength = (int)fileSize.Value;
                        }
                    }
                    else
                    {
                        currentPodcastPage.AudioDuration = 0;
                        currentPodcastPage.AudioLength = 0;
                    }
                }
            }
            
            SyncYoutubeData(e);
            ConvertDivToSpanForHeadingInPages(e);
            GetVideoDataFromKaltura(e);
        }

        private void Events_PublishedContent(object sender, ContentEventArgs e)
        {
            // TraceEvent(e);
            if (e is SaveContentEventArgs saveContentEventArgs)
            {
                var isDelayPublished = saveContentEventArgs.Transition.CurrentStatus == VersionStatus.DelayedPublish &&
                                       saveContentEventArgs.Transition.NextStatus == VersionStatus.Published;
                if (isDelayPublished)
                {
                    AddRecentlyPublishedContent(e, ContentEventType.Published, DateTime.UtcNow, ContentDeviceType.Client);

                }
                else
                {
                    AddRecentlyPublishedContent(e, ContentEventType.Published, DateTime.UtcNow);
                }

            }
            
            if (e.Content is EmbeddableApplicationBlock block)
            {
                EmbeddableApplicationBlockHelper.HandlePublishedBlock(block);
            }

            // Purge cdn cache for the content
            if (_cfConfiguration.PurgeEnabled)
            {
                //Purge market API 
                if (e.Content is MarketTagPage or LocationPage)
                {
                    _logger.Information("PurgeMarketCacheEvent:Published");
                    PurgeMarketApiCache();
                }
                
                TaskHelper.ExecuteAsyncTaskSynchronously<ICdnCacheHelpers>((cdnCacheHelper) =>
                {
                    return cdnCacheHelper.AddToPurgingQueueAsync(e.Content, e);
                });
            }
            else
            {
                _logger.Information("Skip this step because Cloudflare:PurgeEnabled is false.");
            }

            // try clear the content's index if IndexingDisabled is true
            if (e.Content is IIndexingDisable indexDisabledContent && indexDisabledContent.IndexingDisabled)
            {
                IEnumerable<DeleteResult> deleteResults;
                ContentIndexer.Instance.TryDelete(e.Content, out deleteResults);
            }

            // Trigger object cache event to invalidate cache entries
            _websiteCache.OnContentEvent(sender, e);
        }

        #endregion

        #region Deleting

        private void Events_DeletingContent(object sender, DeleteContentEventArgs e)
        {
            var content = _contentRepository.Get<IContent>(e.ContentLink);

            if (_cfConfiguration.PurgeEnabled)
            {
                // If content is being deleted, we need to call CDN Cache Helper synchronously.
                // Otherwise, the content won't be available when Cache Helper is called in background thread.
                TaskHelper.ExecuteAsyncTaskSynchronously<ICdnCacheHelpers>((cdnCacheHelper) => cdnCacheHelper.AddToPurgingQueueAsync(content, e));
            }
            else
            {
                _logger.Information("Skip this step because Cloudflare:PurgeEnabled is false.");
            }

            // Trigger object cache event to invalidate cache entries
            _websiteCache.OnContentEvent(sender, e);
        }

        #endregion

        #region Creating

        private void Events_CreatingContent(object sender, ContentEventArgs e)
        {
            // Handle copy / paste action. In copy / paste, the event doesn't contain content.
            if (e is CopyContentEventArgs copyContentEventArgs)
            {
                var sourceContent = _contentRepository.Get<IContent>(copyContentEventArgs.SourceContentLink);

                if (!_userService.Service.HasAccessRight(sourceContent, AccessLevel.Create, true))
                {
                    e.CancelAction = true;
                    e.CancelReason = LocalizationService.Current.GetString("/validations/permission/common");
                }

                return;
            }


            var settingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
            var siteSettings = settingRepository.GetSiteSettingsForContent(e.Content.ParentLink);

            if (siteSettings == null)
            {
                return;
            }

            //set default visible market to global if the market visible is empty.
            if (e.Content is PublicContentPage publicContentPage)
            {
                if ((publicContentPage.MarketVisible == null || !publicContentPage.MarketVisible.Any()) &&
                    publicContentPage.Language.Name.Equals(Global.SiteMasterLanguage))
                {
                    publicContentPage.MarketVisible = new List<ContentReference>
                    {
                        siteSettings.GlobalMarketTagPage
                    };
                }
            }

            //set NoIndex,NoFollow as default for Marketing landing, Mini-content journey, Tag and Video pages
            if (e.Content is MarketingLandingPage or MiniContentJourneyPage or TagPage or VideoPage or DefaultSearchPage)
            {
                var page = (PublicContentPage)e.Content;

                page.SearchEngineVisibility = Global.RobotConfiguration.NoindexNofollow;
            }

            // set default value for expected content types' properties
            if (e.Content is NewsItemPage newsPage)
            {
                newsPage.ContentTypeTag = siteSettings.NewsItemTag;
            }
            else if (e.Content is PressReleasePage pressRelease)
            {
                pressRelease.ContentTypeTag = siteSettings.PressReleaseTag;
            }
            else if (e.Content is EventPage eventPage)
            {
                eventPage.ContentTypeTag = siteSettings.EventTag;
            }
            else if (e.Content is VideoPage videoPage)
            {
                videoPage.ContentTypeTag = siteSettings.VideoTag;
            }
            else if (e.Content is ContributorPage contributorPage)
            {
                contributorPage.ContentTypeTag = siteSettings.ContributorTag;
            }
            else if (e.Content is BlogPostPage blogPage)
            {
                blogPage.ContentTypeTag = siteSettings.BlogTag;
            }
            else if (e.Content is PodcastPage podcastPage)
            {
                podcastPage.ContentTypeTag = siteSettings.PodcastTag;
            }
            else if (e.Content is EtrReportPage etrReportPage)
            {
                etrReportPage.ContentTypeTag = siteSettings.MagazineTag;
            }
            else if(e.Content is EtrStartPage  etrStartPage)
            {
                etrStartPage.ContentTypeTag = siteSettings.MagazineTag;
            }
        }

        #endregion

        #endregion

        private void AddRecentlyPublishedContent(ContentEventArgs contentEventArgs, ContentEventType contentEventType,
            DateTime savedTime, ContentDeviceType? contentDeviceType = null)
        {
            try
            {
                if (contentEventArgs.Content is not (PublicContentPage or SiteBlockData))
                {
                    return;
                }

                var context = ServiceLocator.Current.GetInstance<IHttpContextAccessor>()?.HttpContext;
                contentDeviceType ??=RecentlyChangedContentService.GetDeviceType(context);
                var service = ServiceLocator.Current.GetInstance<IRecentlyChangedContentService>();
                service.AppendChangedContentAsync(contentEventArgs.Content,
                    contentEventType, contentDeviceType.Value, savedTime).Wait();
            }
            catch (Exception e)
            {
                _logger.Error(e, "Add recent published content error");
            }

        }
        
        private Task CustomIndexItemOnMoved(IContent content)
        {
            try
            {
                if (ContentIndexer.Instance.ShouldIndex(content))
                {
                    return Task.CompletedTask;
                }

                var descendentsReferences = _contentRepository.GetDescendents(content.ContentLink);
                var loaderLanguage = new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster());
                var descendentsContent = _contentRepository.GetItems(descendentsReferences, loaderLanguage).ToList();
                if (!descendentsContent.Any())
                {
                    return Task.CompletedTask;
                }
                _logger.Information($"Start index descendants of {content.Name}|{content.ContentLink.ID}, because moved item is not in index convention");
                // index all descendants if parent is move or delete but parent is not include in index convention which declare in ContentExtensions.cs
                var defaultIndexOptions = ContentIndexer.Instance.Conventions.DefaultIndexOptions();
                defaultIndexOptions.IndexAllLanguageVersions = true;
                ContentIndexer.Instance.Index(descendentsContent, defaultIndexOptions);
                ServiceLocator.Current.GetInstance<IContentCacheVersion>().UpdateVersion();
            }
            catch (Exception e)
            {
                _logger.Error(e, "CustomIndexItemOnMoved fail");
            }

            return Task.CompletedTask;
        }

        private static void SetFallbackImageAltText(ContentEventArgs e)
        {
            if (e.Content is PublicContentPage publicContentPage)
            {
                if (!ContentReference.IsNullOrEmpty(publicContentPage.ShareImage) &&
                    string.IsNullOrEmpty(publicContentPage.ShareImageAlt) &&
                    _contentRepository.TryGet<QBankMedia>(publicContentPage.ShareImage, out var qbankMedia) &&
                    qbankMedia != null)
                {
                    var qBankAltText = qbankMedia.GetQBankAltText();

                    if (!string.IsNullOrEmpty(qBankAltText))
                        publicContentPage.ShareImageAlt = qBankAltText;
                }
            }

            if (e.Content is SiteSettingsPage siteSettingsPage)
            {
                if (!ContentReference.IsNullOrEmpty(siteSettingsPage.ListingImageFallback)
                    && string.IsNullOrWhiteSpace(siteSettingsPage.ListingImageFallbackAltText)
                    && _contentRepository.TryGet(siteSettingsPage.ListingImageFallback, out QBankMedia listingImageMedia)
                    && listingImageMedia != null)
                {
                    siteSettingsPage.ListingImageFallbackAltText = listingImageMedia.GetQBankAltText();
                }
                if (!ContentReference.IsNullOrEmpty(siteSettingsPage.DuoLogo)
                    && string.IsNullOrWhiteSpace(siteSettingsPage.DuoLogoAltText)
                    && _contentRepository.TryGet(siteSettingsPage.DuoLogo, out QBankMedia duoLogoMedia)
                    && duoLogoMedia != null)
                {
                    siteSettingsPage.DuoLogoAltText = duoLogoMedia.GetQBankAltText();
                }
            }
            else if (e.Content is IHasFallbackImageAltText hasFallbackImageAltText)
            {
                SetFallbackImageAltTextIfNeeded(hasFallbackImageAltText);
            }
            else if (e.Content is CarouselBlock carouselBlock)
            {
                if (carouselBlock.Tiles?.Count > 0)
                {
                    foreach (var tile in carouselBlock.Tiles)
                    {
                        SetFallbackImageAltTextIfNeeded(tile);
                    }
                }
            }
            else if (e.Content is CarouselHeroBlock carouselHeroBlock)
            {
                if (carouselHeroBlock.Tiles?.Count > 0)
                {
                    foreach (var tile in carouselHeroBlock.Tiles)
                    {
                        SetFallbackImageAltTextIfNeeded(tile);
                    }
                }
            }
            else if (e.Content is TileTeasersBlock tileTeasersBlock)
            {
                if (tileTeasersBlock.ImageTiles?.Count > 0)
                {
                    foreach (var tile in tileTeasersBlock.ImageTiles)
                    {
                        SetFallbackImageAltTextIfNeeded(tile);
                    }
                }
            }
            else if (e.Content is SmallCarouselBlock smallCarouselBlock)
            {
                if (smallCarouselBlock.Tiles?.Count > 0)
                {
                    foreach (var tile in smallCarouselBlock.Tiles)
                    {
                        SetFallbackImageAltTextIfNeeded(tile);
                    }
                }
            }
        }

        private static void SetFallbackImageAltTextIfNeeded(IHasFallbackImageAltText hasFallbackImageAltText)
        {
            if (hasFallbackImageAltText.NeedsFallbackAltText() && _contentRepository.TryGet<QBankMedia>(hasFallbackImageAltText.GetImageNeedsAltTextReference(), out var qbankMedia) && qbankMedia != null)
            {
                hasFallbackImageAltText.SetFallbackImageAltText(qbankMedia.GetQBankAltText());
            }
        }
        
        public void Preload(string[] parameters)
        {
        }

        public void Uninitialize(InitializationEngine context)
        {
            var events = ServiceLocator.Current.GetInstance<IContentEvents>();
            events.PublishingContent -= Events_PublishingContent;
            events.PublishedContent -= Events_PublishedContent;
            events.CreatingContent -= Events_CreatingContent;
            events.DeletingContent -= Events_DeletingContent;
            events.MovingContent -= Events_MovingContent;
            events.MovedContent -= Events_MovedContent;
            events.SavingContent -= Events_SavingContent;
            events.SavedContent += Events_SavedContent;
        }
        
        private void TraceEvent(ContentEventArgs e)
        {
            try
            {
                var globalSiteSettings = ServiceLocator.Current.GetInstance<ISettingRepository>()
                    .GetSiteSettingsForSite(new ContentReference(5));
                if (!globalSiteSettings.EnableTraceEvent)
                {
                    return;
                }

                Task.Run(() =>
                {
                    string GetContentInfo(IContent content)
                    {
                        if (content == null)
                        {
                            return string.Empty;
                        }
                        var contentInfo = new StringBuilder();
                        contentInfo.Append($"{content.ContentLink} - {content.Name} - {content.GetOriginalType().Name}");
                    
                        if (content is ILocalizable localizable)
                        {
                            contentInfo.Append($" - lang:{localizable.Language.Name}");
                        }

                        if (content is IChangeTrackable changeTrackable)
                        {
                            contentInfo.Append(
                                $" - saved:{changeTrackable.Saved} - changed:{changeTrackable.Changed} - changeBy:{changeTrackable.ChangedBy}");
                        }

                        return contentInfo.ToString();

                    }

                    var contentInfo = GetContentInfo(e.Content);
                    var httpContext = ServiceLocator.Current.GetInstance<IHttpContextAccessor>().HttpContext;
                    if (httpContext == null)
                    {
                        contentInfo += $" - call by job";
                    }
                    else
                    {
                        contentInfo += $" - call by http context {httpContext.Request.Path} - {httpContext.User.Identity?.Name}";
                    }
                    _logger.Error($"{TraceEventLogPrefix}: {contentInfo} - {e.GetOriginalType().Name}");    
                });
              
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }
        
        /// <summary>
        /// Purge market API cache using cloudflare cache service
        /// </summary>
        private void PurgeMarketApiCache()
        {
            var result =  _cfCacheService.PurgeEverythingAsync().Result;
            _logger.Information($"Status: {result.Success}");
        }

        private void GetVideoDataFromKaltura(ContentEventArgs e)
        {
            if (e.Content is not IHasQBankKalturaPicker qBankKalturaPicker)
                return;

            var currentKalturaId = e.Content.GetKalturaId();

            // If no KalturaId, clear media info and exit
            if (string.IsNullOrEmpty(currentKalturaId))
            {
                if(!string.IsNullOrEmpty(qBankKalturaPicker.KalturaMediaInformation))
                    qBankKalturaPicker.KalturaMediaInformation = null;
                return;
            }
            
            // Only call API if media info is missing or KalturaId has changed
            var prevKalturaId = string.Empty;
            if (e.ContentLink.ID > 0)
            {
                var prevPublishedContentLink = _contentVersionRepository.LoadPublished(e.ContentLink)?.ContentLink;
                var prevPublishedContent = prevPublishedContentLink != null ? _contentRepository.Get<IContent>(prevPublishedContentLink) : null;
                prevKalturaId = prevPublishedContent?.GetKalturaId();    
            }

            if (string.IsNullOrEmpty(qBankKalturaPicker.KalturaMediaInformation) ||
                !string.Equals(prevKalturaId, currentKalturaId, StringComparison.Ordinal))
            {
                var media = _kalturaClient.GetMediaAsync(currentKalturaId, useCache:true).Result;
                
                if(media != null && !string.IsNullOrEmpty(media.Id))
                {
                    media.Description = StringHelpers.StripHTML(media.Description);
                }
                qBankKalturaPicker.KalturaMediaInformation = JsonConvert.SerializeObject(media);
            }
        }
        
        private void ClearRemovedBlockFromTinyMce(IContent content)
        {
            // Get tiny mce properties
            var properties = content.Property.Where(p => p.PropertyValueType == typeof(XhtmlString)).ToList();

            if (properties.Count == 0)
            {
                return;
            }

            foreach (var property in properties)
            {
                if (property.IsNull) continue;
                if (property.Value is not XhtmlString xhtmlString || xhtmlString.IsEmpty) continue;
                
                // Get block in tiny mce which is deleted
                var removedFragments = xhtmlString.Fragments
                    .Where(fragment => fragment is ContentFragment contentFragment && ContentReference.IsNullOrEmpty(contentFragment.ContentLink)).ToList();
                
                if (removedFragments.Count == 0) continue;
                
                foreach (var fragment in removedFragments)
                {
                    xhtmlString.Fragments.Remove(fragment);
                }
            }
        }

        /// <summary>
        /// Because div tag is not allowed in heading tag in HTML5 standard,
        /// we need to convert div to span in TinyMCE for heading properties in some pages (Session, Speaker, Event Topic).
        /// </summary>
        /// <param name="e">Current page</param>
        private void ConvertDivToSpanForHeadingInPages(ContentEventArgs e)
        {
            switch (e.Content)
            {
                case EventTopicPage { TopicHeading: not null } eventTopicPage:
                    eventTopicPage.TopicHeading = ConvertDivToSpanInTinyMce(eventTopicPage.TopicHeading);
                    break;
                case SessionPage { EventHeading: not null } sessionPage:
                    sessionPage.EventHeading = ConvertDivToSpanInTinyMce(sessionPage.EventHeading);
                    break;
                case SpeakerPage { SpeakerName: not null } speakerPage:
                    speakerPage.SpeakerName = ConvertDivToSpanInTinyMce(speakerPage.SpeakerName);
                    break;
            }
        }
        
        private XhtmlString ConvertDivToSpanInTinyMce(XhtmlString content)
        {
            if(content == null || content.IsEmpty)
                return content;
            
            var contentString = content.ToHtmlString();
            
            var modifiedContent = contentString
                .Replace("<div", "<span", StringComparison.OrdinalIgnoreCase)
                .Replace("</div>", "</span>", StringComparison.OrdinalIgnoreCase);
            
            return new XhtmlString(modifiedContent);
        }
        /// <summary>
        /// Apply gallery display option based on gallery type, default to FullWidth for Large gallery and HalfWidth for Small gallery
        /// </summary>
        /// <param name="page"></param>
        private void ApplyGalleryBlockDisplayOption(PageData page)
        {
            // In SavingContent, page is already a writable instance
            foreach (var property in page.Property)
            {
                // Only care about ContentArea properties
                if (property.Value is not ContentArea contentArea)
                    continue;

                if (contentArea.Items == null || !contentArea.Items.Any())
                    continue;

                foreach (var item in contentArea.Items)
                {
                    if (ContentReference.IsNullOrEmpty(item.ContentLink))
                        continue;

                    // Only handle ImageGalleryBlock
                    if (!_contentRepository.TryGet(item.ContentLink, out ImageGalleryBlock galleryBlock))
                        continue;

                    // Ensure RenderSettings dictionary exists
                    item.RenderSettings ??= new Dictionary<string, object>();

                    // Get current display option (if any)
                    item.RenderSettings.TryGetValue(DisplayOption, out var currentObj);

                    var currentOption = currentObj?.ToString();

                    if (!string.IsNullOrEmpty(currentOption)) continue;

                    if (galleryBlock.GalleryType == ImageGalleryTypes.Small)
                    {
                        item.RenderSettings[DisplayOption] = ContentAreaTags.HalfWidth;
                    }
                    else if (galleryBlock.GalleryType == ImageGalleryTypes.Large)
                    {
                        item.RenderSettings[DisplayOption] = ContentAreaTags.FullWidth;
                    }
                }
            }
        }

        private void SyncYoutubeData(ContentEventArgs e)
        {
            if (e.Content is not IHasYoutubeMicroData content)
            {
                return;
            }

            var youtubeMetadataService = ServiceLocator.Current.GetInstance<IYoutubeDataService>();
            var currentYoutubeId = content.GetYoutubeId();
            
            // Clear YouTube microdata if data is changed to non YouTube url or empty
            if (string.IsNullOrEmpty(currentYoutubeId))
            {
                content.Title = string.Empty;
                content.Description = string.Empty;
                content.Duration = string.Empty;
                content.UploadDate = string.Empty;
                content.ThumbnailUrl = string.Empty;
                return;
            }
            
            
            var prevYoutubeId = string.Empty;
            if (e.ContentLink.ID <= 0) return;
            
            var prevPublishedContentLink = _contentVersionRepository.LoadPublished(e.ContentLink)?.ContentLink;
            var prevPublishedContent = prevPublishedContentLink != null ? _contentRepository.Get<IContent>(prevPublishedContentLink) : null;
            if (prevPublishedContent is IHasYoutubeMicroData prevContentWithYoutubeData)
            {
                prevYoutubeId = prevContentWithYoutubeData.GetYoutubeId();    
            }
            
            // Only call API if media info is missing or youtubeId has changed
            if (string.Equals(prevYoutubeId, currentYoutubeId, StringComparison.Ordinal)) return;
            var result = youtubeMetadataService.FetchVideoMetadataAsync([currentYoutubeId]).Result;
            var response = result.SuccessfulResults.FirstOrDefault();
            if (response == null)
            {
                _logger.Error($"Failed to fetch YouTube metadata for content {e.Content.ContentLink.ID} with youtube id {currentYoutubeId}");
                return;
            }
            
            if (!content.HasMicroDataChanged(response))
            {
                return;
            }
            
            content.Title = response.Snippet.Title;
            content.Description = response.Snippet.Description;
            content.Duration = response.ContentDetails.Duration;
            content.UploadDate = response.Snippet.PublishedAt;
            content.ThumbnailUrl = response.Snippet.Thumbnails.Default.Url;
        }
    }
}