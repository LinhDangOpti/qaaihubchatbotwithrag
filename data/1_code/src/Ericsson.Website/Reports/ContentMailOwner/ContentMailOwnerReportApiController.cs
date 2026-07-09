using Ericsson.Core;
using Ericsson.Website.Reports.ContentMailOwner.Models.Request;
using Ericsson.Website.Reports.ContentMailOwner.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace Ericsson.Website.Reports.ContentMailOwner
{
    [ApiController]
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("api/content-mail-report")]
    public class ContentMailOwnerReportApiController : Controller
    {

        private readonly IContentMailReportService _contentMailReportService;

        public ContentMailOwnerReportApiController(IContentMailReportService contentMailReportService)
        {
            _contentMailReportService = contentMailReportService;
        }

        [HttpGet]
        [Route("")]
        public JsonResult GetReport([FromQuery] MailOwnerSearchRequest query)
        {
            var response = _contentMailReportService.GetReports(query);
            return Json(response);
        }

        [Route("export-all-data")]
        [HttpGet]
        public IActionResult ExportAll([FromQuery] MailOwnerSearchRequest query)
        {
            var stream = _contentMailReportService.ExportAll(query);
            return CreateFileResponse(stream);
        }

        private FileStreamResult CreateFileResponse(MemoryStream stream)
        {
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml",
                $"Content Mail Owner Report.xlsx");
        }

    }
}
