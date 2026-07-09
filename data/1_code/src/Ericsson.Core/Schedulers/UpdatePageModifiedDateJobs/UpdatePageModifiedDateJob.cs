using EPiServer.PlugIn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EPiServer.DataAccess;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.RecentlyChangedContents;
using Ericsson.Core.Services.UpdateContentServices;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.UpdatePageModifiedDateJobs
{
    [ScheduledPlugIn(
        GUID = "C61B4E66-ED1E-4384-9DA1-A9AE0DA0D682",
        DisplayName = "Update pages modified date - customized",
        Description =
            "When someone update blocks inside a page, that page's modified date is not updated. This job will update modified date of those pages.")]
    public class UpdatePageModifiedDateJobs : RecentlyChangedBaseScheduleJob
    {
        private const string LogContainer = "8E7EE4EE-91DA-4AC8-B76D-E1F8B7A40BC2";

        private readonly IUpdateContentService _updateContentService;

        public UpdatePageModifiedDateJobs(IUpdateContentService updateContentService)
        {
            _updateContentService = updateContentService;
            JobLogger = CommonLogger.GetLogger(LogContainer, TimeSpan.FromDays(90));
        }

        protected override async Task<IList<ContentUpdateMessage>> ExecuteAsync()
        {
            var recentlyChangedContents = await RecentlyChangedContentServices.GetChangedContentsAsync(
                JobStatus.LastExecTime,
                JobStartTime, ContentEventType.Published, ContentDeviceType.Client,
                cancellationToken: CancellationToken);

            recentlyChangedContents.AddRange(await GetLastFailItems());
            RecentlyChangedContents = RecentlyChangedContentService.GetPagesInfo(recentlyChangedContents)
                .Where(_ => _.IsChangeByBlock()).ToList();

            OnMessageChanged($"Total content to update modified date {RecentlyChangedContents.Count}");

            foreach (var updateContent in RecentlyChangedContents)
            {
                // always load latest version
                updateContent.UpdatePage = updateContent.UpdatePage.LoadLatestPublishedContent();
                var updateMessage = new ContentUpdateMessage
                {
                    Status = UpdateStatus.None,
                    PageData = updateContent,
                };
                JobMessages.Add(updateMessage);

                var lastModifiedDateLocalTime = updateContent.ModifiedDateUtc.ToLocalTime();

                // if page of current instance is outdated, when modified date of custom table greater than page saved
                if (updateContent.UpdatePageIsOutDated())
                {
                    var message = $"Content {updateContent} has been outdated, try to update through api";
                    OnMessageChanged(message);
                    var modifiedDateUtcString = JsonConvert.SerializeObject(updateContent.ModifiedDateUtc);
                    var updateThroughApi = await _updateContentService.SaveContentPropertiesThoughApiAsync(
                        updateContent.UpdatePage.ContentLink,
                        new Dictionary<string, string>
                            {{"PageSaved", modifiedDateUtcString}},
                        SaveAction.Patch, true, CancellationToken);

                    if (updateThroughApi.Successful)
                    {
                        updateMessage.Status = UpdateStatus.Success;
                        updateMessage.Message = $"{message} - successfully";
                    }
                    else
                    {
                        updateMessage.Status = UpdateStatus.Fail;
                        updateMessage.Message = $"{message} - error";
                    }

                    continue;
                }

                // only update page saved when block saved time greater than page saved 
                if (lastModifiedDateLocalTime <= updateContent.UpdatePage.Saved)
                {
                    updateMessage.Status = UpdateStatus.None;
                    updateMessage.Message =
                        $"Block saved time {lastModifiedDateLocalTime} is less than page saved time {updateContent.UpdatePage.Saved}";
                    continue;
                }

                var modifiedResult = updateContent.UpdatePage.ModifiedContent(
                    page => page.Saved = lastModifiedDateLocalTime,
                    out var errorMessage,
                    keepModifiedDate: true);
                OnMessageChanged($"Content {updateContent} update {(modifiedResult ? "successfully" : "error")}, message : {errorMessage}");

                updateMessage.Status = UpdateStatus.Success;
            }

            return JobMessages;
        }
    }
}