using System;
using EPiServer.Framework.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Core.Schedulers.MigrateFontSizeOfCounterTickerBlockJob
{
    [Authorize(Roles = "Authenticated")]
    [Route("extract-updated-counter-block")]
    public class MigrateFontSizeOfCounterTickerBlockJobController : Controller
    {
        private readonly IBlobFactory _blobFactory;

        public MigrateFontSizeOfCounterTickerBlockJobController(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }

        [HttpGet]
        [Route("download-log")]
        public ActionResult DownloadLog(string blobId)
        {
            var blob = _blobFactory.GetBlob(new Uri(blobId));
            if (blob == null)
            {
                return NotFound();
            }

            var readStream = blob.OpenRead();
            return File(readStream, @"text/csv", "Updated_data.csv");
        }
    }
}