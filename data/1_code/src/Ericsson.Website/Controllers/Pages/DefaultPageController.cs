using Advanced.CMS.ExternalReviews;
using EPiBootstrapArea;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Framework.Localization;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web.Routing.Matching;
using Ericsson.Configuration;
using Ericsson.Configuration.Search;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.GstSearch;
using IXFSDK;
using IXFSDK.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.WebApi.Models.Kaltura;
using Newtonsoft.Json;

namespace Ericsson.Website.Controllers.Pages
{
    /// <summary>
    /// Concrete controller that handles all page types that don't have their own specific controllers.
    /// </summary>
    /// <remarks>
    /// Note that as the view file name is hard coded it won't work with DisplayModes (ie Index.mobile.cshtml).
    /// For page types requiring such views add specific controllers for them. Alternatively the Index action 
    /// could be modified to set ControllerContext.RouteData.Values["controller"] to type name of the currentPage
    /// argument. That may however have side effects.
    /// </remarks>
    [TemplateDescriptor(Inherited = true)]
    public class DefaultPageController : PublicPageControllerBase<PublicContentPage>
    {
        [CacheControlFilter]
        public ViewResult Index(SitePageData currentPage)
        {
            var model = CreateModel(currentPage);
            return View($"{TemplateCoordinator.PagesFolder}{currentPage.GetOriginalType().Name}.cshtml", model);
        }

        /// <summary>
        /// Creates a PageViewModel where the type parameter is the type of the page.
        /// </summary>
        /// <remarks>
        /// Used to create models of a specific type without the calling method having to know that type.
        /// </remarks>
        public static IPageViewModel<SitePageData> CreateModel(SitePageData page)
        {
            var type = typeof(PageViewModel<>).MakeGenericType(page.GetOriginalType());
            return Activator.CreateInstance(type, page) as IPageViewModel<SitePageData>;
        }
    }

