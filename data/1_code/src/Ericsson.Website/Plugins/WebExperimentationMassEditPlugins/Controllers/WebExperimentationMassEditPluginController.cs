#nullable enable
using System.Collections.Generic;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.ScheduledJobs;
using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Controllers
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("/[controller]/[action]")]
    public class WebExperimentationMassEditPluginController : Controller
    {
        private readonly WebExperimentationMassEditService _service;
        private readonly IScheduledJobService _scheduledJobService;

        public WebExperimentationMassEditPluginController(
            WebExperimentationMassEditService service, 
            IScheduledJobService scheduledJobService)
        {
            _service = service;
            _scheduledJobService = scheduledJobService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById(new List<string>()
            {
                WebExperimentationMassEditJob.JobId
            });
            return View("~/Plugins/WebExperimentationMassEditPlugins/Views/Index.cshtml");
        }

        [HttpGet]
        public IActionResult GetSettings()
        {
            WebExperimentationMassEditPluginSettings? settings = _service.GetSettings();
            return Json(new GenericResponseModel<WebExperimentationMassEditPluginSettings?>(settings));
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult SaveSettings([FromBody] SaveSettingsInput input)
        {
            input.NotificationReceiverEmail = User.Identity.ToClaimsIdentity().GetEmail();
            bool savedSuccessfully = _service.SaveSettings(input);
            return Json(new GenericResponseModel<object>
            {
                IsSuccess = savedSuccessfully,
            });
        }
    }
}
