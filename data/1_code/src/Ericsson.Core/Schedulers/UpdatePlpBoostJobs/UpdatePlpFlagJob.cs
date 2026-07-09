#nullable enable
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Editor;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.UpdatePlpBoostJobs;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.UpdatePlpFlagJobs
{
    [ScheduledPlugIn(
        GUID = JobId,
        DisplayName = "Update PLP flag - customized",
        Description =
            "For more settings and upload a new excel file, please go to plugin page: /plpsearchbooster/index",
        HelpFile = "/plpsearchbooster/index")]
    public class UpdatePlpFlagJob : ScheduledJobBase
    {
        public const string JobId = "C0613BB1-6C51-4C2E-947D-9DCF9F874DE7";
        private const string _canceledMessage = "Job is cancelled.";

        private readonly IPlpBoosterReadRepository _readRepository;
        private readonly IPlpBoosterReadWriteRepository _writeRepository;
        private readonly UpdatePlpFlagJobLogger _logger;
        private readonly IContentRepository _contentRepository;
        private readonly List<string> _errorMessage = new();

        private bool _stopSignaled;

        public UpdatePlpFlagJob(
            IPlpBoosterReadRepository readRepository,
            IPlpBoosterReadWriteRepository writeRepository,
            UpdatePlpFlagJobLogger logger,
            IContentRepository contentRepository)
        {
            IsStoppable = true;
            _readRepository = readRepository;
            _writeRepository = writeRepository;
            _logger = logger;
            _contentRepository = contentRepository;
        }

        /// <summary>
        /// Called when a user clicks on Stop for a manually started job, or when ASP.NET shuts down.
        /// </summary>
        public override void Stop()
        {
            _stopSignaled = true;
            WriteLogAndUpdateJobStatus(_canceledMessage);
        }

        /// <summary>
        /// Called when a scheduled job executes
        /// </summary>
        /// <returns>A status message to be stored in the database log and visible from admin mode</returns>
        public override string Execute()
        {
            WriteLogAndUpdateJobStatus($"Starting execution of: {GetType()}");
            ExecuteLogicAsync().GetAwaiter().GetResult();
         

            WriteLogAndUpdateJobStatus("Job execution finished. Writing down logs...");
            var downloadLink =
                $"<a href='{UpdatePlpFlagJobController.DownloadLogRoute}?blobId={_logger.LogFile.ID}' target='_blank' rel='noopener'>update-plp-flag-job.txt</a>.";
            if (_errorMessage.Any())
            {
                var message = string.Join("", _errorMessage.Select(_ => $"<pre> - {_}</pre>"));
                throw new Exception($"Job execute fail: {message} <br>" +
                                    $"The details log can be downloaded here: {downloadLink}");
            }
            string finishMessage =
                $"Job execution completed. The details log can be downloaded here: " + downloadLink;
            return finishMessage;
        }

        /// <summary>
        /// Write log to a blob file and call OnStatusChanged to notify progress of job for manually started jobs.
        /// </summary>
        /// <param name="message"></param>
        private void WriteLogAndUpdateJobStatus(string message)
        {
            try
            {
                OnStatusChanged(message);
                _logger.WriteLog(message);
            }
            catch (Exception ex)
            {
                string statusMessage = $"There's an error occurred while writing log to blob: {ex.Message}.";
                OnStatusChanged(statusMessage);
                throw;
            }
        }

        /// <summary>
        /// The main logic contains these actions:<br/>
        /// 1. Periodically un-boost all old boosted pages (the one with IsOutdated == true). <br/>
        /// 2. Periodically boost all un-boosted pages (the one with IsBoosted == false). <br/>
        /// 3. Write logs to a blob file.
        /// </summary>
        /// <returns></returns>
        private async Task ExecuteLogicAsync()
        {
            var totalUnBoostItems = await PeriodicallyUnboostOldPagesAsync();

            var totalBoostItems = await PeriodicallyBoostPagesAsync();
            if (totalBoostItems + totalUnBoostItems == 0)
            {
                _errorMessage.Add(
                    "No records were processed. Please ensure that your Excel file was uploaded successfully.");
            }
        }

        /// <summary>
        /// Query few pages at a time and slowly boost them one by one.
        /// </summary>
        /// <returns></returns>
        private async Task<int> PeriodicallyBoostPagesAsync()
        {
            var totalProcessItem = 0;
            bool hasUnboostedPages = true;
            while (hasUnboostedPages)
            {
                // Get few pages at a time
                PaginationOutput<PlpBoosterReadModel> pagesToBeBoosted = await _readRepository.GetPaginatedResultAsync(
                    new GetPlpBoosterPaginationInput
                    {
                        IsOutdated = false,
                        IsBoosted = false,
                        PageNo = 1,
                        PageSize = 10,
                    });
                hasUnboostedPages = pagesToBeBoosted.TotalCount > 0;
                totalProcessItem += pagesToBeBoosted.TotalCount;

                if (_stopSignaled)
                {
                    WriteLogAndUpdateJobStatus(_canceledMessage +
                                               $" Remaining un-boosted pages: {pagesToBeBoosted.TotalCount}.");
                    break;
                }

                for (int i = 0; i < pagesToBeBoosted.Items.Count; i++)
                {
                    PlpBoosterReadModel pageToBeBoosted = pagesToBeBoosted.Items[i];
                    var contentInfoMessage =
                        $"Id: {pageToBeBoosted.ContentId}, lang: {pageToBeBoosted.ContentLanguage}";
                    string editUrl = PageEditing.GetEditUrlForLanguage(new ContentReference(pageToBeBoosted.ContentId),
                        pageToBeBoosted.ContentLanguage);
                    try
                    {
                        if (_contentRepository.TryGet(new ContentReference(pageToBeBoosted.ContentId),
                                new CultureInfo(pageToBeBoosted.ContentLanguage), out PublicContentPage pageData))
                        {
                            if (pageData.CreateWritableClone() is PublicContentPage writableClone)
                            {
                                writableClone.IsPrioritizedLandingPage = true;
                                _contentRepository.Save(writableClone, SaveAction.Patch,
                                    EPiServer.Security.AccessLevel.NoAccess);
                                var updateResult = await _writeRepository.UpdateSingleRowAsync(
                                    new Models.Entities.PrioritizedLandingPage
                                    {
                                        ContentId = pageToBeBoosted.ContentId,
                                        ContentLanguage = pageToBeBoosted.ContentLanguage,
                                        IsBoosted = true,
                                        IsOutdated = false,
                                    });
                                if (!updateResult)
                                {
                                    _errorMessage.Add(
                                        $"Flag database records {contentInfoMessage} as boosted error, stop the job immediately to avoid infinity loop");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            // force removing content that isn't a public content page or has been deleted from CMS db (not found)
                            var removeResult = _writeRepository.Remove(
                                new List<ContentReferenceWithLanguageBranch>()
                                {
                                    new()
                                    {
                                        ContentId = pageToBeBoosted.ContentId,
                                        CultureInfo = new CultureInfo(pageToBeBoosted.ContentLanguage),
                                    }
                                });

                            if (!removeResult)
                            {
                                _errorMessage.Add(
                                    $"Remove outdated database records {contentInfoMessage} as boosted error, stop the job immediately to avoid infinity loop");
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _errorMessage.Add(
                            $"Boosted Pages error: {contentInfoMessage} -  Message: {ex.Message}");
                        WriteLogAndUpdateJobStatus(
                            $"Failed to set IsPrioritizedLandingPage for {editUrl}; ContentId: {pageToBeBoosted.ContentId}; ContentLanguage: {pageToBeBoosted.ContentLanguage}. ex: {ex.Message}");
                    }

                    int remainingCount = pagesToBeBoosted.TotalCount - i - 1;
                    WriteLogAndUpdateJobStatus(
                        $"Finish boosting {editUrl}; ContentId: {pageToBeBoosted.ContentId}; ContentLanguage: {pageToBeBoosted.ContentLanguage}. Pages need to be boosted remain: {remainingCount} pages.");
                    if (_stopSignaled)
                    {
                        WriteLogAndUpdateJobStatus(_canceledMessage +
                                                   $" Pages need to be boosted remain: {remainingCount}.");
                        break;
                    }

                    if (remainingCount <= 0)
                        hasUnboostedPages = false;
                }
            }

            return totalProcessItem;
        }

        /// <summary>
        /// Query few pages at a time and slowly un-boost them one by one then remove them from database.
        /// </summary>
        /// <returns></returns>
        private async Task<int> PeriodicallyUnboostOldPagesAsync()
        {
            var totalProcessItem = 0;
            WriteLogAndUpdateJobStatus($"Getting old boosted pages...");
            bool hasOutdatedPages = true;
            while (hasOutdatedPages)
            {
                // Get few pages at a time
                PaginationOutput<PlpBoosterReadModel> outdatedRecords = await _readRepository.GetPaginatedResultAsync(
                    new GetPlpBoosterPaginationInput
                    {
                        IsOutdated = true,
                        PageNo = 1,
                        PageSize = 10,
                    });
                hasOutdatedPages = outdatedRecords.TotalCount > 0;
                totalProcessItem += outdatedRecords.TotalCount;
                if (_stopSignaled)
                {
                    WriteLogAndUpdateJobStatus(_canceledMessage +
                                               $"Outdated records remaining: {outdatedRecords.TotalCount}.");
                    break;
                }

                for (int i = 0; i < outdatedRecords.Items.Count; i++)
                {
                    PlpBoosterReadModel outdatedRecord = outdatedRecords.Items[i];
                    var contentInfoMessage =
                        $"Id: {outdatedRecord.ContentId}, lang: {outdatedRecord.ContentLanguage}";
                    var removePlpData = new ContentReferenceWithLanguageBranch
                    {
                        ContentId = outdatedRecord.ContentId,
                        CultureInfo = new CultureInfo(outdatedRecord.ContentLanguage),
                    };

                    string editUrl = PageEditing.GetEditUrlForLanguage(new ContentReference(outdatedRecord.ContentId),
                        outdatedRecord.ContentLanguage);
                    try
                    {
                        if (_contentRepository.TryGet(new ContentReference(outdatedRecord.ContentId),
                                new CultureInfo(outdatedRecord.ContentLanguage), out PublicContentPage pageData)
                            && pageData.CreateWritableClone() is PublicContentPage writableClone)
                        {
                            writableClone.IsPrioritizedLandingPage = false;

                            _contentRepository.Save(writableClone, SaveAction.Patch,
                                EPiServer.Security.AccessLevel.NoAccess);
                        }

                        var removeResult = _writeRepository.Remove(
                            new List<ContentReferenceWithLanguageBranch>
                            {
                                removePlpData
                            });

                        if (!removeResult)
                        {
                            _errorMessage.Add(
                                $"UnBoost olds page error: Can't remove outdated database records {contentInfoMessage} as boosted, stop the job immediately to avoid infinity loop");
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        _errorMessage.Add(
                            $"Un-Boosted Pages error: {contentInfoMessage} -  Message: {ex.Message}");
                        WriteLogAndUpdateJobStatus(
                            $"Failed to set IsPrioritizedLandingPage for ContentId: {outdatedRecord.ContentId}; ContentLanguage: {outdatedRecord.ContentLanguage}. ex: {ex.Message}");
                    }

                    int remainingCount = outdatedRecords.TotalCount - i - 1;
                    WriteLogAndUpdateJobStatus(
                        $"Un-boosted {editUrl}; ContentId: {outdatedRecord.ContentId}; ContentLanguage: {outdatedRecord.ContentLanguage}. Pages need to be un-boosted remain: {remainingCount} pages.");
                    if (_stopSignaled)
                    {
                        WriteLogAndUpdateJobStatus(_canceledMessage +
                                                   $" Pages need to be un-boosted remain: {remainingCount}.");
                        break;
                    }

                    if (remainingCount <= 0)
                        hasOutdatedPages = false;
                }
            }

            return totalProcessItem;
        }
    }
}