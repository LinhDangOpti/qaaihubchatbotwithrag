using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;

namespace Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Helpers
{
    public interface IHelper
    {
        IEnumerable<VideoContentModel> GetAllVideosWithoutRefInAssets();
        Task DeleteVideosAsync(IEnumerable<int> ids, CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo);
        Stream DownloadReport(Uri blobId);
    }
}
