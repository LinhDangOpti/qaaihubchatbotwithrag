using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.BusinessPortal;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.WebApi.Graph;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Ericsson.Website.Controllers.Pages
{
    [Authorize(Policy = ClaimConstants.HasEBizAccess)]
    public class DashboardPageController : PublicPageControllerBase<DashboardPage>
    {
        public ViewResult Index(DashboardPage currentPage)
        {
            var model = new PageViewModel<DashboardPage>(currentPage);

            ViewBag.Title = "Business Portal Dashboard";
            if (User.Identity != null && User != null && User.Identity.IsAuthenticated)
            {
                ViewBag.LoggedUsername = User?.Identity.Name;
                ViewBag.DisplayName = ControllerContext.HttpContext.User.GetDisplayName();
            }

            return View("~/Views/BusinessPortal/Dashboard.cshtml", model);
        }
    }
}