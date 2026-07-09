using EPiServer.Framework.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace Ericsson.Core.Schedulers.UpdatePlpBoostJobs
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route(MainSegment)]
    public class UpdatePlpFlagJobController : Controller
    {
        private readonly IBlobFactory _blobFactory;
        private const string MainSegment = "/jobs/update-plp-flag-job";
        private const string DownloadLogSegment = "download-log";

        public const string DownloadLogRoute = MainSegment + "/" + DownloadLogSegment;

        public UpdatePlpFlagJobController(IBlobFactory blobFactory)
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
