using EPiServer.Core;
using EPiServer.Globalization;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.WebApi.Models.LatestNews;
using Ericsson.Website.Extensions;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.Services.Rss;
using ILatestNewsService=Ericsson.Website.WebAPI.Services.LatestNews.ILatestNewsService;

namespace Ericsson.Website.Controllers.Pages
{
    public class LatestNewsPageController : PublicPageControllerBase<LatestNewsPage>
    {
        private readonly ISettingRepository _settingRepository;
        private readonly ContentLocator _contentLocator;
        private readonly ILatestNewsService _latestNewsService;
        private readonly IMarketTagPageRepository _marketTagPageRepository;
        private readonly IGlobalizationService _globalizationService;
        private readonly INewsRssService _newsRssService;

        public LatestNewsPageController(ISettingRepository settingRepository, ContentLocator contentLocator,
            ILatestNewsService latestNewsService, IGlobalizationService globalizationService,
            IMarketTagPageRepository marketTagPageRepository, INewsRssService newsRssService)
        {
            _settingRepository = settingRepository;
            _contentLocator = contentLocator;
            _latestNewsService = latestNewsService;
            _globalizationService = globalizationService;
            _marketTagPageRepository = marketTagPageRepository;
            _newsRssService = newsRssService;
        }

        [CacheControlFilter]
        public ActionResult Index(LatestNewsPage currentPage, [FromQuery] LatestNewsRequest requestData)
        {
            var model = new LatestNewsPageModel(currentPage);

            // NOTE: require the Tag containers settings
            var settingsPage = _settingRepository.SiteSettings;
            if (settingsPage != null)
            {
                var allMarkets = _marketTagPageRepository.GetAllMarketsOfCurrentSite();

                var locations = ViewModelHelpers.ConvertToSelectItems(allMarkets);

                var categories = ContentReference.IsNullOrEmpty(settingsPage.CategoryTagContainer)
                    ? Enumerable.Empty<SelectListItem>()
                    : ViewModelHelpers.ConvertToSelectItems(
                        _contentLocator.GetDescendentPages<TagPage>(settingsPage.CategoryTagContainer,
                            ContentLanguage.PreferredCulture, true), true);

                model.Locations = locations;
                model.Categories = categories;

                if (settingsPage.GlobalMarketTagPage != null &&
                    !ContentReference.IsNullOrEmpty(settingsPage.GlobalMarketTagPage))
                    model.GlobalMarketId = settingsPage.GlobalMarketTagPage.ID;
            }

            requestData.PageSize = Global.PageSizes.NewsListingPageSize;

            var listWithPagingModel = _latestNewsService.BuildApiModel(requestData, HttpContext, false);
            model.InitialList = listWithPagingModel;
            var uri = new Uri(HttpContext.Request.GetEncodedUrl());

            ViewData["PrevNextLink"] = UrlHelpers.GetPrevNextMetaLink(uri, listWithPagingModel.PageNum,
                listWithPagingModel.PageSize, listWithPagingModel.Total, Global.ListingQueryStrings.PageNum,
                currentPage.ParametersToKeep);

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        /// <summary>
        /// Get the Rss feed content of the current latest news page.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="requestData"></param>
        /// <returns></returns>
        [CacheControlFilter]
        public ActionResult Feed(LatestNewsPage currentPage, [FromQuery] LatestNewsRequest requestData)
        {
            requestData.PageSize = Global.PageSizes.NewsListingPageSize;
            // Execute Find Query to get the result set.
            var findResult = _latestNewsService.GetNewsPages(requestData, HttpContext);
            var feed = _newsRssService.CreateSyndicationFeed(currentPage, findResult, new Uri(Request.GetDisplayUrl()),
                requestData.PageNum);

            return new Atom10ActionResult(feed);
        }
    }
}