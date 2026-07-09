using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using Ericsson.Core.Helpers;
using Ericsson.Website.Plugins.CleanupQbankMedia.Helpers;
using Ericsson.Website.Plugins.CleanupQbankMedia.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.CleanupQbankMedia;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
[Route("[controller]/[action]")]
public class CleanupQbankMediaController : Controller
{
    private readonly ICleanQbankHelper _helper;

    public CleanupQbankMediaController(ICleanQbankHelper helper)
    {
        _helper = helper;
    }

    public IActionResult Index()
    {
        return View("~/Plugins/CleanupQbankMedia/Views/Index.cshtml");
    }

    [HttpGet]
    public JsonResult Get()
    {
        var originQbankMediaIds = _helper.GetOriginQbankMediaIds();

        var responseModel = new GenericResponseModel<IEnumerable<QbankContentModel>>(_helper.GetQbankMediasByOriginQbankMediaIds(originQbankMediaIds, out var originQbankIdsNotUse));

        var responseTplModel = new Tuple<GenericResponseModel<IEnumerable<QbankContentModel>>, List<int>>(responseModel, originQbankIdsNotUse);

        return Json(responseTplModel);
    }

    [HttpGet]
    public ActionResult DownloadReport(Uri blobId)
    {
        var readStream = _helper.DownloadReport(blobId);
        if (readStream == null)
        {
            return NotFound();
        }

        return File(readStream, @"text/csv");
    }

    [HttpPost]
    public JsonResult DeleteQbankMedia([FromBody] MediaRequestModel model)
    {
        ClaimsIdentity currentIdentity = User.Identity.ToClaimsIdentity();
        BackgroundJob.Enqueue<ICleanQbankHelper>(x => x.DeleteQbankMediaAsync(model.SelectedIds, CancellationToken.None,
            new ActionRequesterInfo
            {
                Email = currentIdentity.GetEmail(),
                DisplayName = currentIdentity.GetFullName(),
                RequestFromHost = HttpContext.Request.Host.Value,
            }));

        return Json(new GenericResponseModel<object>());
    }

}