using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Search;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    public class EventMainPageController : PublicPageControllerBase<EventMainPage>
    {
        private readonly IFindHelper _findHelper;

        public EventMainPageController(IFindHelper findHelper)
        {
            _findHelper = findHelper;
        }

        [CacheControlFilter]
        public ActionResult Index(EventMainPage currentPage)
        {
            var model = new EventMainPageModel(currentPage);

            if (contentRepository.TryGet(currentPage.LargeTeaser, out PublicContentPage featuredEvent))
            {
                model.FeaturedEvent = featuredEvent;
            }
            else
            {
                var globalSiteSettings = ServiceLocator.Current.GetInstance<ISettingRepository>().GetGlobalSiteSettings();
                var emptySortData = new AscendingSortedSet<int>(new List<int>());
                var latestEventSearchResult = _findHelper.GetUpcomingEvents(ContentLanguage.PreferredCulture, emptySortData,
                    new AscendingSortedSet<int>(new List<int>
                    {
                        globalSiteSettings.GlobalMarketTagPage.ID
                    }), emptySortData, DateTime.UtcNow, 1);
                model.FeaturedEvent = latestEventSearchResult.Items.FirstOrDefault();
            }

            ViewBag.FeaturedEventTitle = currentPage.FeaturedEventTitle;

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}