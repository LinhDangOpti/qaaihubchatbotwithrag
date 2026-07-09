#nullable enable
using EPiServer.Data.Dynamic;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnumsNET;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Dds.RecentlyChangedContents;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;
using Ericsson.Core.Services.RecentlyChangedContents;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.Base
{
    public abstract class RecentlyChangedBaseScheduleJob : EricssonBaseScheduleJob
    {
        protected RecentlyChangedBaseScheduleJob()
        {
            JobStatus = GetLastStatus<BaseJobExecutionInfoStore>();
            RecentlyChangedContentsDdsSettings = RecentlyChangedDdsService.GetOrCreateSetting();
        }

        protected readonly RecentlyChangedContentsDdsSettings RecentlyChangedContentsDdsSettings;
        protected readonly BaseJobExecutionInfoStore JobStatus;

        protected readonly IRecentlyChangedDdsService RecentlyChangedDdsService =
            ServiceLocator.Current.GetInstance<IRecentlyChangedDdsService>();

        protected readonly IRecentlyChangedContentService RecentlyChangedContentServices =
            ServiceLocator.Current.GetInstance<IRecentlyChangedContentService>();

        protected List<UpdateModifiedDateInfo> RecentlyChangedContents = new();

        protected IList<ContentUpdateMessage> JobMessages = new List<ContentUpdateMessage>();

        protected DateTime JobStartTime = DateTime.Now;

        protected BaseJobExecutionInfoStore SaveJobInfo<T>(T jobExecutionStatus, IList<ErrorItem> newErrorItems,
            DateTime lastSaved) where T : BaseJobExecutionInfoStore
        {
            var store = typeof(T).GetOrCreateStore();

            FilterLastErrors(jobExecutionStatus, newErrorItems);
            jobExecutionStatus.LastExecTime = lastSaved;
            store.Save(jobExecutionStatus);

            return jobExecutionStatus;
        }

        protected override string ExecuteInternal()
        {
            JobStartTime = DateTime.UtcNow;

            var stopWatch = Stopwatch.StartNew();
            OnMessageChanged($"Job start at - {JobStartTime}");
            try
            {
                var message = ExecuteAsync().Result;
                var outDatedItems = RecentlyChangedContents.Where(_ => _.UpdatePageIsOutDated()).ToList();
                if (outDatedItems.Any())
                {
                    var outDatedMessage = new StringBuilder($"Outdated contents - {JobStartTime}");
                    foreach (var updateModifiedDateInfo in outDatedItems)
                    {
                        outDatedMessage.AppendLine($"  -  {updateModifiedDateInfo.ToString()}");
                    }

                    OnMessageChanged(outDatedMessage.ToString(), shouldLog: false, addToSummary: true);
                    // run notify message in background
                    NotifyUserMessage(outDatedMessage.ToString());
                }

                var newErrorItems = JobMessages.Where(_ => _.Status is UpdateStatus.Fail)
                    .Select(_ => new ErrorItem
                    {
                        RecentlyChangeId = _.PageData.Id,
                        ContentId = _.PageData.UpdatePage.ContentLink,
                        RetriesCount = 0
                    }).ToList();

                SaveJobInfo(JobStatus, newErrorItems, JobStartTime);

                if (!JobMessages.Any())
                {
                    return "No Item is updated";
                }
                ShowMessage(JobMessages);
                
                stopWatch.Stop();
                SummaryMessage.AppendLine($"Finished after {stopWatch.Elapsed}");
                var shortSummaryMessage = $@"Total items to generate = {JobMessages.Count}
    success: {JobMessages.Count(m => m.Status == UpdateStatus.Success)}
    fail: {JobMessages.Count(m => m.Status == UpdateStatus.Fail)}
    no-changed: {JobMessages.Count(m => m.Status == UpdateStatus.None)}
";
                SummaryMessage.Insert(0,shortSummaryMessage);
                JobLogger.WriteLog(SummaryMessage.ToString());

                if (JobMessages.Any(_ => _.Status is UpdateStatus.Fail))
                {
                    var failMessages = JobMessages.Where(_ => _.Status is UpdateStatus.Fail).ToList();
                    var messages = string.Join("", failMessages.Select(a => $"<pre> - {a}</pre>"));
                    throw new Exception($"Some items failed to update: <pre>{messages}</pre>");
                }

                return $"Job execute successfully, {shortSummaryMessage} see log for more information {GetDownloadLink()}";
            }
            catch (Exception e)
            {
                Logger.Error("Job run fail", e);
                throw;
            }
        }

        protected abstract Task<IList<ContentUpdateMessage>> ExecuteAsync();

        /// <summary>
        /// Check and determine which fail items should retry next run
        /// </summary>
        /// <param name="store">last job status</param>
        /// <param name="newErrorItems">news error in current run</param>
        protected void FilterLastErrors(BaseJobExecutionInfoStore store, IList<ErrorItem> newErrorItems)
        {
            var retryMessage = new StringBuilder().AppendLine();
            var oldErrorItems = store.ErrorItems ?? new List<ErrorItem>();

            if (oldErrorItems.Any())
            {
                retryMessage.AppendLine($"  - All Retry items in current run: total {oldErrorItems.Count} ");
                retryMessage.AppendLine($"     - {JsonConvert.SerializeObject(oldErrorItems)}");
            }

            var reachLimitedRetriesCountItems = new List<ErrorItem>();
            var maxRetriesCount = RecentlyChangedContentsDdsSettings.MaxRetriesCountForJob ?? int.MaxValue;
            var errorItems = new List<ErrorItem>();
            var errorItemsWithNewVersion = new List<ErrorItem>();
            foreach (var newErrorItem in newErrorItems)
            {
                // if new fail list contains any id of last fail items, that mean, the old item has retried and still fail,
                // so we need to increase its retry count value
                var retryItem =
                    oldErrorItems.FirstOrDefault(_ => _.ContentId.CompareToIgnoreWorkID(newErrorItem.ContentId));
                if (retryItem != null)
                {
                    // if work_id is change that means content has newer published version, the old version will be ignored 
                    if (retryItem.ContentId.WorkID != newErrorItem.ContentId.WorkID)
                    {
                        errorItemsWithNewVersion.Add(retryItem);
                    }
                    // otherwise, if that item still got fail in current, increase retries count 
                    else
                    {
                        newErrorItem.RetriesCount = retryItem.RetriesCount + 1;
                    }
                    oldErrorItems.Remove(retryItem);
                }
                // if item is not in last job fail, insert to job errors, will run next time
                else
                {
                    newErrorItem.RetriesCount = 0;
                }

                // if retries count < maxRetries count, means next run it'll be including
                if (newErrorItem.RetriesCount < maxRetriesCount)
                {
                    errorItems.Add(newErrorItem);
                    continue;
                }

                // otherwise, remove it from retries queues
                reachLimitedRetriesCountItems.Add(newErrorItem);
            }
            
            if (oldErrorItems.Any())
            {
                retryMessage.AppendLine($"  - Successful Retry items in current run: total {oldErrorItems.Count} ");
                retryMessage.AppendLine($"     - {JsonConvert.SerializeObject(oldErrorItems)}");
            }
            
            if (errorItemsWithNewVersion.Any())
            {
                retryMessage.AppendLine($"  - Retry items but has newer record (this record will be override by new one) in current run: total {errorItemsWithNewVersion.Count} ");
                retryMessage.AppendLine($"     - {JsonConvert.SerializeObject(errorItemsWithNewVersion)}");
            }

            if (reachLimitedRetriesCountItems.Any())
            {
                retryMessage.AppendLine(
                    $"  - Retry Items that reach limited retries count ({maxRetriesCount}): {reachLimitedRetriesCountItems.Count} items (will be ignore next run)");
                retryMessage.AppendLine($"     - {JsonConvert.SerializeObject(reachLimitedRetriesCountItems)}");
            }

            if (errorItems.Any())
            {
                retryMessage.AppendLine($"  - Retry Items that run fail, will retry next run: {errorItems.Count} items");
                retryMessage.AppendLine($"     - {JsonConvert.SerializeObject(errorItems)}");
            }

            if (retryMessage.Length > 0)
            {
                retryMessage.Insert(0, $" - Retries information: max retries count: {maxRetriesCount}");
                retryMessage.AppendLine();
            }
            OnMessageChanged(retryMessage.ToString(), addToSummary: true);
            store.ErrorItems = errorItems;
        }

        /// <summary>
        /// Get all last fails item in recently change table
        /// </summary>
        /// <returns></returns>
        protected async Task<IList<RecentlyChangedContentReadModel>> GetLastFailItems()
        {
            var lastErrors = JobStatus.ErrorItems;
            if (lastErrors?.Any() != true)
            {
                return new List<RecentlyChangedContentReadModel>();
            }

            var lastErrorsIds = lastErrors.Select(_ => _.RecentlyChangeId);
            var lastErrorItems =
                await RecentlyChangedContentServices.GetChangedContentsAsync(lastErrorsIds, CancellationToken);
            return lastErrorItems;
        }

        private void ShowMessage(IList<ContentUpdateMessage> messages)
        {
            var messageString = new StringBuilder();
            foreach (var contentUpdateMessageByStatus in messages.GroupBy(_ => _.Status))
            {
                messageString.AppendLine($"   - Status: {contentUpdateMessageByStatus.Key.AsString()}");
                foreach (var contentUpdateMessage in contentUpdateMessageByStatus)
                {
                    var page = contentUpdateMessage.PageData.UpdatePage;
                    var pageStr = $"     - {page.Name} - {page.ContentLink}";
                    if (!string.IsNullOrWhiteSpace(contentUpdateMessage.PageData.ModifiedBlockId))
                    {
                        pageStr += $" - modifiedBlockId: {contentUpdateMessage.PageData.ModifiedBlockId}";
                    }

                    if (!string.IsNullOrWhiteSpace(contentUpdateMessage.Message))
                    {
                        pageStr += $" - message: {contentUpdateMessage.Message}";
                    }

                    messageString.AppendLine(pageStr);
                }
            }

            OnMessageChanged(messageString.ToString(), addToSummary: true);
        }
    }
}