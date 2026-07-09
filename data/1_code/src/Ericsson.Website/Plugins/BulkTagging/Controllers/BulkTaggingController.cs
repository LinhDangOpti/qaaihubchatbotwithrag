#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Blobs;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Shared;
using Ericsson.Website.Plugins.BulkTagging.Models;
using Ericsson.Website.Plugins.BulkTagging.ScheduledJobs;
using Ericsson.Website.Plugins.BulkTagging.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.BulkTagging.Controllers
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("/BulkTagging/[action]")]
    public class BulkTaggingController : Controller
    {
        public const string ScheduledJobStorageFolderName = "Bulk tagging";
        public const string TemplateFileName = "bulk-tagging-template.xlsx";
        public const string JobDataFileName = "bulk-tagging-job-data.json";

        private readonly IBulkTaggingParserService _bulkTaggingParserService;
        private readonly IScheduledJobService _scheduledJobService;
        private readonly IContentRepository _contentRepository;
        private readonly IBlobFactory _blobFactory;

        public BulkTaggingController(
            IBulkTaggingParserService bulkTaggingParserService,
            IScheduledJobService scheduledJobService,
            IContentRepository contentRepository,
            IBlobFactory blobFactory)
        {
            _bulkTaggingParserService = bulkTaggingParserService;
            _scheduledJobService = scheduledJobService;
            _contentRepository = contentRepository;
            _blobFactory = blobFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById([BulkTaggingJob.JobId]);

            return View("~/Plugins/BulkTagging/Views/Index.cshtml");
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> UploadExcel([FromForm] UploadExcelInput input)
        {
            if (!ModelState.IsValid)
            {
                return Json(new GenericResponseModel<object>
                {
                    IsSuccess = false,
                    Message = "Invalid input. Please ensure all required fields are filled and the file is a valid .xlsx."
                });
            }
            
            if (input.File == null || input.File.Length == 0)
            {
                return Json(new GenericResponseModel<object>
                {
                    IsSuccess = false,
                    Message = "Please select a valid .xlsx file."
                });
            }

            if (!input.File.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new GenericResponseModel<object>
                {
                    IsSuccess = false,
                    Message = "Only .xlsx files are supported."
                });
            }

            var result = await _bulkTaggingParserService.ProcessAsync(input.File);

            return Json(new GenericResponseModel<object>
            {
                IsSuccess = result.IsSuccess,
                Message = result.IsSuccess
                    ? $"File validated successfully. {result.RowCount} row(s) ready to process."
                    : result.ErrorMessage ?? "Validation failed.",
                Data = new { result.RowCount }
            });
        }

        [HttpGet]
        public IActionResult DownloadTemplate()
        {
            try
            {
                var bulkTaggingFolder = ContentReference.GlobalBlockFolder
                    .GetOrCreateChildNode<ContentAssetFolder>(Shared.Constants.ScheduledJobsStorageFolderName)
                    .ContentLink
                    .GetOrCreateChildNode<ContentAssetFolder>(ScheduledJobStorageFolderName);

                var templateFile = _contentRepository
                    .GetChildren<GenericMedia>(bulkTaggingFolder.ContentLink)
                    .FirstOrDefault(f => f.Name.Equals(TemplateFileName, StringComparison.OrdinalIgnoreCase));

                if (templateFile == null)
                {
                    return NotFound("Template file not found. Please upload it to the 'Bulk tagging' media folder.");
                }

                var blob = _blobFactory.GetBlob(templateFile.BinaryData.ID);
                return File(blob.OpenRead(), MimeTypes.Xlsx, TemplateFileName);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while retrieving the template file.");
            }
        }
    }
}
