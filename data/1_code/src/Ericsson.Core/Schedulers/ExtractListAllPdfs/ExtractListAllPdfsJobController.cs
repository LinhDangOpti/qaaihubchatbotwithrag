using EPiServer.Framework.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace Ericsson.Core.Schedulers.ExtractListAllPdfs
{
    [Authorize(Roles = "Authenticated")]
    [Route("extract-list-all-pdfs")]
    public class ExtractListAllPdfsJobController : Controller
    {
        private readonly IBlobFactory _blobFactory;

        public ExtractListAllPdfsJobController(IBlobFactory blobFactory)
        {
            _blobFactory = blobFactory;
        }

        [HttpGet]
        [Route("download-log")]
        public ActionResult DownloadLog(string blobId)
        {
            Blob blob = _blobFactory.GetBlob(new Uri(blobId));
            if (blob == null)
            {
                return NotFound();
            }

            Stream readStream = blob.OpenRead();
            return File(readStream, @"text/csv", "Extract-pdfs.csv");
        }
    }
}