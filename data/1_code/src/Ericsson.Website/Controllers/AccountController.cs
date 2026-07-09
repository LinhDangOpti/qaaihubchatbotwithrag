using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers
{
    [Route("Util")]
    public class UtilController : Controller
    {
        [Route("Logout")]
        public IActionResult Logout()
        {
            return SignOut(
                new AuthenticationProperties(),
                CookieAuthenticationDefaults.AuthenticationScheme,
                OpenIdConnectDefaults.AuthenticationScheme);
        }
    }
}
