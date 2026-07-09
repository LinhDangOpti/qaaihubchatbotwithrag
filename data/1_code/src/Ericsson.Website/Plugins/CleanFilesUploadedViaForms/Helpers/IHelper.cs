using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;

namespace Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Helpers
{
    public interface IHelper
    {
        IEnumerable<MediaContentModel> GetFilesUploadedViaForms(out int totalFiles, bool isGetAll = true);
        Task DeleteMediasAsync(IEnumerable<int> ids, CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo);
        Stream DownloadReport(Uri blobId);
        Task ExportAll(CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo);
        List<int> GetAllIds();
    }
}
