using System.Collections.Generic;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.ScheduleJobsSettings.Backend.Controllers
{
    [Route(MainRoute)]
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    public class ScheduleJobsSettingsController : Controller
    {
        public const string MainRoute = "schedule-job-setting";

        private readonly IScheduledJobService _scheduledJobService;

        public ScheduleJobsSettingsController(IScheduledJobService scheduledJobService)
        {
            _scheduledJobService = scheduledJobService;
        }

        [Route("")]
        public IActionResult Index()
        {
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById(new List<string>
            {
                ContentMailOwnerJob.JobId
            });
            return View("~/Plugins/ScheduleJobsSettings/Views/Index.cshtml");
        }
    }
}