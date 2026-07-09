using EPiServer.Framework.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.RemoveImagesCropUnused
{
    [Authorize(Roles = "Authenticated")]
    [Route("remove-images-crop-job")]
    public class RemoveImagesCropUnusedJobController : Controller
    {
        private readonly IBlobFactory _blobFactory;

        public RemoveImagesCropUnusedJobController(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }

        [HttpGet]
        [Route("download-log")]
        public async Task<ActionResult> DownloadLog(string blobId, string fileName = null)
        {
            var blob = _blobFactory.GetBlob(new Uri(blobId));
            if (blob == null)
            {
                return NotFound();
            }
            var blobInfo = await blob.AsFileInfoAsync();
            var timestamp = blobInfo.LastModified.ToString("yyyy-MM-dd");

            var readStream = blob.OpenRead();
            return File(readStream, @"text/csv",
                $"{(string.IsNullOrWhiteSpace(fileName) ? $"remove-old-images-cropped-unused_{timestamp}" : fileName)}.csv");
        }
    }
}