using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    public class StartPageController : PublicPageControllerBase<StartPage>
    {
        [CacheControlFilter]
        public ActionResult Index(StartPage currentPage)
        {
            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", PageViewModel.Create(currentPage));
        }
    }
}