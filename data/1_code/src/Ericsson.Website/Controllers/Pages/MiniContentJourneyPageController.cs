using EPiServer;
using EPiServer.Core;
using EPiServer.Forms.Controllers;
using EPiServer.Globalization;
using EPiServer.Web.Routing;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Website.Controllers.Pages
{
    public class MiniContentJourneyPageController : PublicPageControllerBase<MiniContentJourneyPage>
    {
        private readonly IContentLoader _contentLoader;
        private readonly ContentLocator _contentLocator;
        private readonly PageViewContextFactory _contextFactory;
        private readonly ISettingRepository _settingRepository;
        private readonly IFindHelper _findHelper;
        private readonly IGlobalizationService _globalizationService;

        public MiniContentJourneyPageController(IContentLoader contentLoader, ContentLocator contentLocator, PageViewContextFactory contextFactory, ISettingRepository settingRepository, IFindHelper findHelper, IGlobalizationService globalizationService)
        {
            _contentLoader = contentLoader;
            _contentLocator = contentLocator;
            _contextFactory = contextFactory;
            _settingRepository = settingRepository;
            _findHelper = findHelper;
            _globalizationService = globalizationService;
        }

        [CacheControlFilter]
        public ActionResult Index(MiniContentJourneyPage currentPage)
        {
            var model = new MiniContentJourneyPageModel(currentPage);
            var miniContentCards =
                currentPage.Contents
                    ?.Where(m => !ContentReference.IsNullOrEmpty(m.Content))
                    .ToList();
            if (miniContentCards?.Any() != true)
            {
                return View("Index", model);
            }
            // Generate the left navigation links
            var cards = new List<MiniContentJourneyCardModel>();
            foreach (var miniContentCard in miniContentCards)
            {
                // Retrieve target content type.
                var type = 0;
                if (!_contentLoader.TryGetPublishedContent<IContent>(miniContentCard.Content, out var targetContent) || targetContent.IsDeleted)
                {
                    continue;
                }

                if (targetContent is VideoPage || targetContent is VideoBlock)
                {
                    type = 2;
                }
                else if (targetContent is PdfFile)
                    type = 1;

                var originalAnchorLink = miniContentCard.AnchorLink;
                var anchorLink = string.IsNullOrWhiteSpace(originalAnchorLink)
                    ? string.Empty
                    : originalAnchorLink.StartsWith("#")
                        ? originalAnchorLink
                        : $"#{originalAnchorLink}";

                var card = new MiniContentJourneyCardModel
                {
                    Heading = miniContentCard.Heading,
                    TargetContent = miniContentCard.Content,
                    Url = $"{UrlResolver.Current.GetUrl(currentPage.ContentLink)}?content={miniContentCard.Content?.ID}",
                    AnchorLink = anchorLink,
                    Type = type,
                    Page = miniContentCard.Page ?? 0
                };

                cards.Add(card);
            }
            model.Cards = cards;

            // Locate the current content card.
            var targetContentQuery = Request.Query["content"].ToString();
            var contentId = 0;
            if (!string.IsNullOrWhiteSpace(targetContentQuery))
            {
                if (!int.TryParse(targetContentQuery, out contentId))
                {
                    // If content query string is not an integer, throw not found result.
                    return NotFound($"Content with ID: {targetContentQuery} not found in the journey page.");
                }
            }

            // Set current content card & next card model.
            if (contentId != 0)
            {
                var currentContentIndex = cards.FindIndex(m => m.TargetContent.ID == contentId);
                if (currentContentIndex > -1)
                {
                    model.CurrentCard = cards[currentContentIndex];
                    if (currentContentIndex < cards.Count - 1)
                    {
                        model.NextCard = cards[currentContentIndex + 1];
                    }
                }
            }
            else
            {
                model.CurrentCard = cards.FirstOrDefault();
                if (cards.Count > 1)
                    model.NextCard = cards[1];
            }

            // If could not locate the current content base on content ID query string, throw not found result
            if (model.CurrentCard == null)
                return NotFound($"Content with ID: {contentId} not found in the journey page.");

            // Generate the view model for current content the page is displaying
            IContent destinationContent;
            if (_contentLoader.TryGetPublishedContent(model.CurrentCard.TargetContent,
                    new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster(currentPage.Language)), out destinationContent))
            {
                model.CurrentContent = destinationContent;
                if (destinationContent is PublicContentPage publicContentPage)
                {
                    model.CurrentContentViewModel = CreateTargetPageViewModel(publicContentPage);
                    // If current page being displayed has EPi Forms, load the required client resources scripts
                    if (publicContentPage.HasForm)
                    {
                        var controller = new FormContainerBlockController();
                        controller.RegisterScriptResources(null);
                        controller.RegisterCssResources();
                    }
                }
            }

            return View("Index", model);
        }

        public IPageViewModel<PublicContentPage> CreateTargetPageViewModel(PublicContentPage targetPage)
        {
            // Creating the target content page's view model base on page type.
            IPageViewModel<PublicContentPage> model = null;
            switch (targetPage)
            {

                case BlogPostPage blogPostPage:
                    {
                        model = new BlogPostPageModel(blogPostPage);

                        ((BlogPostPageModel)model).Contributors = blogPostPage.ContributorTags != null && blogPostPage.ContributorTags.Any() ?
                            _contentLocator.GetPages<ContributorPage>(blogPostPage.ContributorTags).Select(p => new ContributorPageModel(p))
                            : Enumerable.Empty<ContributorPageModel>();

                        var blogStartPage = _contentLocator.GetNearestAncestorPage<BlogStartPage>(blogPostPage);

                        ((BlogPostPageModel)model).FooterModel = ViewModelHelpers.RetrieveBlogFooter(blogStartPage);
                        ((BlogPostPageModel)model).RelatedSection = ViewModelHelpers.GetRelatedContentsModel(blogPostPage, 3, blogStartPage?.ContentLink);
                        break;
                    }
                case ProductPage productPage:
                    {
                        model = new ProductPageModel(productPage);

                        //Get first level child pages
                        var children = contentRepository.GetChildren<ProductPage>(productPage.ContentLink).ToList();

                        //get all descendents of first level child pages above
                        if (children.Any())
                        {
                            ((ProductPageModel)model).SubProducts = new List<ProductPageModel>();
                            ((ProductPageModel)model).SubProducts.AddRange(children.Select(c => new ProductPageModel(c)
                            {
                                SubProducts = ViewModelHelpers.GetAllProductDescendents(c)
                            }));
                        }

                        break;
                    }
                case GenericListPage genericListPage:
                    model = GenerateGenericListPageModel(genericListPage);
                    break;
                case PodcastPage podcastPage:
                    // model = new PodcastPageModel(podcastPage);
                    model = new PodcastPageModel(podcastPage)
                    {
                        Attendees = podcastPage.ContributorTags != null && podcastPage.ContributorTags.Any()
                            ? podcastPage.ContributorTags.ToPodcastAttendeeList()
                            : new List<PodcastAttendeeDataModel>(),

                        RelatedSection = ViewModelHelpers.GetRelatedContentsModel(podcastPage, 3,
                            null, podcastPage.GetType().BaseType?.BaseType)
                    };
                    break;
                case NewsItemBasePage itemBasePage:
                    model = GetPageViewModelWithRelatedContent(itemBasePage);
                    break;
                default:
                    model = DefaultPageController.CreateModel(targetPage) as IPageViewModel<PublicContentPage>;
                    break;
            }

            // Creating layout for the view model (header, menu, footer ...)
            if (model != null)
            {
                ApplyTargetContentLayoutModel(model);
                model.MetaData = _contextFactory.CreateMetaDataModel(targetPage, ControllerContext.HttpContext);
            }

            return model;
        }

        private IPageViewModel<PublicContentPage> GetPageViewModelWithRelatedContent(NewsItemBasePage page)
        {
            IDefaultViewModelCreator controller = page is PressReleasePage ? new PressReleasePageController() : new NewsItemPageController();
            if (controller is IBrightEdgeCreator brightEdgeCreator)
            {
                var context = new DefaultHttpContext(HttpContext.Features);
                context.Request.Path = new PathString(page.GetFriendlyUrl());
                brightEdgeCreator.PopulateViewBag(page, HttpContext);
            }
            return controller.CreateDefaultModel(page);
        }


        /// <summary>
        /// Applies the target content layout model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public void ApplyTargetContentLayoutModel(IPageViewModel<PublicContentPage> viewModel)
        {
            var layoutModel = viewModel.Layout ?? _contextFactory.CreateLayoutModel(viewModel.CurrentPage.ContentLink, ControllerContext.HttpContext);
            UpdateTargetContentLayoutModel(layoutModel, viewModel.CurrentPage);
            viewModel.Layout = layoutModel;
        }

        /// <summary>
        /// Updates the target content layout model so that wwe can display hero, header, menu, etc.
        /// </summary>
        /// <param name="layoutModel">The layout model.</param>
        /// <param name="targetContentPage">The target content page.</param>
        public void UpdateTargetContentLayoutModel(LayoutModel layoutModel, PublicContentPage targetContentPage)
        {
            layoutModel.SearchPageUrl = urlResolver.GetUrl(SettingRepository.SiteSettings?.SearchPage);
            layoutModel.UseTemporaryTopNavigation = SettingRepository.SiteSettings?.UseTemporaryTopNavigation ?? false;

            // Remove spaces for each hashtag
            layoutModel.HashTags = targetContentPage.DisplayHashTags();
            layoutModel.BreadcrumbLinks = ViewModelHelpers.GetBreadcrumbLinks(targetContentPage);

            layoutModel.ContentTypeTag = targetContentPage.GetValidContentTypeText();

            layoutModel.ContentTags = new LinkItemsModel()
            {
                Heading = LocalizationService.GetString("/tagged/categories"),
                Items = ViewModelHelpers.ConvertToLinkItems(targetContentPage.ContentTags)
            };

            layoutModel.HeroSection = GetHeroSection(targetContentPage);

            layoutModel.FooterSection = GetFooterSection();

            if (targetContentPage.ShowLeftMenu)
            {
                layoutModel.LeftNavigation = MenuHelpers.GetLeftMenuModel(targetContentPage, ContentReference.StartPage);
            }
            else
            {
                var languageVersions = MenuHelpers.GetLanguageVersions(targetContentPage);

                layoutModel.LeftNavigation = new LeftMenuModel
                {
                    OtherLanguages = languageVersions
                };
            }

            // Populate the mega menu
            layoutModel.MegaMenu = MenuHelpers.GetMegaMenu(targetContentPage);
        }

        private GenericListPageModel GenerateGenericListPageModel(GenericListPage genericListPage)
        {
            var model = new GenericListPageModel(genericListPage);

            // NOTE: require the Tag containers settings
            var settingsPage = _settingRepository.SiteSettings;
            if (settingsPage != null)
            {
                var categories = ContentReference.IsNullOrEmpty(settingsPage.CategoryTagContainer) ? Enumerable.Empty<SelectListItem>()
                    : ViewModelHelpers.ConvertToSelectItems(_contentLocator.GetDescendentPages<TagPage>(settingsPage.CategoryTagContainer, ContentLanguage.PreferredCulture, true), true);

                model.Categories = categories;

                var allMarkets = _findHelper.GetAllMarkets();

                var locs = ViewModelHelpers.ConvertToSelectItems(allMarkets);

                model.Locations = locs;

                if (!ContentReference.IsNullOrEmpty(settingsPage.GlobalMarketTagPage))
                    model.GlobalMarketId = settingsPage.GlobalMarketTagPage.ID;
            }

            // Render all result on to the page during first load to support search engine indexing
            // Get the parameters for listing filter.
            var query = Request.Query[Global.ListingQueryStrings.Query].ToString();
            var categoryString = Request.Query[Global.ListingQueryStrings.Cats].ToString();
            var fromDateString = Request.Query[Global.ListingQueryStrings.FromDate].ToString();
            var toDateString = Request.Query[Global.ListingQueryStrings.ToDate].ToString();
            var locationString = Request.Query[Global.ListingQueryStrings.Locs].ToString();
            var pageNumString = Request.Query[Global.ListingQueryStrings.PageNum].ToString();

            // Parse the parameters to the required types
            var pageNum = 1;
            if (!string.IsNullOrWhiteSpace(pageNumString))
                int.TryParse(pageNumString, out pageNum);

            var categoryTagIds = categoryString.ParseIdList().Where(i => i > 0).ToList();
            var locationTagIds = locationString.ParseIdList().Where(i => i > 0).ToList();

            // If query has no location then use the globalMarket & userSelectedMarket
            if (!locationTagIds.Any())
            {
                // Retrieve the user selected market & add to location filter
                var userSelectedMarket = _globalizationService.GetUserMarketId(HttpContext);
                locationTagIds = _globalizationService.ParseWebApiUserMarketParameter(userSelectedMarket);
            }

            var fromDateParam = StringHelpers.ParseDateTime(fromDateString, Global.DateTimeFormats.DateFilterFormat);
            var toDateParam = StringHelpers.ParseDateTime(toDateString, Global.DateTimeFormats.DateFilterFormat);

            // Correct the range of From Date & To Date (From Date must be exactly the beginning of the day & To Date must be 1 second before the start of new day)
            fromDateParam = fromDateParam?.Date;
            toDateParam = toDateParam?.AddDays(1).Date;

            // Execute Find Query to get the result set.
            var findResult = _findHelper.GetGenericPagesExtend(-1, genericListPage.ContentTypeTags?.Select(t => t.ID).ToList(), genericListPage.ContentInternalTags?.Select(t => t.ID).ToList(), categoryTagIds, locationTagIds, null,
                query, genericListPage.Language, genericListPage.EnablePodcastRss, Global.PageSizes.GenericListingPageSize, pageNum, fromDateParam, toDateParam);

            model.InitialList = findResult.ToApiModel(x => ModelConversionHelper.ConvertPublicContentPageForWebApi(x));
            ViewData["IsTagOrGenericPage"] = true;

            return model;
        }
    }
}