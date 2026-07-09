using Ericsson.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.ServerCacheControl.Backend.Controllers
{
    [Route(MainRoute)]
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    public class ServerCacheControlController : Controller
    {
        public const string MainRoute = "server-cache-control";

        [Route("")]
        public IActionResult Index()
        {
            return View("~/Plugins/ServerCacheControl/Views/Index.cshtml");
        }
    }
}