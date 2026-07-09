using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Services.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.UpdateDownloadedEridocJob
{
    /// <summary>
    /// Schedule job to update downloaded Eridoc documents to latest version.
    /// </summary>
    [ScheduledPlugIn(DisplayName = "Update downloaded Eridoc documents - customized",
        GUID = "DF246C77-8C08-42FD-B0F1-55D7953518EE",
        Description = "Imports 'Products' from Product Catalog. This schedule job imports product items.",
        SortIndex = 1, IntervalType = ScheduledIntervalType.Days, IntervalLength = 1, DefaultEnabled = true)]
    public class UpdateDownloadedEridocJob : EricssonBaseScheduleJob
    {
        private readonly IEriDocHelper _eriDocHelper;
        private readonly IContentRepository _contentRepository;
        private readonly IEridocDownloadHistoryService _eridocDownloadHistoryService;

        private ConcurrentQueue<string> _updatedDocuments;
        private ConcurrentQueue<string> _errorDocuments;
        private ConcurrentQueue<string> _NOTUpdatedDocuments;

        public UpdateDownloadedEridocJob()
        {
            IsStoppable = true;
            _eriDocHelper = ServiceLocator.Current.GetInstance<IEriDocHelper>();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _eridocDownloadHistoryService = ServiceLocator.Current.GetInstance<IEridocDownloadHistoryService>();

            _updatedDocuments = new ConcurrentQueue<string>();
            _errorDocuments = new ConcurrentQueue<string>();
            _NOTUpdatedDocuments = new ConcurrentQueue<string>();
        }

        protected override string ExecuteInternal()
        {
            OnStatusChanged("Starting update Eridoc documents");

            OnStatusChanged("Listing existing documents");

            var storageFolder = _eriDocHelper.GetStorageFolder("Documents");

            var existingFiles = _contentRepository.GetChildren<MediaData>(storageFolder).ToList();

            var fileNameList = new List<string>();

            if (existingFiles.Any())
            {
                foreach (var file in existingFiles)
                {
                    // Periodically check for cancel signal
                    ThrowIfCancellationRequested();

                    fileNameList.Add(file.Name);
                }

                var logs = _eridocDownloadHistoryService.GetByFileNamesAsync(fileNameList).GetAwaiter().GetResult();

                var downloadHistories = new List<EridocDownloadHistory>();

                foreach (var file in existingFiles)
                {
                    try
                    {
                        // Periodically check for cancel signal
                        ThrowIfCancellationRequested();

                        var latestVersion = logs.Where(i => i.FileName.Equals(file.Name)).MaxBy(i => i.CreatedAtUtc);

                        if (latestVersion != null)
                        {
                            downloadHistories.Add(latestVersion);
                        }
                        else
                        {
                            downloadHistories.Add(new EridocDownloadHistory
                            {
                                FileName = file.Name
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _errorDocuments.Enqueue($"{file.Name} : {ex.Message}");
                    }
                }

                if (downloadHistories.Any())
                {
                    foreach (var history in downloadHistories)
                    {
                        try
                        {
                            // Periodically check for cancel signal
                            ThrowIfCancellationRequested();

                            OnStatusChanged($"Starting update document: {history.DocumentNo}");

                            if (!string.IsNullOrEmpty(history.DocumentNo))
                            {
                                var response = _eriDocHelper.FetchDocument(history.DocumentNo, history, storageFolder)
                                    .GetAwaiter().GetResult();

                                //Download document successfully without any error
                                if (response.Item3)
                                {
                                    if (response.Item1 == null) continue;
                                    
                                    if (response.Item1.Revision == history.Revision)
                                    {
                                        _NOTUpdatedDocuments.Enqueue(response.Item1.DocumentNumber);
                                    }
                                    else
                                    {
                                        _updatedDocuments.Enqueue(response.Item1.DocumentNumber);
                                    }
                                }
                                else
                                {
                                    _errorDocuments.Enqueue($"{history.DocumentNo}: {response.Item2}");
                                }
                            }
                            else
                            {
                                var documentName = string.IsNullOrEmpty(history.FileName)
                                    ? history.Title
                                    : history.FileName;

                                _errorDocuments.Enqueue(
                                    $"{documentName}: does not has document number");
                            }
                        }
                        catch (Exception ex)
                        {
                            _errorDocuments.Enqueue($"{history.DocumentNo}: {ex.Message}");
                        }
                    }
                }
            }


            var updateMessage = new StringBuilder("");

            if (_updatedDocuments.Any())
            {
                var updateDocuments = GetErrorHtml(_updatedDocuments.ToList());

                updateMessage.Append($"Success updated documents: <br/> {updateDocuments}");
            }
            
            if (_NOTUpdatedDocuments.Any())
            {
                var documents = GetErrorHtml(_NOTUpdatedDocuments.ToList());

                updateMessage.Append($"Not Update documents: <br/> {documents}");
            }
            
            if (_errorDocuments.Any())
            {
                var documents = GetErrorHtml(_errorDocuments.ToList());
                updateMessage.Insert(0, $"The job execution failed: <br/> Fail update documents: <br/> {documents}");
                throw new Exception(updateMessage.ToString());
            }

            return $"Job execution completed: <br/> {updateMessage}";
        }

        /// <summary>
        /// Gets the job result message.
        /// </summary>
        /// <returns></returns>
        private string GetJobResultMessage()
        {
            var resultMessage = new StringBuilder("");

            if (_updatedDocuments.Any())
                resultMessage.Append(
                    $"Updated documents: {_updatedDocuments.Aggregate((s1, s2) => s1 + ", " + s2)} <br />");

            if (_NOTUpdatedDocuments.Any())
                resultMessage.Append(
                    $"NOT updated documents: {_NOTUpdatedDocuments.Aggregate((s1, s2) => s1 + ", " + s2)} <br />");

            return resultMessage.ToString();
        }
    }
}