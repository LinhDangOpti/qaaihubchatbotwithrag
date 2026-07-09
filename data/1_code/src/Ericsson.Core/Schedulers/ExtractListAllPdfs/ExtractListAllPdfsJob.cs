using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Schedulers.ExtractListAllPdfs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.ExtractListAllPdfs
{
    [ScheduledPlugIn(DisplayName = "Extract list all pdfs - customized",
        Description = "This job extract list all pdfs")]
    public class ExtractListAllPdfsJob : EricssonBaseScheduleJobAsync
    {
        private static readonly Guid BlobContainerGuid = new Guid("8B7418A9-E697-49F7-98EC-3CC2B69F0D90");

        private readonly IContentRepository _contentRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _iContentModelUsage;
        private readonly IBlobFactory _blobFactory;

        private readonly List<string> _errorMessages = new();

        public ExtractListAllPdfsJob()
        {
            IsStoppable = true;
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            _iContentModelUsage = ServiceLocator.Current.GetInstance<IContentModelUsage>();
            _blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
        }

        protected override async Task<string> ExecuteAsync()
        {
            using var jobLogScope = new JobMessageScope(OnStatusChanged, "Extract list all pdfs", ScheduledJobId);
            //Call OnStatusChanged to periodically notify progress of job for manually started jobs

            JobMessageScope.OnStatusChanged("Starting Extract list all pdfs");

            var allPdfContents = GetAllPdfContents();
            var dataToExport = DataToExportCsv(allPdfContents);

            JobMessageScope.OnStatusChanged("Extract list all pdfs finished. Writing down logs...");

            var blob = await WriteLogAsync(dataToExport);
            
            ThrowIfErrors(_errorMessages);
            
            return $"Job execution completed </br></br> Total pdfs in system: {allPdfContents.Count} <br/>" +
                   $"The details list can be downloaded here: <a href='/extract-list-all-pdfs/download-log?blobId={blob.ID}' target='_blank' rel='noopener'>Extract-pdfs.csv</a>";
        }

        private async Task<Blob> WriteLogAsync(string dataToExport)
        {
            try
            {
                var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
                var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
                await using var stream = blob.OpenWrite();
                var writer = new StreamWriter(stream);
                await writer.WriteLineAsync(dataToExport);
                await writer.FlushAsync(CancellationToken);

                return blob;
            }
            catch (Exception e)
            {
                var message = $"Write export data to media error: {e.Message}";
                _errorMessages.Add(message);
                return default;
            }
            
        }

        private List<PdfContent> GetAllPdfContents()
        {
            try
            {
                var lstPdfContents = new List<PdfContent>();

                var blockTypeList = _contentTypeRepository.List()
                    .Where(c => typeof(PdfFile).IsAssignableFrom(c.ModelType)).ToList();

                JobMessageScope.OnStatusChanged(
                    $"Total Content Types to generate: {blockTypeList.Count} - {string.Join(", ", blockTypeList.Select(t => t.LocalizedName))}");
                foreach (var blockType in blockTypeList)
                {
                    var startGetting = DateTime.UtcNow; 
                    ThrowIfCancellationRequested();
                    JobMessageScope.OnStatusChanged($"Start getting contents of {blockType.LocalizedName} at {startGetting}");
                    var usages = _iContentModelUsage.ListContentOfContentType(blockType);

                    var blocks = usages.Select(contentUsage => contentUsage.ContentLink.ToReferenceWithoutVersion())
                        .Distinct().ToList();
                    
                    JobMessageScope.OnStatusChanged($"Total item in type {blockType.LocalizedName}: {blocks.Count} at {startGetting}");
                    foreach (var block in blocks)
                    {
                        ThrowIfCancellationRequested();
                        var referenceInformations = _contentRepository.GetReferencesToContent(block, false);

                        var isHaveRef = referenceInformations.Any();

                        var pdfItem = _contentRepository.Get<PdfFile>(block);

                        var iContentPdf = pdfItem as IContent;

                        var publishedDate = iContentPdf.GetStartPublish();

                        var pdfContent = new PdfContent
                        {
                            BlockId = pdfItem.ContentLink.ID,
                            BlockName = pdfItem.Name,
                            HaveReference = isHaveRef,
                            BlockType = pdfItem.ContentTypeName(),
                            UserName = pdfItem.CreatedBy,
                            UploadedDate = publishedDate,
                            Url = UrlResolver.Current.GetUrl(block),
                            IndexingDisabled = pdfItem.IndexingDisabled
                        };

                        lstPdfContents.Add(pdfContent);
                    }

                    var endTime = DateTime.UtcNow;
                    JobMessageScope.OnStatusChanged(
                        $"Getting contents for type {blockType.LocalizedName} from {startGetting} to {endTime} take {endTime - startGetting}");
                }

                return lstPdfContents;
            }
            catch (Exception e)
            {
                var message = $"Get all pdfs from cms got error: {e.Message}";
                _errorMessages.Add(message);
                return [];
            }
         
        }

        private string DataToExportCsv(List<PdfContent> blockContents)
        {
            var exportTable = new DataTable();

            exportTable.Columns.Add("Id");
            exportTable.Columns.Add("Name");
            exportTable.Columns.Add("HaveReference");
            exportTable.Columns.Add("Type");
            exportTable.Columns.Add("UserName");
            exportTable.Columns.Add("UploadedDate");
            exportTable.Columns.Add("Url");
            exportTable.Columns.Add("Indexing Disabled");

            foreach (var item in blockContents)
            {
                ThrowIfCancellationRequested();
                var row = new object[]
                {
                    item.BlockId, item.BlockName, item.HaveReference, item.BlockType, item.UserName, item.UploadedDate,
                    item.Url, item.IndexingDisabled
                };
                exportTable.Rows.Add(row);
            }

            return CsvHelper.ConvertDataTableToCsvString(exportTable);
        }
    }
}