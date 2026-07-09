using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Schedulers.RemoveSelectedPdfs
{
    [ScheduledPlugIn(DisplayName = "Remove selected pdfs - customized",
        Description = "Remove all selected pdfs that Ids in CSV file from Site setting")]
    public class RemoveSelectedPdfsJob : EricssonBaseScheduleJobAsync
    {
        private static readonly Guid BlobContainerGuid = new("8BA3B5D1-F7D7-40D4-96BD-9E1B2538CF0C");

        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _logger;
        private readonly IBlobFactory _blobFactory;
        private readonly List<string> _errorMessages = new();

        public RemoveSelectedPdfsJob()
        {
            IsStoppable = true;
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
        }

        /// <summary>
        /// 
        /// Called when a scheduled job executes
        /// </summary>
        /// <returns>A status message to be stored in the database log and visible from admin mode</returns>
        protected override async Task<string> ExecuteAsync()
        {
            using var jobLogScope = new JobMessageScope(OnStatusChanged, "Remove Selected Pdf", ScheduledJobId);
            var settingRepo = ServiceLocator.Current.GetInstance<ISettingRepository>();

            var siteSettingsPage = settingRepo.SiteSettings;

            if (!VerifySiteSetting(siteSettingsPage))
            {
                throw new Exception("Must provide a list Ids of pdf need to remove in a csv file on site setting");
            }

            ThrowIfCancellationRequested();
            //Call OnStatusChanged to periodically notify progress of job for manually started jobs
            JobMessageScope.OnStatusChanged("Remove Selected Pdfs");

            var tplIds = ExecutingRemove(siteSettingsPage.PdfIds, out var status);

            EnsureNoError();

            JobMessageScope.OnStatusChanged("Removing finished. Writing down logs...");

            StringBuilder CreateTextData()
            {
                ThrowIfCancellationRequested();
                var resultStr = new StringBuilder();
                resultStr.AppendLine($"Total pdfs has been removed: {tplIds.Item1.Count}");

                if (tplIds.Item1.Any())
                {
                    resultStr.AppendLine("List removed pdf Ids below:");
                    resultStr.AppendLine($"{string.Join(", ", tplIds.Item1)}");
                }

                ThrowIfCancellationRequested();
                resultStr.AppendLine($"Total incorrect pdf Ids: {tplIds.Item2.Count}");
                if (tplIds.Item2.Any())
                {
                    resultStr.AppendLine("List incorrect pdf Ids below:");
                    resultStr.AppendLine($"{string.Join(", ", tplIds.Item2)}");
                }

                ThrowIfCancellationRequested();
                resultStr.AppendLine($"Total pdf Ids not found: {tplIds.Item3.Count}");
                if (!tplIds.Item3.Any())
                {
                    return resultStr;
                }

                var sortedNotfoundContents = tplIds.Item3.OrderBy(_ => _).ToList();
                var uniqueId = string.Join(",", sortedNotfoundContents).GetHashCode();
                _errorMessages.Add(
                    $"Contents are not found in CMS <span style=\"display:none;\">{uniqueId}</span>. Check log for more information");
                
                resultStr.AppendLine("List pdf Ids not found below:");
                resultStr.AppendLine($"{string.Join(", ", sortedNotfoundContents)}");

                return resultStr;
            }

            var textData = CreateTextData();
            var blob = await WriteDataToMedia(textData);

            var totalIncorrectIds = "";

            if (tplIds.Item2.Any())
            {
                totalIncorrectIds = $"Total incorrect pdf Ids: {tplIds.Item2.Count}<br/><br/>";
            }

            var totalNotFoundIds = "";

            if (tplIds.Item3.Any())
            {
                totalNotFoundIds = $"Total pdf Ids not found: {tplIds.Item3.Count}<br/><br/>";
            }
            var fileName = $"remove-selected-pdfs-{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}.txt";
            var detailDownload =
                $"The details list can be downloaded here: <a href='/remove-selected-pdfs-job/download-log?blobId={blob.ID}&fileName={fileName}' target='_blank' rel='noopener'>{fileName}</a>";

            if (_errorMessages.Any())
            {
                var errors = $"The job execution failed. {GetErrorHtml(_errorMessages)} ";
                errors += $"<br>{detailDownload}";
                throw new Exception(errors);
            }

            return
                $"Job execution completed </br></br> Total pdfs has been removed: {tplIds.Item1.Count}<br/><br/>{totalIncorrectIds}{totalNotFoundIds}";
        }

        private void EnsureNoError()
        {
            ThrowIfErrors(_errorMessages);
        }

        private async Task<Blob> WriteDataToMedia(StringBuilder textData)
        {
            try
            {
                ThrowIfCancellationRequested();
                var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);

                var blob = _blobFactory.CreateBlob(blobContainer, ".txt");
                await using var stream = blob.OpenWrite();
                var writer = new StreamWriter(stream);
                await writer.WriteAsync(textData, CancellationToken);
                await writer.FlushAsync(CancellationToken);

                return blob;
            }
            catch (Exception e)
            {
                var message = $"Write data to media got error: {e.Message}";
                _errorMessages.Add(message);
                return default;
            }
        }

        private Tuple<List<int>, List<string>, List<int>> ExecutingRemove(ContentReference reference, out bool status)
        {
            try
            {
                var csvFile = _contentRepository.Get<CsvFile>(reference);

                DataTable dataTableCsv;
                var csvFileBlob = _blobFactory.GetBlob(csvFile.BinaryData.ID);
                using (var reader = new StreamReader(csvFileBlob.OpenRead()))
                {
                    dataTableCsv = CsvHelper.ConvertCsvStreamToDataTable(reader);
                }

                var tplIds = GetIds(dataTableCsv, out status);

                var ids = tplIds.Item1;
                var idsNotFound = new List<int>();

                foreach (var id in ids)
                {
                    ThrowIfCancellationRequested();
                    try
                    {
                        if (_contentRepository.TryGet(new ContentReference(id), out PdfFile _))
                        {
                            _contentRepository.Delete(new ContentReference(id), false, AccessLevel.NoAccess);
                        }
                        else
                        {
                            idsNotFound.Add(id);
                        }
                    }
                    catch (Exception e)
                    {
                        var message = $"Remove Content Id {id} error: {e.Message}";
                        _errorMessages.Add(message);
                    }
                }

                var realIdsRemoved = tplIds.Item1.Except(idsNotFound).ToList();

                return new Tuple<List<int>, List<string>, List<int>>(realIdsRemoved, tplIds.Item2, idsNotFound);
            }
            catch (Exception e)
            {
                var message = $"Remove Contents got error: {e.Message}";
                _errorMessages.Add(message);
                status = false;
                return default;
            }
        }


        private Tuple<List<int>, List<string>> GetIds(DataTable dataTable, out bool status)
        {
            var lstIds = new List<int>();
            var lstIncorrectIds = new List<string>();
            try
            {
                for (var i = 0; i < dataTable.Rows.Count; i++)
                {
                    if (int.TryParse(dataTable.Rows[i]["Id"].ToString()?.Trim(), out var id))
                    {
                        lstIds.Add(id);
                    }
                    else
                    {
                        lstIncorrectIds.Add(dataTable.Rows[i]["Id"].ToString()?.Trim());
                    }
                }

                status = true;
                return new Tuple<List<int>, List<string>>(lstIds, lstIncorrectIds);
            }
            catch (Exception e)
            {
                var message = $"Get content ids from file got error";
                _errorMessages.Add($"{message}: {e.Message}");
                _logger.Error(e, message);
                status = false;
                return new Tuple<List<int>, List<string>>([], []);
            }
        }

        private bool VerifySiteSetting(SiteSettingsPage settingsPage)
        {
            return settingsPage != null
                   && !ContentReference.IsNullOrEmpty(settingsPage.PdfIds)
                   && settingsPage.PdfIds != ContentReference.EmptyReference
                   && _contentRepository.TryGet(settingsPage.PdfIds, out CsvFile _);
        }
    }
}