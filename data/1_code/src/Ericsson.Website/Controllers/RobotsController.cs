using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers;

public class RobotsController : Controller
{
    [Route("robots.txt")]
    [HttpGet]
    public ActionResult RenderRobotsTxt()
    {
        const string robotsContent = "User-agent: *\nDisallow: /";

        return Content(robotsContent, "text/plain", Encoding.UTF8);
    }
}