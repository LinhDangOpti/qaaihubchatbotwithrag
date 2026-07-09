using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Models.ViewModels.Pages.MwcPages;
using Microsoft.AspNetCore.Mvc;
namespace Ericsson.Website.Controllers.Pages
{
    public class EventTopicPageController : PublicPageControllerBase<EventTopicPage>
    {
        private const string CustomPageClassName = "event-topic-page-container mwc-page-container";
        public IActionResult Index(EventTopicPage currentPage)
        {
            var model = new EventTopicPageViewModel(currentPage);
            model.PageHeroModel = new MwcPageHeroModel
            {
                EyebrowHeading = currentPage.EyebrowHeading,
                Heading = currentPage.TopicHeading,
                Preamble = currentPage.Preamble,
                SubMenuArea = currentPage.SubMenuArea,
                BreadcrumbLinks = ViewModelHelpers.GetBreadcrumbLinks(currentPage),
                OtherLanguages = MenuHelpers.GetLanguageVersions(currentPage)
            };
            
            ViewBag.CustomPageClassName = CustomPageClassName;
            
            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}