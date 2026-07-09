using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Reports.ContentMailOwner;

[Authorize(Roles = "Administrators")]
[Route("content-mail-owner-report")]
public class ContentMailOwnerReportController : Controller
{

    [Route("")]
    public IActionResult Index()
    {
        return View("~/Reports/ContentMailOwner/Index.cshtml");
    }
}