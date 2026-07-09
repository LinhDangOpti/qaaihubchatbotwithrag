using EPiServer.Core;
using EPiServer.Globalization;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.WebApi.Models.GenericList;
using Ericsson.Website.Extensions;
using Ericsson.Website.Helpers;
using Ericsson.Website.WebAPI.Services.GenericList;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using Ericsson.Core;
using Ericsson.Core.Services.Rss;

namespace Ericsson.Website.Controllers.Pages
{
    public class GenericListPageController : PublicPageControllerBase<GenericListPage>
    {
        private readonly ISettingRepository _settingRepository;
        private readonly ContentLocator _contentLocator;
        private readonly IMarketTagPageRepository _marketTagPageRepository;
        private readonly IGenericListingService _genericListingService;
        private readonly IGenericRssService _genericRssService;

        public GenericListPageController(ISettingRepository settingRepository,
            ContentLocator contentLocator,
            IGenericListingService genericListingService,
            IMarketTagPageRepository marketTagPageRepository,
            IGenericRssService genericRssService
            )
        {
            _settingRepository = settingRepository;
            _contentLocator = contentLocator;
            _genericListingService = genericListingService;
            _marketTagPageRepository = marketTagPageRepository;
            _genericRssService = genericRssService;
        }

        [CacheControlFilter]
        public ActionResult Index(GenericListPage currentPage, [FromQuery] GenericListingRequest genericListingRequest)
        {
            var model = new GenericListPageModel(currentPage);

            // NOTE: require the Tag containers settings
            var settingsPage = _settingRepository.SiteSettings;
            if (settingsPage != null)
            {
                var categories = ContentReference.IsNullOrEmpty(settingsPage.CategoryTagContainer)
                    ? Enumerable.Empty<SelectListItem>()
                    : ViewModelHelpers.ConvertToSelectItems(
                        _contentLocator.GetDescendentPages<TagPage>(settingsPage.CategoryTagContainer,
                            ContentLanguage.PreferredCulture, true), true);

                model.Categories = categories;

                var allMarkets = _marketTagPageRepository.GetAllMarketsOfCurrentSite();
                var locs = ViewModelHelpers.ConvertToSelectItems(allMarkets);

                model.Locations = locs;

                if (!ContentReference.IsNullOrEmpty(settingsPage.GlobalMarketTagPage))
                    model.GlobalMarketId = settingsPage.GlobalMarketTagPage.ID;
            }

            // Render all result on to the page during first load to support search engine indexing

            var listWithPagingModel = _genericListingService.BuildApiModel(genericListingRequest, currentPage);
            model.InitialList = listWithPagingModel;

            var uri = new Uri(HttpContext.Request.GetEncodedUrl());

            var tplPrevNextLink = UrlHelpers.GetPrevNextMetaLink(uri, listWithPagingModel.PageNum,
                listWithPagingModel.PageSize, listWithPagingModel.Total, Global.ListingQueryStrings.PageNum,
                currentPage.ParametersToKeep);

            if (tplPrevNextLink != null)
                ViewData["PrevNextLink"] = tplPrevNextLink;

            ViewData["IsTagOrGenericPage"] = true;
            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        /// <summary>
        /// Get the Rss feed content of the generic list page.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="genericListingRequest"></param>
        /// <returns></returns>
        [CacheControlFilter]
        public ActionResult Feed(GenericListPage currentPage, [FromQuery] GenericListingRequest genericListingRequest)
        {
            var findResult = _genericListingService.SearchData(genericListingRequest, currentPage);

            if (!currentPage.EnablePodcastRss)
            {
                var feed = _genericRssService.CreateSyndicationFeed(currentPage, findResult,
                    new Uri(Request.GetDisplayUrl()), genericListingRequest.PageNum);
                return new Atom10ActionResult(feed);
            }
            else
            {
                var feed = _genericRssService.CreateSyndicationPodcastRssFeed(currentPage, findResult,
                    new Uri(Request.GetDisplayUrl()), genericListingRequest.PageNum);
                return new Rss20ActionResult(feed);
            }
        }
    }
}