using System;
using EPiServer.Core;
using EPiServer.Globalization;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.WebApi.Models.BlogListing;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebAPI.Services.BlogListing;
using Microsoft.AspNetCore.Mvc;
using System.ServiceModel.Syndication;
using System.Threading.Tasks;
using Ericsson.Core;
using Ericsson.Core.Services.Rss;
using Microsoft.AspNetCore.Http.Extensions;

namespace Ericsson.Website.Controllers.Pages
{
    public class BlogStartPageController : PublicPageControllerBase<BlogStartPage>
    {
        private readonly ISettingRepository _settingRepository;
        private readonly ContentLocator _contentLocator;
        private readonly IBlogListingService _blogListingService;
        private readonly IMarketTagPageRepository _marketTagPageRepository;
        private readonly IBlogRssService _blogRssService;

        public BlogStartPageController(ISettingRepository settingRepository, ContentLocator contentLocator,
            IBlogListingService blogListingService, IMarketTagPageRepository marketTagPageRepository,
            IBlogRssService blogRssService)
        {
            _settingRepository = settingRepository;
            _contentLocator = contentLocator;
            _blogListingService = blogListingService;
            _marketTagPageRepository = marketTagPageRepository;
            _blogRssService = blogRssService;
        }

        [CacheControlFilter]
        public async Task<ActionResult> Index(BlogStartPage currentPage,
            [FromQuery] BlogListingRequest blogListingRequest)
        {
            var model = new BlogStartPageModel(currentPage);

            // NOTE: require the Tag containers settings
            var settingsPage = _settingRepository.SiteSettings;
            if (settingsPage != null)
            {
                var contributors =
                    await _blogListingService.GetOrSetAllContributors(settingsPage.ContributorTagContainer,
                        ContentLanguage.PreferredCulture.Name);
                var categories = ContentReference.IsNullOrEmpty(settingsPage.CategoryTagContainer)
                    ? []
                    : ViewModelHelpers.ConvertToSelectItems(
                        _contentLocator.GetDescendentPages<TagPage>(settingsPage.CategoryTagContainer,
                            ContentLanguage.PreferredCulture, true), true);

                var allMarkets = _marketTagPageRepository.GetAllMarketsOfCurrentSite();

                var locs = ViewModelHelpers.ConvertToSelectItems(allMarkets);

                model.Categories = categories;
                model.Locations = locs;
                model.AllContributors = contributors;

                if (!ContentReference.IsNullOrEmpty(settingsPage.GlobalMarketTagPage))
                    model.GlobalMarketId = settingsPage.GlobalMarketTagPage.ID;

                if (!ContentReference.IsNullOrEmpty(settingsPage.BlogTag))
                    model.BlogPostTagId = settingsPage.BlogTag.ID;
            }

            var listWithPagingModel = _blogListingService.BuildApiModel(blogListingRequest);
            model.InitialList = listWithPagingModel;

            var uri = new Uri(HttpContext.Request.GetEncodedUrl());

            var tplPrevNextLink = UrlHelpers.GetPrevNextMetaLink(uri, listWithPagingModel.PageNum,
                listWithPagingModel.PageSize, listWithPagingModel.Total, Global.ListingQueryStrings.Page,
                currentPage.ParametersToKeep);

            if (tplPrevNextLink != null)
                ViewData["PrevNextLink"] = tplPrevNextLink;

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        /// <summary>
        /// Get the Rss feed content of the current blog start page.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="blogListingRequest"></param>
        /// <returns></returns>
        [CacheControlFilter]
        public ActionResult Feed(BlogStartPage currentPage, [FromQuery] BlogListingRequest blogListingRequest)
        {
            // Execute Find Query to get the result set.
            var findResult = _blogListingService.GetBlogPosts(blogListingRequest);

            SyndicationFeed feed = _blogRssService.CreateSyndicationFeed(currentPage, findResult, Request.GetUri(),
                blogListingRequest.PageNum);

            return new Atom10ActionResult(feed);
        }
    }
}