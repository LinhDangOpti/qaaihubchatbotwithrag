using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Helpers;
using Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.CleanUpNonCompliantMedia;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
[Route("[controller]")]
public class CleanUpNonCompliantMediaController : Controller
{
    private readonly IHelper _helper;
    private readonly IScheduledJobService _scheduledJobService;
    
    public CleanUpNonCompliantMediaController(
        IHelper helper, 
        IScheduledJobService scheduledJobService)
    {
        _helper = helper;
        _scheduledJobService = scheduledJobService;
    }

    [Route("[action]")]
    public IActionResult Index()
    {
        // Get job using name because this job doesn't have specified GUID
        ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobByName(new List<string>()
        {
            Global.RemoveBlockJobName
        });
        return View("~/Plugins/CleanUpNonCompliantMedia/Views/Index.cshtml");
    }

    [HttpGet]
    [Route("[action]")]
    public JsonResult Get()
    {
        var responseModel = new GenericResponseModel<IEnumerable<VideoContentModel>>(_helper.GetAllVideosWithoutRefInAssets());
        return Json(responseModel);
    }

    [HttpPost]
    [Route("[action]")]
    public JsonResult DeleteVideos([FromBody] CleanupMediasRequestModel model)
    {
        ClaimsIdentity currentIdentity = User.Identity.ToClaimsIdentity();
        BackgroundJob.Enqueue<IHelper>(x => x.DeleteVideosAsync(model.SelectedIds, CancellationToken.None, new ActionRequesterInfo
        {
            Email = currentIdentity.GetEmail(),
            DisplayName = currentIdentity.GetFullName(),
            RequestFromHost = HttpContext.Request.Host.Value,
        }));

        return Json(new GenericResponseModel<object>());
    }

    [HttpGet]
    [Route("[action]")]
    public ActionResult DownloadReport(Uri blobId)
    {
        var readStream = _helper.DownloadReport(blobId);
        if (readStream == null)
        {
            return NotFound();
        }

        return File(readStream, @"text/csv");
    }
}