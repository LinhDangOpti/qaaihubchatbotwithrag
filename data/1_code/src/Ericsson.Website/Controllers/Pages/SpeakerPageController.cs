using Ericsson.Application.Contracts.SessionSpeaker;
using Ericsson.Application.Contracts.SessionSpeaker.Dtos;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Models.ViewModels.Pages.MwcPages;
using Ericsson.Core.Models.ViewModels.Pages.Speaker;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
namespace Ericsson.Website.Controllers.Pages
{
    public class  SpeakerPageController(ISessionSpeakerService sessionSpeakerService) : PublicPageControllerBase<SpeakerPage>
    {
        private const string CustomPageClassName = "speaker-page-container mwc-page-container";

        [CacheControlFilter]
        public async Task<IActionResult> Index(SpeakerPage currentPage)
        {
            var model = new SpeakerPageViewModel(currentPage)
            {
                TagNames = currentPage.GetCategoryTagNames(CultureInfo.CurrentUICulture, true),
            };
            
            model.PageHeroModel = new MwcPageHeroModel
            {
                EyebrowHeading = currentPage.EventName,
                Heading = currentPage.SpeakerName,
                Preamble = currentPage.Title,
                SubMenuArea = currentPage.SubMenuArea,
                BreadcrumbLinks = ViewModelHelpers.GetBreadcrumbLinks(currentPage),
                OtherLanguages = MenuHelpers.GetLanguageVersions(currentPage)
            };

            var speakers =  sessionSpeakerService.GetRelatedSpeakers(currentPage.ContentLink.ID, currentPage.ParentLink.ID);
            var sessions = await sessionSpeakerService.GetRelatedSessions(currentPage.ContentLink.ID);
            
            model.SessionModels = sessions.Select(sessionDto => new SessionViewModel(sessionDto)).ToList();
            model.SpeakerModels = speakers.Select(CreateSpeakerViewModel).ToList();

            // set custom page class name for styling purposes
            ViewBag.CustomPageClassName = CustomPageClassName;

            if (currentPage.ViewAllSessions != null)
            {
                model.ViewAllSessionsLink = currentPage.ViewAllSessions.GetFriendlyUrl();
            }
            if (currentPage.ViewAllSpeakers != null)
            {
                model.ViewAllSpeakersLink = currentPage.ViewAllSpeakers.GetFriendlyUrl();
            }
            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        private SpeakerViewModel CreateSpeakerViewModel(SpeakerDto speakerDto, int index)
        {
            return new SpeakerViewModel(speakerDto)
            {
                IsPartialView = true, //Set flag to indicate partial view rendering
                Index = index
            };
        }
    }
}