    [UserMarketActionFilter]
    public abstract class PublicPageControllerBase<T> : PageControllerBase<T>, IModifyLayout, IDefaultViewModelCreator
        where T : PublicContentPage
    {
        protected readonly LocalizationService LocalizationService = ServiceLocator.Current.GetInstance<LocalizationService>();
        protected readonly ISettingRepository SettingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
        private readonly GstSection _gstSection = ServiceLocator.Current.GetService<GstSection>();
        private readonly IWebsiteCache _websiteCache = ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();

        public virtual IPageViewModel<PublicContentPage> CreateDefaultModel(PublicContentPage currentPage)
        {
            if (currentPage is T tContentPage)
            {
                return CreateModel(tContentPage);
            }

            return DefaultPageController.CreateModel(currentPage) as IPageViewModel<PublicContentPage>;
        }

        public virtual IPageViewModel<T> CreateModel(T currentPage)
        {
            return DefaultPageController.CreateModel(currentPage) as IPageViewModel<T>;
        }

        public override void ModifyLayout(LayoutModel layoutModel, PublicContentPage currentPage)
        {
            layoutModel.SearchPageUrl = urlResolver.GetUrl(SettingRepository.SiteSettings?.SearchPage);

            layoutModel.UseTemporaryTopNavigation = SettingRepository.SiteSettings?.UseTemporaryTopNavigation ?? false;

            // Remove spaces for each hashtag
            layoutModel.HashTags = currentPage.DisplayHashTags();
            layoutModel.BreadcrumbLinks = ViewModelHelpers.GetBreadcrumbLinks(currentPage);

            layoutModel.ContentTypeTag = currentPage.GetValidContentTypeText();

            layoutModel.ContentTags = new LinkItemsModel()
            {
                Heading = LocalizationService.GetString("/tagged/categories"),
                Items = ViewModelHelpers.ConvertToLinkItems(currentPage.ContentTags)
            };

            layoutModel.HeroSection = GetHeroSection(currentPage);

            layoutModel.FooterSection = GetFooterSection();

            if (currentPage.ShowLeftMenu)
            {
                layoutModel.LeftNavigation = MenuHelpers.GetLeftMenuModel(currentPage, ContentReference.StartPage);
            }
            else
            {
                var languageVersions = MenuHelpers.GetLanguageVersions(currentPage);

                layoutModel.LeftNavigation = new LeftMenuModel
                {
                    OtherLanguages = languageVersions
                };
            }

            //Get popup
            layoutModel.Popup = GetPopup(currentPage);

            // Populate the mega menu
            layoutModel.MegaMenu = MenuHelpers.GetMegaMenu(currentPage);

            var searchPage = SettingRepository.SiteSettings?.SearchPage != null
                ? contentRepository.Get<DefaultSearchPage>(SettingRepository.SiteSettings.SearchPage)
                : null;
            if (_gstSection.UseAutocomplete &&
                searchPage != null && string.Equals(searchPage.SearchProvider, typeof(GstSearchProvider).FullName))
                layoutModel.MegaMenu.SearchIsGst = true;

            var aiWatermarkIcon = SettingRepository.SiteSettings!.QBankWatermarkIcon;
            layoutModel.AiWatermarkUrl =
                aiWatermarkIcon.IsNullOrEmpty() ? string.Empty : aiWatermarkIcon.GetFriendlyUrl();
        }

        public FooterModel GetFooterSection()
        {
            var settingPage = SettingRepository.SiteSettings;
            if (settingPage != null)
            {
                return new FooterModel
                {
                    FirstColumnTitle = settingPage.FooterColumn1Heading,
                    FirstColumnLinks = settingPage.FooterColumn1Links,
                    SecondColumnTitle = settingPage.FooterColumn2Heading,
                    SecondColumnLinks = settingPage.FooterColumn2Links,
                    ThirdColumnTitle = settingPage.FooterColumn3Heading,
                    ThirdColumnLinks = settingPage.FooterColumn3Links,
                    FourthColumnTitle = settingPage.FooterColumn4Heading,
                    FourthColumnLinks = settingPage.FooterColumn4Links,
                    FacebookLink = SocialMediaHelper.GetSocialMediaLinkItem(settingPage.FacebookFooterLink, SocialType.Facebook),
                    LinkedinLink = SocialMediaHelper.GetSocialMediaLinkItem(settingPage.LinkedinFooterLink, SocialType.LinkedIn),
                    TwitterLink = SocialMediaHelper.GetSocialMediaLinkItem(settingPage.TwitterFooterLink, SocialType.Twitter),

                    BottomText = settingPage.FooterBottomText
                };
            }

            return new FooterModel();
        }

        /// <summary>
        /// Return a HeroSectionModel from personalized Hero block
        /// </summary>
        protected HeroSectionModel GetHeroSection(PublicContentPage currentPage)
        {
            var heroModel = new HeroSectionModel();
            var pageHasHero = currentPage as IHasHeroSection;

            if (pageHasHero != null && pageHasHero.HeroSection != null)
            {
                var externalReviewState = ServiceLocator.Current.GetInstance<ExternalReviewState>();
                var filteredIds = externalReviewState.IsInExternalReviewContext ?
                    pageHasHero.HeroSection.ExternalReviewFilteredItems().Select(i => i.ContentLink)
                    : pageHasHero.HeroSection.FilteredItems.Select(i => i.ContentLink);

                // sorted out just only one "Hero block"
                var result = contentRepository
                    .GetItems(filteredIds, new LoaderOptions().Add<LoaderOption>(LanguageLoaderOption.FallbackWithMaster()))
                    .FirstOrDefault(i => i is IHeroSectionItem);

                if (result != null)
                {
                    var orgType = result.GetOriginalType();

                    // C# 'is' operator cannot be used here because Big Hero Block now inherits from small hero block
                    if (orgType == typeof(SmallHeroBlock))
                    {
                        heroModel = GetSmallHeroSection((SmallHeroBlock)result);
                    }
                    else if (orgType == typeof(BigHeroBlock))
                    {
                        heroModel = GetBigHeroSection((BigHeroBlock)result);
                    }
                    else if (orgType == typeof(SimpleHeroBlock))
                    {
                        heroModel = GetSimpleHeroSection((SimpleHeroBlock)result, currentPage);
                    }
                    else if (orgType == typeof(CarouselHeroBlock))
                    {
                        heroModel = GetCarouselHeroSection(result);
                    }
                    else if ( result is IHeroSectionItemSelfRender)
                    {
                        var contentAreaItem =
                            pageHasHero.HeroSection.FilteredItems.First(s =>
                                s.ContentLink.ID == result.ContentLink.ID);
                        heroModel = new ContentAreaHeroSectionModel()
                        {
                            Content = new ContentArea()
                            {
                                Items = {contentAreaItem}
                            }
                        };
                    }
                }
            }
            else if (currentPage is IUseHeroBlock)
            {
                var pageUseHro = currentPage as IUseHeroBlock;
                var blockData = pageUseHro.Hero;

                if (blockData == null && !ContentReference.IsNullOrEmpty(pageUseHro.HeroLink))
                    contentRepository.TryGet(pageUseHro.HeroLink, out blockData);

                heroModel = GetSmallHeroSection(blockData);
            }

            return heroModel;
        }

        private static HeroSectionModel GetCarouselHeroSection(IContent result)
        {
            HeroSectionModel heroModel;
            ContentArea contentArea = new ContentArea();
            contentArea.Items.Add(new ContentAreaItem { ContentLink = result.ContentLink });
            heroModel = new ContentAreaHeroSectionModel
            {
                Content = contentArea,
            };
            return heroModel;
        }
        
        private static HeroSectionModel GetSelfRenderModel(IContent content)
        {
            var contentArea = new ContentArea();
            contentArea.Items.Add(new ContentAreaItem { ContentLink = content.ContentLink });
            HeroSectionModel heroModel = new ContentAreaHeroSectionModel
            {
                Content = contentArea
            };
            return heroModel;
        }

        private HeroSectionModel GetSmallHeroSection(SmallHeroBlock smallHeroBlock)
        {
            var heroSection = new HeroSectionModel();

            if (smallHeroBlock != null)
            {
                heroSection.Title = smallHeroBlock.Heading;
                heroSection.Preamble = smallHeroBlock.Preamble;
                heroSection.BackgroundImageLink = smallHeroBlock.BackgroundImage;
                heroSection.AltText = smallHeroBlock.AltText;
                heroSection.ButtonLink = smallHeroBlock.ButtonLink;
                heroSection.ButtonText = smallHeroBlock.ButtonText;
                heroSection.UseHeroH1 = smallHeroBlock.UseHeroH1;
                heroSection.BlockType = typeof(SmallHeroBlock);
                heroSection.Theme = smallHeroBlock.Theme;
            }

            return heroSection;
        }

        private HeroSectionModel GetBigHeroSection(BigHeroBlock bigHeroBlock)
        {
            var heroSection = new HeroSectionModel();

            if (bigHeroBlock != null)
            {
                heroSection.Title = bigHeroBlock.Heading;
                heroSection.Preamble = bigHeroBlock.Preamble;
                heroSection.BackgroundImageLink = bigHeroBlock.BackgroundImage;
                heroSection.AltText = bigHeroBlock.AltText;
                heroSection.ButtonLink = bigHeroBlock.ButtonLink;
                heroSection.ButtonText = bigHeroBlock.ButtonText;
                heroSection.UseHeroH1 = bigHeroBlock.UseHeroH1;
                heroSection.BlockType = typeof(BigHeroBlock);
                var videoEntry = StringHelpers.Fallback(bigHeroBlock.QBankKalturaId, bigHeroBlock.VideoEntry);
                heroSection.VideoManifestUrl = ViewModelHelpers.GetKalturaManifestUrl(entryId: videoEntry);
                heroSection.KalturaVideoId = videoEntry;
                heroSection.BigHeroStyle = bigHeroBlock.Style;
                heroSection.Theme = bigHeroBlock.Theme;
                heroSection.KalturaMediaData = string.IsNullOrEmpty(bigHeroBlock.KalturaMediaInformation) 
                    ? null 
                    : JsonConvert.DeserializeObject<KalturaMediaEntry>(bigHeroBlock.KalturaMediaInformation);
            }

            return heroSection;
        }

        private HeroSectionModel GetSimpleHeroSection(SimpleHeroBlock simpleHeroBlock, PublicContentPage currentPage)
        {
            var heroSection = new HeroSectionModel();

            if (simpleHeroBlock == null)
                return heroSection;

            var linkItems = new List<LinkItem>();
            if (simpleHeroBlock.EnableQuickLinks)
            {
                linkItems = MenuHelpers.GetSimilarLinks(currentPage, ContentLanguage.PreferredCulture).ToList();
            }

            heroSection.Title = simpleHeroBlock.Heading;
            heroSection.BackgroundImageLink = simpleHeroBlock.BackgroundImage;
            heroSection.AltText = simpleHeroBlock.AltText;
            heroSection.UseHeroH1 = simpleHeroBlock.UseHeroH1; 
            heroSection.BlockType = typeof(SimpleHeroBlock);
            heroSection.EnableQuickLinks = simpleHeroBlock.EnableQuickLinks;
            heroSection.LinkItems = linkItems;
            heroSection.Theme = simpleHeroBlock.Theme;

            return heroSection;
        }

        private PopupBlock GetPopup(PublicContentPage currentPage)
        {
            var cacheKey =
                $"PublicPageControllerBase.GetPopup_currentPageId:{currentPage.ContentLink.ID}_language:{currentPage.Language.Name}";

            if (_websiteCache.Get(cacheKey) is PopupBlock cacheData)
                return cacheData;

            PopupBlock result = null;

            if (currentPage is StorytellingPage storytellingPage)
            {
                if (storytellingPage.ContentArea1 is { FilteredItems: not null } && storytellingPage.ContentArea1.FilteredItems.Any())
                {
                    foreach (var item in storytellingPage.ContentArea1.FilteredItems)
                    {
                        if(result != null) break;

                        if (!contentRepository.TryGet<OneColumnContainerBlock>(item.ContentLink, out var rowBlock)) continue;

                        if (rowBlock.MainContent is not { FilteredItems: not null } || !rowBlock.MainContent.FilteredItems.Any()) continue;

                        var popupBlocks = rowBlock.MainContent.FilteredItems
                            .Select(contentRef => contentRepository.TryGet<IContent>(contentRef.ContentLink, out var content) ? content : null)
                            .OfType<PopupBlock>()
                            .ToList();

                        if (popupBlocks.Any())
                        {
                            result = popupBlocks.FirstOrDefault();
                        }
                    }
                }
            }
            else
            {
                var popupInCurrentPage = currentPage.GetBlocks<PopupBlock>();

                //Find popup block in current page
                if (popupInCurrentPage != null && popupInCurrentPage.Any())
                {
                    result = popupInCurrentPage.First();
                }
                // If current page does not have any popup, lookup in ancestors
                else
                {
                    var blocks = currentPage.GetBlocksFromAncestors<PopupBlock>()
                        .Where(i => i.ShowOnSubPages)
                        .ToList();

                    if (blocks.Any())
                        result = blocks.First();
                }
            }
            

            // Insert result to the cache with default policy (expired on new content publish).
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

            return result;
        }
    }

