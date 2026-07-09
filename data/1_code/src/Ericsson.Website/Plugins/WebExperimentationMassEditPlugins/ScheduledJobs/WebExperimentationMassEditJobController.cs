using EPiServer.Framework.Blobs;
using Ericsson.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.ScheduledJobs
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route(MainSegment)]
    public class WebExperimentationMassEditJobController : Controller
    {
        private readonly IBlobFactory _blobFactory;
        private const string MainSegment = "/jobs/web-experimentation-mass-edit-job";
        private const string DownloadLogSegment = "download-log";

        public const string DownloadLogRoute = MainSegment + "/" + DownloadLogSegment;

        public WebExperimentationMassEditJobController(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }

        [HttpGet]
        [Route(DownloadLogSegment)]
        public IActionResult DownloadLog(string blobId)
        {
            Blob blob = _blobFactory.GetBlob(new Uri(blobId));
            if (blob == null)
            {
                return NotFound();
            }

            Stream readStream = blob.OpenRead();
            return File(readStream, @"text/plain", Path.GetFileName(blobId));
        }
    }
}
