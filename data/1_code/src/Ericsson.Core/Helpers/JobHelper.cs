using EPiServer.Framework.Blobs;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Shared.Enums;
using Microsoft.Graph;

namespace Ericsson.Core.Helpers;

/// <summary>
/// Common functions that have been used in scheduled jobs
/// </summary>
public static class JobHelper
{
    /// <summary>
    /// Generate file download url that handled by DownloadJobLogController.cs
    /// </summary>
    /// <param name="blob">Blob that want to download</param>
    /// <param name="jobName"></param>
    /// <returns>URL relative path with blobId is a parameter</returns>
    public static string GetDownLoadUrl(Blob blob,string jobName = null, FileExtension contentType = FileExtension.Txt)
    {
        return $"{DownloadJobLogController.MainSegment}?blobId={blob.ID}&jobName={jobName}&contentType={contentType.ToString()}";
    }
}