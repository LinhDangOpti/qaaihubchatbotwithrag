#nullable enable
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using IXFSDK;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Find.Helpers.Text;
using EPiServer.Forms.Helpers.Internal;
using Ericsson.Core.Models.Blocks;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Helpers
{
    /// <summary>
    /// This class contains helper methods to support conversion from EPiServer content types to simple Web API model types.
    /// </summary>
    public class ModelConversionHelper
    {
        private static ContentLocator ContentLocator => ServiceLocator.Current.GetInstance<ContentLocator>();
        private static IContentLoader ContentLoader => ServiceLocator.Current.GetInstance<IContentLoader>();
        private static IUrlResolver UrlResolver => ServiceLocator.Current.GetInstance<IUrlResolver>();
        private static ISettingRepository SettingRepository => ServiceLocator.Current.GetInstance<ISettingRepository>();
        private static IWebsiteCache WebsiteCache => ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();
        private static IContentRepository ContentRepository => ServiceLocator.Current.GetInstance<IContentRepository>();
        private static PageViewContextFactory ContextFactory => ServiceLocator.Current.GetInstance<PageViewContextFactory>();
        private static IMarketplaceBadgeService BadgeService => ServiceLocator.Current.GetInstance<IMarketplaceBadgeService>();
        private static IWebsiteLogger Logger => ServiceLocator.Current.GetInstance<IWebsiteLogger>();

        public static PublicContentModel ConvertPublicContentModel(PublicContentPage publicContentPage, bool showWatermarkIcon = false)
        {
            if (publicContentPage is BlogPostPage blogPostPage)
                return ConvertAuthorRelatedPageForWebApi(blogPostPage, showWatermarkIcon: showWatermarkIcon);

            if (publicContentPage is ListablePage listablePage)
                return ConvertListablePageForWebApi(listablePage, showWatermarkIcon: showWatermarkIcon);

            return ApplyBasePublicContentPageApiConversion(publicContentPage, showWatermarkIcon: showWatermarkIcon);
        }

        public static PublicContentModel ConvertPublicContentPageForWebApi(PublicContentPage publicContentPage, bool showPreamble = true, string imageType = "")
        {
            PublicContentModel publicContentModel;

            // If page is Listable page (has list heading ...) => use Listable page conversion method.
            if (publicContentPage is ListablePage listablePage)
            {
                publicContentModel = ConvertListablePageForWebApi(listablePage, showPreamble, imageType);
            }
            else
            {
                publicContentModel = new PublicContentModel(ApplyBasePublicContentPageApiConversion(publicContentPage, imageType));
                if (!showPreamble)
                {
                    publicContentModel.Preamble = string.Empty;
                }
            }

            publicContentModel.Content = publicContentPage;
            return publicContentModel;
        }

        public static PublicContentModel ConvertPublicContentPageForPublicApi(PublicContentPage publicContentPage)
        {
            PublicContentModel publicContentModel = new PublicContentModel(ConvertPublicContentModel(publicContentPage));
            publicContentModel.Content = publicContentPage;
            publicContentModel.Url = BuildAbsoluteUrl(publicContentModel.Url);

            //build absolute url for image markup
            if (!(publicContentPage is ProductPage))
            {
                // Get page's image markup
                ExtendedImageReference imageRef = publicContentPage.GetListingImageWithFallback();
                publicContentModel.ListImageMarkup = GetResponsiveImageMarkup(imageRef);
            }

            //build absolute url for category link
            if (publicContentModel.ListCategory != null && publicContentModel.ListCategory.Any())
            {
                foreach (var category in publicContentModel.ListCategory)
                {
                    category.Url = BuildAbsoluteUrl(category.Url);
                }
            }

            //build absolute url for contributor link
            if (publicContentModel.ListContributor != null && publicContentModel.ListContributor.Any())
            {
                foreach (var contributor in publicContentModel.ListContributor)
                {
                    contributor.Url = BuildAbsoluteUrl(contributor.Url);
                }
            }

            //build absolute url for other language version link
            if (publicContentModel.OtherLanguages != null && publicContentModel.OtherLanguages.Any())
            {
                List<Tuple<string, string>> tmpLanguageList = new List<Tuple<string, string>>();

                foreach (var language in publicContentModel.OtherLanguages)
                {
                    tmpLanguageList.Add(new Tuple<string, string>(language.Item1, BuildAbsoluteUrl(language.Item2)));
                }

                publicContentModel.OtherLanguages = tmpLanguageList;
            }

            return publicContentModel;
        }

        /// <summary>
        /// Converts the author related page to web API model type.
        /// </summary>
        /// <param name="authorRelatedPage">The page has Contributor property.</param>
        /// <param name="showWatermarkIcon"></param>
        /// <returns></returns>
        public static BlogPostModel ConvertAuthorRelatedPageForWebApi(AuthorRelatedPage authorRelatedPage, bool showWatermarkIcon = false)
        {
            var cacheKey = $"ApiAuthorRelatedPageModelCache_Id:{authorRelatedPage?.ContentLink?.ID}_Language:{((ILocalizable)authorRelatedPage)?.Language}_showWatermarkIcon:{showWatermarkIcon}";
            cacheKey = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>().BuildCacheKey(cacheKey);
            if (WebsiteCache.Get(cacheKey) is BlogPostModel model)
            {
                return model;
            }

            // Apply base properties conversion for properties inherited from Public content page & Listable page.
            var publicContentModel = ApplyBasePublicContentPageApiConversion(authorRelatedPage, showWatermarkIcon: showWatermarkIcon);
            model = new BlogPostModel(publicContentModel);

            // Get list of author pages.
            if (authorRelatedPage?.ContributorTags != null)
            {
                var authorList = ContentLocator.GetPages<ContributorPage>(authorRelatedPage.ContributorTags);

                // Set the author string.
                if (model != null)
                {
                    model.Author = string.Join(Global.WebApiConstants.TagJoin, authorList.Select(t => t.Name));

                    model.ListContributor = new List<TagModel>();

                    foreach (ContributorPage author in authorList)
                    {
                        model.ListContributor.Add(new TagModel
                        {
                            Id = author.ContentLink.ID,
                            Language = author.Language?.Name,
                            Name = !string.IsNullOrWhiteSpace(author.Heading) ? author.Heading : author.Name,
                            Url = UrlResolver.GetUrl(author.ContentLink, author.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default })
                        });
                    }
                }
            }

            // Set AutomaticReadTimeEstimate
            if (authorRelatedPage is BlogPostPage blogPost)
                model.AutomaticReadTimeEstimate = blogPost.AutomaticReadTimeEstimate;

            // Insert the content's API model into the cache.
            WebsiteCache.Insert(cacheKey, model, WebsiteCache.GetCacheEvictionPolicy());

            return model;
        }

        public static ListablePageModel ConvertListablePageForWebApi(ListablePage listablePage, bool showPreamble = true, string imageType = "", bool showWatermarkIcon = false)
        {
            // Apply base properties conversion for properties inherited from Public content page & Listable page.
            var publicContetModel = ApplyBasePublicContentPageApiConversion(listablePage, imageType, showWatermarkIcon: showWatermarkIcon);
            var model = new ListablePageModel(publicContetModel)
            {
                CanShowPreamble = showPreamble
            };

            if (!showPreamble)
                model.Preamble = string.Empty;

            return model;
        }

        /// <summary>
        /// Applies the base public content page conversion to Web API model type.
        /// Warning: if developer need to modify the object returned from this method, they need to create a clone to prevent modification to the cached object.
        /// </summary>
        /// <param name="contentPage">The content page.</param>
        /// <returns></returns>
        private static PublicContentModel ApplyBasePublicContentPageApiConversion(PublicContentPage contentPage, string imageType = "", bool showWatermarkIcon = false)
        {
            if (contentPage == null)
                return null;

            // Attempt to retrieve the public content model from cache.
            var cacheKey = $"ApiPublicContentModelCache_Id:{contentPage?.ContentLink?.ToString()}_Language:{((ILocalizable)contentPage).Language}_ShowWatermarkIcon:{showWatermarkIcon}";
            if (!string.IsNullOrEmpty(imageType))
            {
                cacheKey += $"_ImageType:{imageType}";
            }
            cacheKey = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>().BuildCacheKey(cacheKey);
            if (WebsiteCache.Get(cacheKey) is PublicContentModel cachedContentModel)
            {
                var returnModel = new PublicContentModel(cachedContentModel);
                return returnModel;
            }

            // Construct cache entry dependency list
            var cacheDependentContents = new List<ContentReference>
            {
                contentPage.ContentLink
            };

            // Add the page's ancestors into cache entry dependency list
            var ancestors = ContentLoader.GetAncestors(contentPage.ContentLink);
            cacheDependentContents.AddRange(ancestors.Select(t => t.ContentLink));

            var contentModel = new PublicContentModel
            {
                Id = contentPage.ContentLink.ID,
                Language = contentPage.Language?.Name,
                Preamble = !string.IsNullOrEmpty(contentPage.Preamble) ? contentPage.Preamble : contentPage.MetaDescription,
            };

            // Handle news item page, press release page & article page. These page types has preambleHtml property.
            if (contentPage is NewsItemBasePage newsItemBasePage)
            {
                contentModel.Preamble = newsItemBasePage.PreambleHtml is { IsEmpty: false } 
                    ? newsItemBasePage.PreambleHtml.ToString() 
                    : string.Empty;
            }

            contentModel.Headline = contentPage.GetPageListingHeading();
            contentModel.MetaDescription = contentPage.MetaDescription;

            contentModel.PublishedDate =
                contentPage.StartPublish ?? DateTime.MinValue;

            if (contentPage.HashTags != null)
                contentModel.HashTags = string.Join(Global.WebApiConstants.TagJoin, contentPage.HashTags);
            contentModel.PublishedDateString =
                contentModel.PublishedDate.ToString(Global.DateTimeFormats.DateOnlyFormat);

            // If content page is event page, the published date string is the start date of the event
            if (contentPage is EventPage eventPage && eventPage.ConvertedEventStartTime != DateTime.MinValue)
            {
                contentModel.PublishedDateString =
                    eventPage.ConvertedEventStartTime.ToString(Global.DateTimeFormats.DateOnlyFormat);
            }

            // Get the content type tag
            if (contentPage.TryGetValidTagPage(out var contentTypeTag))
            {
                contentModel.ContentTag = contentTypeTag.Name;
                contentModel.ContentTagId = contentTypeTag.ContentLink.ID;

                cacheDependentContents.Add(contentPage.ContentTypeTag);
            }

            // If the page is press release, we have to populate press release content tag
            if (contentPage is PressReleasePage pressReleasePage &&
                string.Equals(pressReleasePage.IsRegulatory, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                contentModel.PressReleaseContentTag = Global.PressReleaseTypes.RegulatoryRelease;
                contentModel.IsPressRelease = true;
            }
            else if (contentTypeTag?.ContentLink.ID == SettingRepository.SiteSettings.PressReleaseTag.ID)
            {
                contentModel.PressReleaseContentTag = Global.PressReleaseTypes.GeneralPressRelease;
                contentModel.IsPressRelease = true;
                cacheDependentContents.Add(SettingRepository.SiteSettings.PressReleaseTag);
            }

            if (contentPage is PodcastPage podcastPage)
            {
                var seriesTag = ContentLocator.GetContentData<TagPage>(podcastPage.SeriesTag);

                contentModel.PodcastSeriesName = seriesTag == null ? "" : (!string.IsNullOrWhiteSpace(seriesTag.Heading) ? seriesTag.Heading : seriesTag.Name);
                contentModel.PodcastEpisode =
                    $"{LocalizationService.Current.GetString("/Podcast/episode")} {podcastPage.EpisodeNumber:D2}";
            }

            // Get list of TagPage.
            if (contentPage.ContentTags != null)
            {
                var catList = ContentLocator.GetPages<TagPage>(contentPage.ContentTags);
                contentModel.Categories = string.Join(Global.WebApiConstants.TagJoin, catList.Select(t => t.Name));
                cacheDependentContents.AddRange(contentPage.ContentTags);
            }

            if (contentPage.InternalTags != null)
            {
                var internalTagList = ContentLocator.GetPages<TagPage>(contentPage.InternalTags);
                contentModel.InternalTags = string.Join(Global.WebApiConstants.TagJoin, internalTagList.Select(t => t.Name));
                cacheDependentContents.AddRange(contentPage.InternalTags);
            }

            contentModel.ContentTypeName = contentPage.GetOriginalType().Name;
            contentModel.Url = UrlResolver.GetUrl(contentPage.ContentLink, contentPage.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default });

            //Get list of categories
            contentModel.ListCategory = new List<TagModel>();
            if (contentPage.ContentTags != null)
            {
                var categoryList = ContentLocator.GetPages<TagPage>(contentPage.ContentTags);

                foreach (var cat in categoryList)
                {
                    contentModel.ListCategory.Add(new TagModel
                    {
                        Name = !string.IsNullOrWhiteSpace(cat.Heading) ? cat.Heading : cat.Name,
                        Url = UrlResolver.GetUrl(cat.ContentLink, cat.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default })
                    });
                }
            }

            //Get list of hash tags
            var tags = new List<TagModel>();
            if (contentPage.HashTags != null)
            {
                var searchPageUrl = UrlResolver.GetUrl(SettingRepository.SiteSettings?.SearchPage, null, new UrlResolverArguments { ContextMode = ContextMode.Default });

                tags.AddRange(contentPage.HashTags.Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.Replace(" ", "")).Select(t =>
                    new TagModel
                    {
                        Name = $"#{t}",
                        Url = $"{searchPageUrl}?q={t}"
                    }));
                cacheDependentContents.Add(SettingRepository.SiteSettings?.SearchPage);
            }
            contentModel.ListHashTag = tags;

            // Lookup other languages of this page
            contentModel.OtherLanguages = MenuHelpers.GetLanguageVersions(contentPage)
                .Where(t => !t.Item3).Select(t => new Tuple<string, string>(t.Item1, t.Item2)).ToList();

            contentModel.AvailableInOtherLanguages = contentModel.OtherLanguages.Any();

            var productPage = contentPage as ProductPage;
            var productImage = productPage?.Image;

            if (!string.IsNullOrEmpty(productImage))
            {
                contentModel.ListImageMarkup = ResponsiveImageHelpers.GetHtmlMarkupProductPage(productImage, productPage.ImageAlt);
                contentModel.ImageAltText = productPage.ImageAlt;
            }
            else
            {
                // Get page's image markup
                ExtendedImageReference imageRef = contentPage.GetListingImageWithFallback();
                contentModel.ListImageMarkup = GetResponsiveImageMarkup(imageRef, imageType: imageType, showWatermarkIcon: showWatermarkIcon);
                contentModel.ImageAltText = imageRef?.AltText;
            }

            //Get market that page is visible to
            contentModel.VisibleToMarket = ContentRepository.GetMetaLocation(SettingRepository, contentPage);

            // All of these cache entries depend on the site settings page
            cacheDependentContents.Add(SettingRepository.SiteSettings?.ContentLink);

            // Insert the content's API model into the cache.
            if (contentPage != null)
                WebsiteCache.Insert(cacheKey, contentModel, WebsiteCache.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));

            return contentModel;

        }

        /// <summary>
        /// Convert an event page to a model for Web API transfer.
        /// </summary>
        public static EventModel ConvertEventPageForWebApi(EventPage? eventPage)
        {
            if (eventPage == null)
                return new EventModel();

            var cacheKey = $"ApiEventPageModelCache_Id:{eventPage.ContentLink.ID}_Language:{((ILocalizable)eventPage).Language}";
            cacheKey = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>().BuildCacheKey(cacheKey);
            if (WebsiteCache.Get(cacheKey) is EventModel model)
            {
                return model;
            }

            // Apply base properties conversion for properties inherited from Public content page & Listable page.
            var publicContentModel = ApplyBasePublicContentPageApiConversion(eventPage);
            model = new EventModel(publicContentModel)
            {
                Name = eventPage.GetPageListingHeading(),
                Preamble = eventPage.Preamble,
                StartTimeString = eventPage.ConvertedEventStartTime.ToString(Global.DateTimeFormats.DateTimeFormat),
                Location = eventPage.EventLocation,
                IsWebinar = eventPage.IsWebinar,
                WebinarText = LocalizationService.Current.GetString("/eventpage/webinar", "Webinar"),
                ContentId = eventPage.ContentLink.ID,
                DownloadCalendarUrl = eventPage.IsFutureEvent()
                    ? $"{Global.DownloadEventCalendarUrl}/{eventPage.ContentLink.ID}"
                    : null,
                DownloadCalendarButtonText = LocalizationService.Current.GetString("/eventpage/addtocalendar"),
                ContentTypeTagName = eventPage.TryGetValidTagPage(out var tagPage) ? tagPage.Name : string.Empty
            };

            // Insert the content's API model into the cache.
            WebsiteCache.Insert(cacheKey, model, WebsiteCache.GetCacheEvictionPolicy());

            return model;
        }

        public static MarketplaceProductModel ConvertMarketplaceProductPageForWebApi(MarketplaceProductPage marketplaceProductPage)
        {
            if (marketplaceProductPage == null)
                return null;

            // Attempt to retrieve the public content model from cache.
            var cacheKey = $"ApiMarketplaceProductModelCache_Id:{marketplaceProductPage?.ContentLink?.ID}_Language:{((ILocalizable)marketplaceProductPage).Language}";
            cacheKey = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>().BuildCacheKey(cacheKey);
            if (WebsiteCache.Get(cacheKey) is MarketplaceProductModel cachedContentModel)
            {
                var returnModel = new MarketplaceProductModel(cachedContentModel);
                return returnModel;
            }

            // Construct cache entry dependency list
            var cacheDependentContents = new List<ContentReference>
            {
                marketplaceProductPage.ContentLink
            };

            var productModel = new MarketplaceProductModel
            {
                ProductName = marketplaceProductPage.ProductName,
                ProductId = marketplaceProductPage.ProductId,
                Description = marketplaceProductPage.Description == null ? "" : marketplaceProductPage.Description.ToString(),
                QuoteEmail = marketplaceProductPage.QuoteEmail,
                ProductUrl = UrlResolver.GetUrl(marketplaceProductPage.ContentLink, marketplaceProductPage.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default }),
                Badges = BadgeService.GetBadgesByIds(marketplaceProductPage.BadgeIds),
                PurchaseUrl = marketplaceProductPage.GetPurchasePageUrl(),
                PurchaseButtonText = SettingRepository.SiteSettings != null && !string.IsNullOrEmpty(SettingRepository.SiteSettings.MarketplacePurchaseButtonText) ?
                    SettingRepository.SiteSettings.MarketplacePurchaseButtonText :
                    LocalizationService.Current.GetString("/marketplaceproductpage/requestquote")
            };

            var productImage = marketplaceProductPage.Thumbnail?.ToString();

            if (!string.IsNullOrEmpty(productImage))
            {
                productModel.Media = ResponsiveImageHelpers.GetHtmlMarkup(productImage, marketplaceProductPage.ProductId, marketplaceProductPage.ProductName);
            }
            else if (SettingRepository.SiteSettings != null &&
                    !ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.ListingImageFallback) &&
                    !ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.MarketplaceProductImageFallback))
            {
                // Get page's image markup
                var listingImageFallback = SettingRepository.SiteSettings.ListingImageFallback;
                var marketplaceProductImageFallback = SettingRepository.SiteSettings.MarketplaceProductImageFallback;

                productModel.Media = GetResponsiveImageMarkup(new ExtendedImageReference(marketplaceProductImageFallback, string.Empty), listingImageFallback);
            }

            //Add "LTE Band Support" & "5G Band Support" features to additional information
            if (marketplaceProductPage.ProductFeatures != null)
            {
                if (marketplaceProductPage.ProductFeatures.Any(i =>
                        i.Name.Equals(MarketplaceProductSpecialFeatureConstant.LTEBandSupport)))
                {
                    var lteBandSupportFeatures = marketplaceProductPage.ProductFeatures
                        .Where(i => i.Name.Equals(MarketplaceProductSpecialFeatureConstant.LTEBandSupport))
                        .OrderBy(s => int.Parse(Regex.Match(s.Value, @"\d+").Value));

                    productModel.AdditionalInformation = $"<p>{string.Join(", ", lteBandSupportFeatures.Select(i => i.Value))}</p>";
                }

                if (marketplaceProductPage.ProductFeatures.Any(i =>
                        i.Name.Equals(MarketplaceProductSpecialFeatureConstant.FiveGBandSupport)))
                {
                    var fiveGBandSupportFeatures = marketplaceProductPage.ProductFeatures
                        .Where(i => i.Name.Equals(MarketplaceProductSpecialFeatureConstant.FiveGBandSupport))
                        .OrderBy(s => int.Parse(Regex.Match(s.Value, @"\d+").Value));

                    productModel.AdditionalInformation += $"<p>{string.Join(", ", fiveGBandSupportFeatures.Select(i => i.Value))}</p>";
                }
            }

            //Company info
            if (!string.IsNullOrEmpty(marketplaceProductPage.CompanyId))
            {
                var marketplaceSearchHelper = ServiceLocator.Current.GetInstance<IMarketplaceSearchHelper>();

                var companyPage = marketplaceSearchHelper.GetCompanyPageById(marketplaceProductPage.CompanyId);

                if (companyPage != null)
                {
                    cacheDependentContents.Add(companyPage.ContentLink);

                    productModel.CompanyName = companyPage.Title;
                    productModel.CompanyUrl = UrlResolver.GetUrl(companyPage);
                    if (string.IsNullOrEmpty(productModel.QuoteEmail) && !string.IsNullOrEmpty(companyPage.MainContactEmail))
                    {
                        productModel.QuoteEmail = companyPage.MainContactEmail;
                    }

                    string companyImgAltText = companyPage.Title + " logotype";
                    if (!string.IsNullOrEmpty(companyPage.Logo))
                    {
                        productModel.CompanyImage = ResponsiveImageHelpers.GetHtmlMarkup(companyPage.Logo, companyImgAltText, "", Global.ResponsiveImageTypes.CompanyLogoListPage);
                    }
                    else if (SettingRepository.SiteSettings != null &&
                             !ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.ListingImageFallback) &&
                             !ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.MarketplaceProductImageFallback))
                    {
                        // Get page's image markup
                        var listingImageFallback = SettingRepository.SiteSettings.ListingImageFallback;
                        var marketplaceCompanyImageFallback = SettingRepository.SiteSettings.MarketplaceCompanyImageFallback;

                        productModel.CompanyImage = GetResponsiveImageMarkup(new ExtendedImageReference(marketplaceCompanyImageFallback, companyImgAltText), listingImageFallback);
                    }
                }
            }

            // Insert the content's API model into the cache.
            if (marketplaceProductPage != null)
                WebsiteCache.Insert(cacheKey, productModel, WebsiteCache.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));

            return productModel;
        }

        public static string GetResponsiveImageMarkup(ExtendedImageReference imageLink, ContentReference fallbackImage = null, string fallbackImageAltText = "",
            bool returnSimpleFormat = false, bool returnAbsoluteUrl = false, string imageType = "", bool showWatermarkIcon = false)
        {
            ResponsiveImageData responsiveImageData = null;

            if (imageLink == null || ContentReference.IsNullOrEmpty(imageLink.ContentLink))
            {
                if (fallbackImage != null)
                {
                    responsiveImageData = fallbackImage.GetResponsiveImageData(Global.ResponsiveImageTypes.ListPage, null, null, fallbackImageAltText);
                }
            }
            else if (!string.IsNullOrEmpty(imageType))
            {
                responsiveImageData = imageLink.ContentLink.GetResponsiveImageData(imageType, null, null, imageLink.AltText, null, fallbackImage);
            }
            else
            {
                responsiveImageData = imageLink.ContentLink.GetResponsiveImageData(Global.ResponsiveImageTypes.ListPage, null, null, imageLink.AltText, null, fallbackImage);
            }

            if (responsiveImageData != null)
            {
                if (returnSimpleFormat)
                {
                    return returnAbsoluteUrl ? BuildAbsoluteUrl(responsiveImageData.Path) : responsiveImageData.Path;
                }

                if (returnAbsoluteUrl)
                {
                    responsiveImageData.Path = BuildAbsoluteUrl(responsiveImageData.Path);
                }

                return responsiveImageData.GetHtmlMarkup(false, showWatermarkIcon: showWatermarkIcon);
            }

            return string.Empty;
        }

        public static List<NavigationFeedModel> PopulateSubMenuItem(List<MenuItemModel> subItems, bool isThirdLevel)
        {
            List<NavigationFeedModel> data = null;

            if (subItems != null && subItems.Any())
            {
                data = new List<NavigationFeedModel>();

                int columnOrder = 1;

                foreach (var item in subItems)
                {
                    NavigationFeedModel itemFeedModel = new NavigationFeedModel
                    {
                        LinkText = item.Title,
                        LinkUrl = BuildAbsoluteUrl(MenuHelpers.GetMenuLink(item)),
                        ColumnNumber = isThirdLevel ? 0 : columnOrder,
                        SubItems = PopulateSubMenuItem(item.SubItems, true)
                    };

                    data.Add(itemFeedModel);

                    columnOrder++;
                }
            }

            return data;
        }


        public static LinkItemModel GetSocialLinkItemModel(string linkItemString, SocialType socialType)
        {
            return ConvertToLinkItemModel(SocialMediaHelper.GetSocialMediaLinkItem(linkItemString, socialType));
        }

        public static LinkItemModel ConvertToLinkItemModel(LinkItem linkItem)
        {
            if (linkItem == null)
                return null;

            var data = new LinkItemModel
            {
                Text = linkItem.Text,
                Link = BuildAbsoluteUrl(linkItem.Href)
            };

            return data;
        }

        public static List<PublicContentModel> ConvertToMenuFeaturedItemModel(List<ContentReference>? contentReferences)
        {
            if (contentReferences == null || contentReferences.Count == 0)
                return [];

            List<PublicContentModel> result = [];

            foreach (var contentReference in contentReferences)
            {
                PublicContentModel publicContentModel = null;
                
                var publicContent = ContentLoader.Get<IContent>(contentReference);

                if (publicContent != null)
                {
                    if (publicContent is PublicContentPage publicContentPage)
                    {
                        if (publicContent is ListablePage listablePage)
                        {
                            publicContentModel = ConvertListablePageForWebApi(listablePage, true, Global.ResponsiveImageTypes.Contributor);
                        }
                        else
                        {
                            publicContentModel = new PublicContentModel(ApplyBasePublicContentPageApiConversion(publicContentPage, Global.ResponsiveImageTypes.Contributor));
                        }
                    }
                    else if (publicContent is MenuFeaturedItemBlock featuredItemBlock)
                    {
                        publicContentModel = new PublicContentModel
                        {
                            Headline = featuredItemBlock.Heading,
                            Preamble = featuredItemBlock.Text,
                            Url = featuredItemBlock.Link.GetUrlString()
                        };
                        
                        if (!ContentReference.IsNullOrEmpty(featuredItemBlock.MainImage))
                        {
                            var extendedImageRef = new ExtendedImageReference(
                                featuredItemBlock.MainImage,
                                featuredItemBlock.AltText.Fallback(),
                                featuredItemBlock.Heading,
                                featuredItemBlock.Heading);
                            
                            publicContentModel.ListImageMarkup = GetResponsiveImageMarkup(extendedImageRef, imageType: Global.ResponsiveImageTypes.Contributor);
                        }
                    }
                }

                if (publicContentModel != null)
                {
                    result.Add(publicContentModel);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Build absolute url based on HttpContext.Request. If the input is a relative url, return it as is.
        /// </summary>
        /// <param name="urlString">A relative or absolute url.</param>
        /// <returns></returns>
        public static string? BuildAbsoluteUrl(string urlString)
        {
            return urlString.BuildAbsoluteUrl();
        }

        public static string GetControllerName<T>(T controller)
        {
            var controllerName = controller.GetType().Name;

            var index = controllerName.IndexOf("Controller");

            return index < 0
                ? controllerName
                : controllerName.Remove(index, "Controller".Length);
        }

        public static IList<PublicContentModel> ConvertBrightEdgeContent(object brightEdgeData)
        {
            if (brightEdgeData == null)
                return null;

            var ixf_sdk_client = brightEdgeData as IXFSDKClient;

            var jsonData = ixf_sdk_client.GetBodyString("body_1").StripBrightEdgeResponse();

            if (string.IsNullOrEmpty(jsonData))
                return null;

            BrightEdgeLink brightEdgeLink = null;
            IList<PublicContentModel> publicContentModels = null;

            try
            {
                brightEdgeLink = JsonConvert.DeserializeObject<BrightEdgeLink>(jsonData);
            }
            catch (Exception e)
            {
                Logger.Error(e, "Unable to convert Bright Edge's response to valid object");
            }

            if (brightEdgeLink is { Links: not null } && brightEdgeLink.Links.Any())
            {
                publicContentModels = new List<PublicContentModel>();
                ICdnSwitcher cdnSwitcher = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>();
                foreach (var link in brightEdgeLink.Links)
                {
                    try
                    {
                        Uri uri = new Uri(link.Url);

                        var cacheKey = $"ApiRelatedContentCache_brightEdge:{uri.AbsolutePath}";
                        cacheKey = cdnSwitcher.BuildCacheKey(cacheKey);
                        if (WebsiteCache.Get(cacheKey) is PublicContentModel model)
                        {
                            publicContentModels.Add(model);
                        }
                        else
                        {
                            IContent content = UrlResolver.Route(new UrlBuilder(uri.PathAndQuery));

                            if (content != null)
                            {
                                var publicContentPage = ContentLocator.GetContentData<PublicContentPage>(content.ContentLink);

                                var contentModel = ConvertPublicContentModelForBrightEdge(publicContentPage, link);

                                publicContentModels.Add(contentModel);

                                // Insert the content's API model into the cache.
                                WebsiteCache.Insert(cacheKey, contentModel, WebsiteCache.GetCacheEvictionPolicy());
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            //take only top 3 links
            if (publicContentModels?.Count > 3)
                publicContentModels = publicContentModels.Take(3).ToList();

            return publicContentModels;
        }

        /// <summary>
        /// For Bright Edge related content, fallback image will be a share image. If no share image available, 
        /// </summary>
        /// <param name="publicContentPage"></param>
        /// <param name="brightEdgeContentModel"></param>
        /// <returns></returns>
        public static PublicContentModel ConvertPublicContentModelForBrightEdge(PublicContentPage publicContentPage, BrightEdgeContentModel brightEdgeContentModel)
        {
            if (publicContentPage == null)
                return null;

            var publicContentModel = ConvertPublicContentModel(publicContentPage);

            // Attempt to retrieve the public content model from cache.
            var cacheKey = $"ApiPublicContentModelForBrightEdgeCache_Id:{publicContentPage?.ContentLink?.ToString()}_Language:{((ILocalizable)publicContentPage).Language}";
            cacheKey = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>().BuildCacheKey(cacheKey);
            if (WebsiteCache.Get(cacheKey) is PublicContentModel cachedContentModel)
            {
                var returnModel = new PublicContentModel(cachedContentModel);
                return returnModel;
            }

            // Construct cache entry dependency list
            var cacheDependentContents = new List<ContentReference>
            {
                publicContentPage.ContentLink
            };

            //set share image as a fallback image for bright edge content
            var productPage = publicContentPage as ProductPage;
            var productImage = productPage?.Image;

            if (!string.IsNullOrEmpty(productImage))
            {
                publicContentModel.ListImageMarkup = ResponsiveImageHelpers.GetHtmlMarkupProductPage(productImage, productPage.ImageAlt);
            }
            else
            {
                publicContentModel.ListImageMarkup = ContextFactory.GetOpenGraphImageUrl(publicContentPage, null, true);
            }

            //set bright edge heading as a title of the page
            if (!string.IsNullOrEmpty(brightEdgeContentModel.AnchorText))
            {
                publicContentModel.Headline = brightEdgeContentModel.AnchorText;
            }

            //set modified date as default
            publicContentModel.PublishedDate = publicContentPage.Changed;
            publicContentModel.PublishedDateString = publicContentModel.PublishedDate.ToString(Global.DateTimeFormats.DateOnlyFormat);

            //set published date instead of modified date
            var settingsPage = SettingRepository.SiteSettings;
            var contentTypesUsePublishedDateList =
                settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer == null || settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer.Count == 0
                    ? Enumerable.Empty<TagPage>()
                    : ContentLocator.GetPages<TagPage>(settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer);

            var currentContentType = ContentLocator.GetContentData<TagPage>(publicContentPage.ContentTypeTag);

            if (contentTypesUsePublishedDateList.Contains(currentContentType))
            {
                publicContentModel.PublishedDate = publicContentPage.StartPublish ?? DateTime.MinValue;

                publicContentModel.PublishedDateString =
                    publicContentModel.PublishedDate.ToString(Global.DateTimeFormats.DateOnlyFormat);
            }

            // All of these cache entries depend on the site settings page
            cacheDependentContents.Add(SettingRepository.SiteSettings?.ContentLink);

            // Insert the content's API model into the cache.
            WebsiteCache.Insert(cacheKey, publicContentPage, WebsiteCache.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));

            return publicContentModel;
        }

        public static ProductModel? ConvertProductPageForWebApi(ProductPage? productPage)
        {
            if (productPage == null)
                return null;

            // Attempt to retrieve the public content model from cache.
            var cacheKey = $"ApiProductModelCache_Id:{productPage.ContentLink?.ID}_Language:{((ILocalizable)productPage).Language}";
            cacheKey = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>().BuildCacheKey(cacheKey);
            if (WebsiteCache.Get(cacheKey) is ProductModel cachedContentModel)
            {
                var returnModel = new ProductModel(cachedContentModel);
                return returnModel;
            }

            // Construct cache entry dependency list
            var cacheDependentContents = new List<ContentReference>
            {
                productPage.ContentLink
            };

            var productModel = new ProductModel
            {
                ProductName = !string.IsNullOrEmpty(productPage.Heading) ? productPage.Heading : productPage.Title,
                Code = productPage.Code,
                Description = productPage.Description == null ? string.Empty : productPage.Description.ToString().StripHtml().Truncate(300, true),
                PageUrl = UrlResolver.GetUrl(productPage.ContentLink, productPage.Language.Name, new UrlResolverArguments { ContextMode = ContextMode.Default }),
            };

            var productImage = productPage.Image;

            if (!string.IsNullOrEmpty(productImage))
            {
                productModel.Media = ResponsiveImageHelpers.GetHtmlMarkup(productImage, productPage.ImageAlt, productPage.Heading);
            }
            else if (SettingRepository.SiteSettings != null &&
                    !ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.ListingImageFallback) &&
                    !ContentReference.IsNullOrEmpty(SettingRepository.SiteSettings.MarketplaceProductImageFallback))
            {
                // Get page's image markup
                var listingImageFallback = SettingRepository.SiteSettings.ListingImageFallback;
                var marketplaceProductImageFallback = SettingRepository.SiteSettings.MarketplaceProductImageFallback;

                productModel.Media = GetResponsiveImageMarkup(new ExtendedImageReference(marketplaceProductImageFallback, string.Empty), listingImageFallback);
            }

            if(productPage.RAppFilterCollection != null && productPage.RAppFilterCollection.Any())
            {
                productModel.RAppFilters = productPage.RAppFilterCollection.ToRAppFilterDictionary();
            }
            
            // Insert the content's API model into the cache.
            WebsiteCache.Insert(cacheKey, productModel, WebsiteCache.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));

            return productModel;
        }
        
        /// <summary>
        /// Set the date string metadata for Related Content. 
        /// <br></br>
        /// If a page type in Related Content has a content type tag which is on the list of content type use published
        /// date (site settings) => use published date as default. 
        /// <br></br>
        /// Otherwise use modified date
        /// </summary>
        /// <param name="contentModel"></param>
        /// <param name="contentPage"></param>
        /// <returns></returns>
        public static void SetPublishedDateStringForRelatedContent<T, V>(ListWithPagingModel<T> apiPageModel, PagedResultModel<V> resultModel)
            where T : PublicContentModel
            where V : PublicContentPage
        {
            if (apiPageModel == null || resultModel == null)
            {
                return;
            }

            if (apiPageModel.Data.Any() && resultModel.Items.Any())
            {
                var resultModelItemList = resultModel.Items.ToList();

                resultModelItemList.ForEach((item) =>
                {
                    // get the corresponding page model item from apiPageModel
                    var currentItemIndex = resultModelItemList.IndexOf(item);
                    var apiPageModelItem = apiPageModel.Data.ElementAtOrDefault(currentItemIndex);
                    if (apiPageModelItem == null) return;

                    // get the content type use published date container from site settings page
                    var settingsPage = SettingRepository.SiteSettings;
                    var contentTypesUsePublishedDateList =
                    settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer == null || settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer.Count == 0
                    ? Enumerable.Empty<PublicContentPage>() : ContentLocator.GetPages<PublicContentPage>(settingsPage.BrightEdgeContentTypeUsesPublishedDateContainer);

                    // get the current tagged content type
                    var currentContentType = ContentLocator.GetContentData<PublicContentPage>(item.ContentTypeTag);

                    // check if current tagged content type is in the list of content type use published date container
                    if (contentTypesUsePublishedDateList.Contains(currentContentType))
                    {
                        // if have, set published date string = published date
                        apiPageModelItem.PublishedDateString = DateTimeHelpers.GetDatePublishedWithSpecificDatetimeFormat(item, Global.DateTimeFormats.DateOnlyFormat);
                    }
                    else
                    {
                        // if not, set published date string = modified date
                        apiPageModelItem.PublishedDateString = DateTimeHelpers.GetDateModifiedWithSpecificDatetimeFormat(item, Global.DateTimeFormats.DateOnlyFormat);
                    }
                });
            }
        }
    }
}