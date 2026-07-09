#nullable enable
using System.Collections.Generic;
using EPiServer.DataAbstraction;
using Ericsson.Core;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Ericsson.Website.Plugins.PlpSearchBoosters.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using Ericsson.Application.Contracts;
using Ericsson.Core.Schedulers.UpdatePlpFlagJobs;

namespace Ericsson.Website.Plugins.PlpSearchBoosters.Controllers
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("/[controller]/[action]")]
    [ApiController]
    public class PlpSearchBoosterController : Controller
    {
        private readonly PlpBoosterWriteService _plpBoosterWriteService;
        private readonly PlpBoosterReadService _plpBoosterReadService;
        private readonly IScheduledJobRepository _scheduledJobRepository;
        private readonly IScheduledJobService _scheduledJobService;

        public PlpSearchBoosterController(
            PlpBoosterWriteService plpBoosterService,
            PlpBoosterReadService plpBoosterReadService,
            IScheduledJobRepository scheduledJobRepository, 
            IScheduledJobService scheduledJobService)
        {
            _plpBoosterWriteService = plpBoosterService;
            _plpBoosterReadService = plpBoosterReadService;
            _scheduledJobRepository = scheduledJobRepository;
            _scheduledJobService = scheduledJobService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            //Get related scheduled jobs
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById(new List<string>
            {
                UpdatePlpFlagJob.JobId
            });
            return View("~/Plugins/PlpSearchBoosters/Views/Index.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile? file)
        {
            if (file == null || Path.GetExtension(file.FileName)?.ToUpper() != ".XLSX")
            {
                return BadRequest("Please upload a valid Excel Workbook (*.xlsx).");
            }

            bool isSuccess = await _plpBoosterWriteService.SaveExcelToDbAsync(file);
            return Ok(new GenericResponseModel<object>
            {
                IsSuccess = isSuccess,
                Data = null,
            });
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetPlpBoosterPaginationInput input)
        {
            var result = await _plpBoosterReadService.GetPaginatedResultAsync(input);
            return Ok(new GenericResponseModel<object>
            {
                IsSuccess = true,
                Data = result,
            });
        }

        [HttpGet]
        public IActionResult GetScheduledJobStatus()
        {
            ScheduledJob job = _scheduledJobRepository.Get(new System.Guid("C0613BB1-6C51-4C2E-947D-9DCF9F874DE7"));

            return Ok(new GenericResponseModel<object>
            {
                IsSuccess = true,
                Data = new
                {
                    job.IsRunning,
                    job.LastExecutionStatus,
                    job.LastExecution,
                },
            });
        }
    }
}
