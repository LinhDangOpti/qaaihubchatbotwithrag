using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Website.Plugins.CleanupQbankMedia.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;

namespace Ericsson.Website.Plugins.CleanupQbankMedia.Helpers;

public interface ICleanQbankHelper
{
    List<QbankContentModel> GetQbankMediasByOriginQbankMediaIds(List<int> originQbankMediaIds, out List<int> originQbankIdsNotUse);
    Task DeleteQbankMediaAsync(IEnumerable<int> ids, CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo);
    Stream DownloadReport(Uri blobId);
    List<int> GetOriginQbankMediaIds();
}