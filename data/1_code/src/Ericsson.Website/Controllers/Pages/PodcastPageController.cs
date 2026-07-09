using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Controllers.Pages
{
    public class PodcastPageController : PublicPageControllerBase<PodcastPage>
    {
        private readonly ContentLocator _contentLocator;

        public PodcastPageController(ContentLocator contentLocator)
        {
            _contentLocator = contentLocator;
        }

        [CacheControlFilter]
        public ActionResult Index(PodcastPage currentPage)
        {
            var model = new PodcastPageModel(currentPage)
            {
                Attendees = currentPage.ContributorTags != null && currentPage.ContributorTags.Any()
                    ? currentPage.ContributorTags.ToPodcastAttendeeList()
                    : new List<PodcastAttendeeDataModel>(),

                RelatedSection = ViewModelHelpers.GetRelatedContentsModel(currentPage, 3,
                    null, currentPage.GetType().BaseType?.BaseType),

                Links = currentPage.Links.ToListItemModels()
            };


            if (currentPage.Guests != null && currentPage.Guests.Any())
            {
                model.Attendees.AddRange(currentPage.Guests.ToPodcastAttendeeList());
            }

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}