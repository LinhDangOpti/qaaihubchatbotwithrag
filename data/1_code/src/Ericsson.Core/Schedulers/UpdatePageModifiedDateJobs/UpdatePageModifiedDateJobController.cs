using EPiServer.Framework.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace Ericsson.Core.Schedulers.UpdatePageModifiedDateJobs
{
    [Authorize(Roles = "Authenticated")]
    [Route(MainSegment)]
    public class UpdatePageModifiedDateJobController : Controller
    {
        private readonly IBlobFactory _blobFactory;
        private const string MainSegment = "update-page-modified-date";
        private const string DownloadLogSegment = "download-log";

        public const string DownloadLogRoute = "/" + MainSegment + "/" + DownloadLogSegment;

        public UpdatePageModifiedDateJobController(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }
        
        /// <summary>
        /// Create log to text file and upload it to site's asset
        /// </summary>
        /// <param name="blobId"></param>
        /// <returns></returns>

        [HttpGet]
        [Route(DownloadLogSegment)]
        public ActionResult DownloadLog(string blobId)
        {
            Blob blob = _blobFactory.GetBlob(new Uri(blobId));
            if (blob == null)
            {
                return NotFound();
            }

            Stream readStream = blob.OpenRead();
            return File(readStream, @"text/plain", "updated-pages.txt");
        }
    }
}
