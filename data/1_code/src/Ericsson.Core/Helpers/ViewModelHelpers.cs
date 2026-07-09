using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web.Routing;
using Ericsson.Configuration.Kaltura;
using Ericsson.Core.Business;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core.Internal;
using EPiServer.Framework.Localization;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.WebApi.Models.Kaltura;
using Newtonsoft.Json;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Class contains common helper methods to handle View Models.
    /// </summary>
    public class ViewModelHelpers
    {
        private static UrlResolver urlResolver => ServiceLocator.Current.GetInstance<UrlResolver>();
        private static ContentLocator contentLocator => ServiceLocator.Current.GetInstance<ContentLocator>();
        private static KalturaSection KalturaConfig => ServiceLocator.Current.GetInstance<KalturaSection>();
        private static IContentLoader ContentLoader => ServiceLocator.Current.GetInstance<ContentLoader>();
        private static LocalizationService LocalizationService => ServiceLocator.Current.GetInstance<LocalizationService>();
        private static ISettingRepository SettingRepository => ServiceLocator.Current.GetInstance<ISettingRepository>();

        public static VideoDataModel GetVideoDataModel(string videoEntry, bool isHeroBackgroundVideo = false)
        {
            var uiConfId = int.Parse(SettingRepository.SiteSettings.EnabledVideoPlayer);
            return string.IsNullOrWhiteSpace(videoEntry) ? null :
                new VideoDataModel(videoEntry)
                {
                    PartnerId = KalturaConfig.PartnerId,
                    UiConfId = uiConfId,
                    HeroVideoUiConfId = KalturaConfig.HeroVideoUiConfId,
                    IsHeroBackgroundVideo = isHeroBackgroundVideo
                };
        }

        public static string GetKalturaManifestUrl(string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return null;
            }

            return string.Format(
                "https://cdnapisec.kaltura.com/p/{0}/sp/{0}00/playManifest/entryId/{1}/format/applehttp/protocol/https",
                KalturaConfig.PartnerId, entryId);
        }

        public static VideoDataModel GetAudioDataModel(string audioEntry)
        {
            return GetDataModel(audioEntry, SettingRepository.SiteSettings.EnabledAudioPlayer);
        }
        
        public static VideoDataModel GetPodcastPageModel(string podcastEntry)
        {
            return GetDataModel(podcastEntry, SettingRepository.SiteSettings.EnablePodcastPlayer);
        }

        private static VideoDataModel GetDataModel(string entry, string audioPlayerId)
        {
            var uiConfId = int.Parse(audioPlayerId);
            return string.IsNullOrWhiteSpace(entry) ? null :
                new VideoDataModel(entry)
                {
                    PartnerId = KalturaConfig.PartnerId,
                    UiConfId = uiConfId,
                    HeroVideoUiConfId = KalturaConfig.HeroVideoUiConfId,
                };
        }

        public static VideoDataModel BuildVideoDataForView(IContentData contentData, ViewDataDictionary viewData)
        {
            var vdoData = new VideoDataModel("");
            if (contentData is VideoBlock vdoBlock)
            {
                var videoEntry = string.IsNullOrWhiteSpace(vdoBlock.QBankKalturaId) ?
                    string.IsNullOrWhiteSpace(vdoBlock.VideoEntry) ? null : vdoBlock.VideoEntry : vdoBlock.QBankKalturaId;

                if (!string.IsNullOrWhiteSpace(videoEntry))
                {
                    vdoData = vdoBlock.IsAudio ? GetAudioDataModel(videoEntry) : GetVideoDataModel(videoEntry);
                }

                vdoData.IsAudio = vdoBlock.IsAudio;
                vdoData.BlockName = (contentData as IContent)?.Name;

                viewData["Thumbnail"] = vdoBlock.ThumbnailImage;
                viewData["Caption"] = vdoBlock.VideoCaption;
                viewData["AltText"] = vdoBlock.AltText;

                if (!string.IsNullOrEmpty(vdoBlock.KalturaMediaInformation))
                {
                    var kalturaMedia = JsonConvert.DeserializeObject<KalturaMediaEntry>(vdoBlock.KalturaMediaInformation);

                    if (kalturaMedia != null)
                    {
                        vdoData.KalturaMediaData = kalturaMedia;
                    }
                }
                vdoData.YoutubeMicrodata = GetYoutubeMicrodata(vdoBlock);
            }
            else if (contentData is VideoPage vdoPage)
            {
                var vdoEntry = string.IsNullOrWhiteSpace(vdoPage.QBankKalturaId) ?
                    string.IsNullOrWhiteSpace(vdoPage.VideoId) ? vdoPage.YoutubeUrl : vdoPage.VideoId : vdoPage.QBankKalturaId;
                vdoData = GetVideoDataModel(vdoEntry);
                
                if (!string.IsNullOrEmpty(vdoPage.KalturaMediaInformation))
                {
                    var kalturaMedia = JsonConvert.DeserializeObject<KalturaMediaEntry>(vdoPage.KalturaMediaInformation);

                    if (kalturaMedia != null)
                    {
                        vdoData.KalturaMediaData = kalturaMedia;
                    }
                }
                
                vdoData.YoutubeMicrodata = GetYoutubeMicrodata(vdoPage);
                vdoData.TargetPage = vdoPage.ContentLink;
                viewData["Thumbnail"] = vdoPage.MainImage;
                viewData["Caption"] = vdoPage.Caption;
                viewData["AltText"] = vdoPage.AltText;
                viewData["Heading"] = vdoPage.Heading;
                viewData["Preamble"] = vdoPage.Preamble;
            }

            return vdoData;
        }
        
        public static YoutubeMetadataModel GetYoutubeMicrodata(IHasYoutubeMicroData content)
        {
            if (!IsYoutubeMetadataPopulated()) return null;

            return new YoutubeMetadataModel
            {
                Title = content.Title,
                Description = content.Description,
                Duration = content.Duration,
                ThumbnailUrl = content.ThumbnailUrl,
                UploadDate = content.UploadDate
            };
            
            //Local functions
            bool IsYoutubeMetadataPopulated()
            {
                return !string.IsNullOrWhiteSpace(content.Title) ||
                       !string.IsNullOrWhiteSpace(content.Description) ||
                       !string.IsNullOrWhiteSpace(content.Duration) ||
                       !string.IsNullOrWhiteSpace(content.ThumbnailUrl) ||
                       !string.IsNullOrWhiteSpace(content.UploadDate);
            }
        }

        /// <summary>
        /// Gets the related contents model (mvc view model) for any public content page.
        /// </summary>
        /// <param name="publicContentPage">The public content page.</param>
        /// <param name="size">The size.</param>
        /// <param name="rootPageReference">The root page reference.</param>
        /// <param name="overrideAbstractType">The abstract type to override current content type.</param>
        /// <returns></returns>
        public static RelatedContentsModel GetRelatedContentsModel(PublicContentPage publicContentPage, int size, ContentReference rootPageReference,
            Type overrideAbstractType = null)
        {
            return new RelatedContentsModel
            {
                Source = publicContentPage.GetRelatedContentSource(),
                Size = size,
                CurrentContentTypeId = publicContentPage.ContentTypeID,
                CurrentContentId = publicContentPage.ContentLink.ID,
                RootNodeId = rootPageReference != null && rootPageReference != ContentReference.EmptyReference ? rootPageReference.ID : 0,
                OverrideAbstractType = overrideAbstractType
            };
        }

        /// <summary>
        /// Retrieves the blog footer from blog start page.
        /// </summary>
        public static BlogPostFooterModel RetrieveBlogFooter(BlogStartPage startPage)
        {
            return (startPage != null) ? new BlogPostFooterModel
            {
                FooterLeftButtonLink = startPage.FooterLeftButtonLink,
                FooterLeftHeading = startPage.FooterLeftHeading,
                FooterLeftButtonText = startPage.FooterLeftButtonText,
                FooterLeftText = startPage.FooterLeftText,
                FooterRightButtonLink = startPage.FooterRightButtonLink,
                FooterRightButtonText = startPage.FooterRightButtonText,
                FooterRightHeading = startPage.FooterRightHeading,
                FooterRightText = startPage.FooterRightText
            } : null;
        }

        /// <summary>
        /// Get all product page descendents of specific page
        /// </summary>
        /// <param name="productPage"></param>
        /// <returns></returns>
        public static List<ProductPageModel> GetAllProductDescendents(ProductPage productPage)
        {
            var productPageModels = new List<ProductPageModel>();

            var pages = contentLocator.GetChildren<ProductPage>(productPage.ContentLink)
                .ToList();

            productPageModels.AddRange(pages.Select(p => new ProductPageModel(p)));

            return productPageModels;
        }

        /// <summary>
        /// Return list of LinkItem from a list of ContentReference of pages
        /// </summary>
        /// <param name="pageLinks">The pages' ContentReferences</param>
        /// <param name="alterUrlResolver">An alternative url resolver for each given page's ContentReference</param>
        public static IEnumerable<LinkItem> ConvertToLinkItems(IEnumerable<ContentReference> pageLinks, Func<ContentReference, string> alterUrlResolver = null)
        {
            if (pageLinks == null)
                return [];

            var pageLinksList = pageLinks.ToList();
            if (pageLinksList.Count == 0) 
                return [];
            
            var pages = contentLocator.GetPages<PublicContentPage>(pageLinksList.Where(c => !ContentReference.IsNullOrEmpty(c)));
            var items = new List<LinkItem>();

            items.AddRange(pages.Select(p => new LinkItem()
            {
                Text = !string.IsNullOrWhiteSpace(p.Heading) ? p.Heading : p.Name,
                Href = alterUrlResolver != null ? alterUrlResolver.Invoke(p.ContentLink) : urlResolver.GetUrl(p),
                Title = !string.IsNullOrWhiteSpace(p.Heading) ? p.Heading : p.Name,
            }).ToList());

            return items;
        }

        /// <summary>
        /// Converts a list of page to a collection of select items.
        /// </summary>
        /// <param name="pages">The pages.</param>
        /// <param name="needSorting">if set to <c>true</c> the collection will be sorted aphabetically on page name.</param>
        /// <returns></returns>
        public static IEnumerable<SelectListItem> ConvertToSelectItems(IEnumerable<SitePageData> pages, bool needSorting = false)
        {
            var items = pages.Select(p => new SelectListItem()
            {
                Text = p.GetPropertyValue("Heading") ?? p.GetPropertyValue("MarketName") ?? p.Name,
                Value = p.ContentLink.ID.ToString()
            });
            if (needSorting)
                items = items.OrderBy(t => t.Text);

            return items.ToList();
        }

        /// <summary>
        /// Return list of ListName from a list of ContentReference of pages
        /// </summary>
        /// <param name="pageLinks">The pages' ContentReferences</param>
        public static IEnumerable<string> ConvertToListName(IEnumerable<ContentReference> pageLinks)
        {
            if (pageLinks == null || !pageLinks.Any())
                return Enumerable.Empty<string>();

            var pages = contentLocator.GetPages<PublicContentPage>(pageLinks);
            var items = new List<string>();

            items.AddRange(pages.Select(p => p.Name).ToList());

            return items;
        }

        /// <summary>
        /// Gets the breadcrumb links of a specified public content page.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns></returns>
        public static IEnumerable<CrumbLinkModel> GetBreadcrumbLinks(PublicContentPage currentPage)
        {
            var currentCrumbTitle = StringHelpers.GetBreadcrumbTitle(currentPage);
            var breadcrumbLinks = new List<CrumbLinkModel>
            {
                new CrumbLinkModel
                {
                    Title = currentCrumbTitle,
                    Text = currentCrumbTitle
                }
            };

            SitePageData page = currentPage;
            PublicContentPage publicPage;
            var placeHolderType = typeof(IPlaceholder);

            while (page != null && page.ParentLink != ContentReference.StartPage && page.ParentLink != ContentReference.RootPage)
            {
                if (!ContentLoader.TryGet(page.ParentLink, out page))
                    continue;

                var pgType = page.GetOriginalType();
                var isPublicPage = page is PublicContentPage && !(pgType.IsSubclassOf(placeHolderType) || placeHolderType.IsAssignableFrom(pgType));
                if (isPublicPage)
                {
                    publicPage = (PublicContentPage)page;
                    var itemCrumbTitle = StringHelpers.GetBreadcrumbTitle(publicPage);
                    breadcrumbLinks.Add(new CrumbLinkModel
                    {
                        Title = itemCrumbTitle,
                        Text = itemCrumbTitle,
                        TargetContent = publicPage.ContentLink,
                    });
                }
            }

            publicPage = ContentLoader.Get<PublicContentPage>(ContentReference.StartPage);
            breadcrumbLinks.Add(new CrumbLinkModel
            {
                Text = LocalizationService.GetString("/mainnavigation/home"),
                TargetContent = publicPage.ContentLink,
                Title = publicPage.Name
            });
            breadcrumbLinks.Reverse();

            return breadcrumbLinks;
        }
    }
}