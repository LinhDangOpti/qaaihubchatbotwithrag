using System;
using EPiServer.Framework.Blobs;
using Ericsson.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Core.Schedulers.Base;

[Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
[Route(MainSegment)]
public class DownloadJobLogController : Controller
{
    private readonly IBlobFactory _blobFactory;
    public const string MainSegment = "/jobs/get-log";

    public DownloadJobLogController(IBlobFactory blobFactory)
    {
        _blobFactory = blobFactory;
    }

    [HttpGet]
    public IActionResult DownloadLog(string blobId, string jobName = "Job",
        FileExtension contentType = FileExtension.Txt)
    {
        var blob = _blobFactory.GetBlob(new Uri(blobId));
        if (blob == null)
        {
            return NotFound();
        }

        var readStream = blob.OpenRead();
        var fileName = $"{jobName}_{DateTime.Now:yyyyMMdd_HHmmssfff}.{GetFileExtension(contentType)}";
            
        return File(readStream, ContentTypeToMimeType(contentType), fileName);
    }

    private static string ContentTypeToMimeType(FileExtension contentType)
    {
        return contentType switch
        {
            FileExtension.Csv => "text/csv",
            FileExtension.Txt => "text/plain",
            _ => "application/octet-stream"
        };
    }

    private static string GetFileExtension(FileExtension contentType)
    {
        return contentType switch
        {
            FileExtension.Csv => "csv",
            FileExtension.Txt => "txt",
            _ => "dat"
        };
    }
}