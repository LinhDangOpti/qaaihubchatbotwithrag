using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Schedulers.RemoveBlocks.Models;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using Ericsson.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Schedulers.RemoveBlocks
{
    [ScheduledPlugIn(DisplayName = Global.RemoveBlockJobName,
        Description = "Remove all unreferenced blocks which has not been modified for last 6 months")]
    public class RemoveBlocksJob : ScheduledJobBase
    {
        private static readonly Guid BlobContainerGuid = new Guid("26496627-839E-4847-BFA2-20E51053A13C");

        private readonly IContentRepository _contentRepository;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly IWebsiteLogger _logger;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _iContentModelUsage;
        private readonly IContentSoftLinkRepository _iContentSoftLinkRepository;
        private readonly IBlobFactory _blobFactory;
        private readonly GeneralConfiguration _generalConfiguration;
        private readonly List<string> _errors = []; 

        public RemoveBlocksJob()
        {
            IsStoppable = true;
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _cancellationTokenSource = new CancellationTokenSource();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            _iContentModelUsage = ServiceLocator.Current.GetInstance<IContentModelUsage>();
            _iContentSoftLinkRepository = ServiceLocator.Current.GetInstance<IContentSoftLinkRepository>();
            _blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
            _generalConfiguration = ServiceLocator.Current.GetService<GeneralConfiguration>();
        }

        /// <summary>
        /// Called when a user clicks on Stop for a manually started job, or when ASP.NET shuts down.
        /// </summary>
        public override void Stop()
        {
            OnStatusChanged("Remove old blocks without references execution was canceled");
            _cancellationTokenSource.Cancel();
            base.Stop();
        }

        /// <summary>
        /// Called when a scheduled job executes
        /// </summary>
        /// <returns>A status message to be stored in the database log and visible from admin mode</returns>
        public override string Execute()
        {
            try
            {
                //Call OnStatusChanged to periodically notify progress of job for manually started jobs

                OnStatusChanged("Starting remove old blocks without references has not been modified for last 6 months to Trash");

                var dataToExport = RemoveUnusedBlocks();

                if (_errors.Any())
                {
                    var errorStr = string.Join("", _errors.Select(_=>$" <pre> - {_}</pre>"));
                    throw new Exception($"Remove block errors:\n {errorStr}");
                }
                OnStatusChanged("Removing finished. Writing down logs...");

                var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
                var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
                
                using (var stream = blob.OpenWrite())
                {
                    var writer = new StreamWriter(stream);
                    writer.WriteLine(dataToExport.Item2);
                    writer.Flush();
                }

                return $"Job execution completed </br></br> {dataToExport.Item1} <br/>" +
                 $"The details list can be downloaded here: <a href='/remove-blocks-job/download-log?blobId={blob.ID}' target='_blank' rel='noopener'>remove-old-blocks.csv</a>";
            }
            catch (Exception ex)
            {
                if (_cancellationTokenSource.IsCancellationRequested)
                {
                    return "Stop of job was called.";
                }
                OnStatusChanged($"An error occurred: {ex.Message}.");
                _logger.Error(ex, "Remove old blocks");
                throw;
            }
        }

        private Tuple<string, string> RemoveUnusedBlocks()
        {
            var blockContentsRemoved = new List<BlockContent>();

            var unUsedBlocksReportInHistory = "";

            var unUsedBlocks = new List<IContent>();

            // Get all block types except Block is not available in edit mode (eg: MarketoSettingBlock)
            var blockTypeList = _contentTypeRepository.List()
                .Where(c => typeof(BlockData).IsAssignableFrom(c.ModelType));

            foreach (var blockType in blockTypeList)
            {
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                
                var usages = _iContentModelUsage.ListContentOfContentType(blockType);
                
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                
                // Get all blocks from current type
                var unusedContentReferences = usages.Select(contentUsage =>
                        contentUsage.ContentLink.ToReferenceWithoutVersion())
                    .Distinct()
                    .ToList();
                    
                var unusedBlocks = _contentRepository
                    .GetItems(unusedContentReferences, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()))
                    .OfType<BlockData>()
                    .Where(x =>
                    {
                        var content = (IContent)x;
                        
                        return content is { IsDeleted: false } &&
                               content.HasNotBeenModifiedFor(-_generalConfiguration.NumberOfMonths);
                    })
                    .ToList();
                    
                var numberInstancesBlocks = 0;

                foreach (var block in unusedBlocks)
                {
                    var content = (IContent)block;
                    
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                    var referencingContentLinks = _iContentSoftLinkRepository.Load(content.ContentLink, true)
                        .Where(link =>
                            link.SoftLinkType == ReferenceType.PageLinkReference &&
                            !ContentReference.IsNullOrEmpty(link.OwnerContentLink))
                        .Select(link => link.OwnerContentLink);

                    // if content have links then back to loop
                    if (referencingContentLinks.Any()) continue;

                    //check all language versions
                    if (!ShouldBeRemoved(content.ContentLink.ID)) continue;
                    
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                    
                    unUsedBlocks.Add(content);
                    
                    numberInstancesBlocks++;
                }

                if (numberInstancesBlocks > 0)
                {
                    unUsedBlocksReportInHistory += $"Number instances of '{blockType.Name}' has been removed: {numberInstancesBlocks} <br/>";
                }
            }
            foreach (var item in unUsedBlocks)
            {

                try 
                {
                    var blockContent = new BlockContent
                    {
                        BlockId = item.ContentLink.ID,
                        BlockName = item.Name,
                        BlockType = item.ContentTypeName(),
                        SavedTime = ((IChangeTrackable)item).Saved
                    };

                    blockContentsRemoved.Add(blockContent);
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                    _contentRepository.Move(item.ContentLink, ContentReference.WasteBasket, AccessLevel.NoAccess, AccessLevel.NoAccess);
                }
                catch (Exception e)
                {
                    _logger.Error(e,"remove block error");
                    _errors.Add($"Remove block \"{item.Name}\" - {item.ContentLink} error: {e.Message}");
                }
            }

            unUsedBlocksReportInHistory += $"<br/>Total instances has been removed to Trash: {unUsedBlocks.Count}<br/>";
            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
            var dataToExportCsv = DataToExportCsv(blockContentsRemoved);

            return new Tuple<string, string>(unUsedBlocksReportInHistory, dataToExportCsv);
        }

        private string DataToExportCsv(List<BlockContent> blockContents)
        {
            var exportTable = new DataTable();

            exportTable.Columns.Add("Block Id");
            exportTable.Columns.Add("Block Name");
            exportTable.Columns.Add("Block Type");
            exportTable.Columns.Add("Last Saved");

            foreach (var item in blockContents)
            {
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                var row = new object[] { item.BlockId, item.BlockName, item.BlockType, item.SavedTime };
                exportTable.Rows.Add(row);
            }

            return CsvHelper.ConvertDataTableToCsvString(exportTable);
        }

        private bool ShouldBeRemoved(int blockId)
        {
            // check all language versions of block
            var allLangVersions = _contentRepository
                .GetLanguageBranches<IContent>(new ContentReference(blockId))
                .ToList();

            return allLangVersions.Count == 1
                 || allLangVersions.All(item => item.HasNotBeenModifiedFor(-_generalConfiguration.NumberOfMonths));
        }

    }
}
