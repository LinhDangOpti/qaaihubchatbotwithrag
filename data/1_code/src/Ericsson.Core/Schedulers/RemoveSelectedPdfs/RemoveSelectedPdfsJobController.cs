using EPiServer.Framework.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace Ericsson.Core.Schedulers.RemoveSelectedPdfs
{
    [Authorize(Roles = "Authenticated")]
    [Route("remove-selected-pdfs-job")]
    public class RemoveSelectedPdfsController : Controller
    {
        private readonly IBlobFactory _blobFactory;

        public RemoveSelectedPdfsController(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }

        [HttpGet]
        [Route("download-log")]
        public ActionResult DownloadLog(string blobId, string fileName)
        {
            var blob = _blobFactory.GetBlob(new Uri(blobId));
            if (blob == null)
            {
                return NotFound();
            }

            Stream readStream = blob.OpenRead();
            return File(readStream, @"text/plain",
                string.IsNullOrWhiteSpace(fileName) ? "remove-selected-pdfs.txt" : fileName);
        }
    }
}
