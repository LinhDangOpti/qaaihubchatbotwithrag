using Ericsson.Website.Plugins.FileIndexSettingManager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Ericsson.Website.Plugins.FileIndexSettingManager.Services
{
    public interface IFileIndexSettingService
    {
        /// <summary>
        /// Get basic information and indexing setting of assets under a root folder.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        List<AssetInfoReadModel> GetAssetInfo(GetAssetInfoRequestModel model);

        void UpdateIndexValue(UpdateFileIndexValueRequestModel input);

        Stream DownloadReport(Uri blobId);

        void DeleteAllReports();

        Task ExportAllIndexableAssetsAsync(CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo);

        Task UpdateAllAssetsWithEmptyIndexSettingAsync(CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo);
    }
}