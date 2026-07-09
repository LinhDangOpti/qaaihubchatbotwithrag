using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers
{
    [Authorize]
    [Route("restrictedportal")]
    public class RestrictedPortalController : Controller
    {
        [HttpGet]
        [Route("")]
        public IActionResult Index(string returnUrl)
        {
            return LocalRedirectPermanent(returnUrl);
        }
    }
}
