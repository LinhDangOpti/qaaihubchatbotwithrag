using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Controllers
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    public class SwaggerController : Controller
    {
        private readonly GeneralConfiguration _generalConfiguration = ServiceLocator.Current.GetService<GeneralConfiguration>();

        [Route("rest-api-docs")]
        public ActionResult Index()
        {

            if (_generalConfiguration.SwaggerEnabled)
            {
                return View();
            }

            return NotFound();
        }
    }
}