    /// <summary>
    /// Get related content from Bright Edge
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class RelatedContentControllerBase<T> : PublicPageControllerBase<T>, IBrightEdgeCreator where T : PublicContentPage
    {
        private readonly GeneralConfiguration _generalConfiguration = ServiceLocator.Current.GetService<GeneralConfiguration>();

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var routedPage = HttpContext.Features.Get<IContentRouteFeature>()?.RoutedContentData?.Content as PublicContentPage;

            PopulateViewBag(routedPage, HttpContext);
            base.OnActionExecuting(filterContext);
        }

        public void PopulateViewBag(PublicContentPage routedPage, HttpContext context)
        {
            if (routedPage.GetRelatedContentSource() != null &&
                routedPage.GetRelatedContentSource() == RelatedContentSource.BrightEdge)
            {
                var ixf_sdk_client = GetBrightEdgeViewData(routedPage, context);
                if (ixf_sdk_client != null)
                {
                    ViewData[Global.BrightEdgeViewData] = ixf_sdk_client;
                }
            }
        }

        public IXFSDKClient GetBrightEdgeViewData(PublicContentPage page, HttpContext context)
        {
            var relatedContentAreas = SettingRepository.SiteSettings.BrightEdgeRelatedContentAreas;

            //Bright Edge support EN only, so just apply to English version of content
            if (page.Language.Name.Equals(Global.SiteMasterLanguage) &&
                !string.IsNullOrEmpty(relatedContentAreas) &&
                relatedContentAreas.Contains(typeof(T).Name))
            {
                IXFConfiguration ixf_config = new IXFSDKConfiguration();
                ixf_config.SetProperty(IXFConfigKeys.ACCOUNT_ID, _generalConfiguration.BrightEdgeAccountId);
                ixf_config.SetProperty(IXFConfigKeys.CHARSET, "UTF-8");
                //SET PAGE_ALIAS_URL to include protocol, domain, page name and query string
                ixf_config.SetProperty(IXFConfigKeys.PAGE_ALIAS_URL, context.Request.Scheme + "://" + context.Request.Host + context.Request.Path + context.Request.QueryString);
                ixf_config.SetProperty(IXFConfigKeys.API_ENDPOINT, "https://ixfd1-api.bc0a.com");

                // Enable canonical host if not production environment
                if (!string.Equals(_generalConfiguration.Environment, "Production", StringComparison.OrdinalIgnoreCase))
                {
                    ixf_config.SetProperty(IXFConfigKeys.CANONICAL_HOST, "www.ericsson.com");
                    ixf_config.SetProperty(IXFConfigKeys.CANONICAL_PROTOCOL_CONFIG, "https");
                }

                /*
                If url parameters are used in the site in a way that affects page content, add 
                those content-related URL parameter names to the following whitelist.  Separate
                each parameter name with a pipe (|) character.
                */
                ixf_config.SetProperty(IXFConfigKeys.WHITELIST_PARAMETER_LIST, "ixf");

                IXFSDKClient ixf_sdk_client;
                ixf_sdk_client = new IXFSDKClient(ixf_config, context);


                return ixf_sdk_client;
            }

            return null;

        }
    }

    public interface IBrightEdgeCreator
    {
        void PopulateViewBag(PublicContentPage routedPage, HttpContext context);
    }

    public interface IDefaultViewModelCreator
    {
        public IPageViewModel<PublicContentPage> CreateDefaultModel(PublicContentPage currentPage);
    }
}