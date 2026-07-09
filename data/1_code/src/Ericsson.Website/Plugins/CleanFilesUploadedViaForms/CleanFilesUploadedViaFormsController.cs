using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using Ericsson.Application.Contracts;
using Ericsson.Core.Helpers;
using Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Helpers;
using Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.CleanFilesUploadedViaForms;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
[Route("[controller]")]
public class CleanFilesUploadedViaFormsController : Controller
{
    private readonly IHelper _helper;
    private readonly IScheduledJobService _scheduledJobService;
    
    private const string FromSubmissionCleanupJobId = "EB289EAA-5485-4886-A59C-5C5E0B950197";

    public CleanFilesUploadedViaFormsController(
        IHelper helper, 
        IScheduledJobService scheduledJobService)
    {
        _helper = helper;
        _scheduledJobService = scheduledJobService;
    }

    [Route("[action]")]
    public IActionResult Index()
    {
        //Get related schedule job
        ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById(new List<string>()
        {
            FromSubmissionCleanupJobId
        });
        return View("~/Plugins/CleanFilesUploadedViaForms/Views/Index.cshtml");
    }

    [HttpGet]
    [Route("[action]")]
    public JsonResult Get()
    {
        var responseModel = new GenericResponseModel<IEnumerable<MediaContentModel>>(_helper.GetFilesUploadedViaForms(out var totalFiles, false));
        var results = new Tuple<int, int, GenericResponseModel<IEnumerable<MediaContentModel>>>(totalFiles, responseModel.Data.Count(), responseModel);
        return Json(results);
    }

    [HttpPost]
    [Route("[action]")]
    public JsonResult DeleteMedias([FromBody] CleanupMediasRequestModel model)
    {
        ClaimsIdentity currentIdentity = User.Identity.ToClaimsIdentity();
        BackgroundJob.Enqueue<IHelper>(x => x.DeleteMediasAsync(model.SelectedIds, CancellationToken.None, new ActionRequesterInfo
        {
            Email = currentIdentity.GetEmail(),
            DisplayName = currentIdentity.GetFullName(),
            RequestFromHost = HttpContext.Request.Host.Value,
        }));

        return Json(new GenericResponseModel<object>());
    }

    [HttpGet]
    [Route("[action]")]
    public JsonResult DeleteAllMediasUploadedViaForm()
    {
        var allFileIds = _helper.GetAllIds();

        var currentIdentity = User.Identity.ToClaimsIdentity();
        BackgroundJob.Enqueue<IHelper>(x => x.DeleteMediasAsync(allFileIds, CancellationToken.None, new ActionRequesterInfo
        {
            Email = currentIdentity.GetEmail(),
            DisplayName = currentIdentity.GetFullName(),
            RequestFromHost = HttpContext.Request.Host.Value,
        }));

        return Json(new GenericResponseModel<object>());
    }


    [HttpGet]
    [Route("[action]")]
    public JsonResult ExportAllMediasUploadedViaForm()
    {
        var currentIdentity = User.Identity.ToClaimsIdentity();
        BackgroundJob.Enqueue<IHelper>(x => x.ExportAll(CancellationToken.None, new ActionRequesterInfo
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