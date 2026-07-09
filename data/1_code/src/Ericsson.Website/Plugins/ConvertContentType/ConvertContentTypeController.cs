using System.Linq;
using EPiServer;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.ConvertContentType
{
    /// <summary>
    /// The controller class for change index value admin tool
    /// </summary>
    /// <seealso cref="Controller" />
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("/plugins/convert-content-type")]
    public class ConvertContentTypeController : Controller
    {
        private readonly IContentRepository _contentRepository;

        public ConvertContentTypeController(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        [Route("get-properties")]
        public ActionResult GetProperties(string contentTypeName)
        {
            var contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            var contentTypesList = contentTypeRepository.List().ToList();
            var properties = contentTypesList
                .FirstOrDefault(_ => _.Name.Equals(contentTypeName) || _.LocalizedName.Equals(contentTypeName))
                ?.PropertyDefinitions;

            var results = properties?.OrderBy(_ => _.Name)
                .Select(_ => new {_.Name, _.ID, _.Tab, _.DisplayEditUI}) ?? [];
            return Json(results);
        }


        [Route("index")]
        public ActionResult Index()
        {
            return View("~/Plugins/ConvertContentType/Views/Index.cshtml");
        }
    }
}