using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using EPiServer;
using EPiServer.Cms.Shell;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.RemoveReferencesFromExpiredBlocks;

[ScheduledPlugIn(DisplayName = "Remove references from expired blocks",
    Description = "Expired blocks will be decoupled from pages and blocks.")]
public class RemoveReferencesFromExpiredBlocksJob : ScheduledJobBase
{
    private static readonly Guid ExpiredBlocksReportBlobContainerGuid =
        new Guid("FFD2C053-5576-4510-AB6A-CFE10431007C");
    
    private readonly IContentRepository _contentRepository;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly IWebsiteLogger _logger;
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IBlobFactory _blobFactory;
    private readonly IContentTypeRepository _contentTypeRepository;

    public RemoveReferencesFromExpiredBlocksJob(IContentRepository contentRepository, 
        IWebsiteLogger logger, 
        IContentModelUsage contentModelUsage, 
        IBlobFactory blobFactory,
        IContentTypeRepository contentTypeRepository)
    {
        _contentRepository = contentRepository;
        _cancellationTokenSource = new CancellationTokenSource();
        _logger = logger;
        _contentModelUsage = contentModelUsage;
        _blobFactory = blobFactory;
        _contentTypeRepository = contentTypeRepository;
    }

    public override string Execute()
    {
        try
        {
            OnStatusChanged("Starting detach expired blocks out of pages & blocks");
            var result = DeleteExpiredBlocksOutOfContentData();
            
            // Create CSV report for expired blocks
            var expiredBlocksReportBlobContainer =
                Blob.GetContainerIdentifier(ExpiredBlocksReportBlobContainerGuid);
            var expiredBlocksReportBlob = _blobFactory.CreateBlob(expiredBlocksReportBlobContainer, ".csv");
            
            using (var stream = expiredBlocksReportBlob.OpenWrite())
            {
                var writer = new StreamWriter(stream);
                writer.WriteLine(result.Item2);
                writer.Flush();
            }
            
            return $"The job has been executed successfully.<br/>" +
                   $"Total blocks are expired: {result.Item1} - <a href='{JobHelper.GetDownLoadUrl(expiredBlocksReportBlob)}' target='_blank' rel='noopener'>Download report</a>";
        }
        catch (Exception ex)
        {
            OnStatusChanged($"An error occurred: {ex.Message}.");
            _logger.Error(ex, "Remove references from expired blocks");
            throw;
        }
    }
    
    /// <summary>
    /// Called when a user clicks on Stop for a manually started job, or when ASP.NET shuts down.
    /// </summary>
    public override void Stop()
    {
        OnStatusChanged("Remove references from expired blocks was canceled");
        _cancellationTokenSource.Cancel();
        base.Stop();
    }
    
    /// <summary>
    /// Deletes expired blocks out of content data.
    /// </summary>
    /// <returns>A tuple containing the count of expired blocks and a string representing the CSV file path of the exported expired blocks.</returns>
    private Tuple<int, string> DeleteExpiredBlocksOutOfContentData()
    {
        var containerDataBockType = new List<Type>()
        {
            typeof(ContainerBlock), typeof(OneColumnContainerBlock)
        };
        
        var blockTypeList = _contentTypeRepository.List()
            .Where(c => typeof(BlockData).IsAssignableFrom(c.ModelType))
            // push container and row block to very lastly item, container block need handle all expired items inside it first
            .OrderBy(_ => containerDataBockType.Contains(_.ModelType) ? 1000 : 0);

        var expiredBlocks = new List<Tuple<int, int>>();

        foreach (var blockType in blockTypeList)
        {
            var blockContentUsages = _contentModelUsage.ListContentOfContentType(blockType);

            var blockContentReferences = blockContentUsages.Select(x => x.ContentLink.ToReferenceWithoutVersion())
                .Distinct().ToList();

            foreach (var blockContentLink in blockContentReferences)
            {
                var blockLanguageVersions = _contentRepository.GetLanguageBranches<IContent>(blockContentLink);

                //Find & remove expired language version only
                foreach (var languageVersion in blockLanguageVersions)
                {
                    var versionable = languageVersion as IVersionable;
                    //Ignore no expiration or still valid blocks 
                    if (versionable?.StopPublish == null || versionable.StopPublish.Value > DateTime.Now)
                    {
                        continue;
                    }

                    //Get all references of blocks
                    var refInfos = _contentRepository.GetReferencesToContent(blockContentLink, true);

                    foreach (var refInfo in refInfos)
                    {
                        if (refInfo.OwnerLanguage.Name != languageVersion.LanguageBranch())
                        {
                            continue;
                        }                      
                        
                        if (!_contentRepository.TryGet(refInfo.OwnerID, refInfo.OwnerLanguage, out ContentData owner))
                        {
                            continue;
                        }

                        owner = (ContentData)owner.CreateWritableClone();

                        if (owner == null)
                        {
                            continue;
                        }

                        bool isChanged = false;

                        //Find expired blocks in content areas of page                        
                        foreach (var propertyData in owner.Property.Where(x => x.PropertyValueType == typeof(ContentArea)))
                        {
                            var contentArea = owner[propertyData.Name] as ContentArea;

                            var matchedItems = contentArea?.Items.Where(x =>
                                x.ContentLink.CompareToIgnoreWorkID(blockContentLink)).ToList();

                            if (matchedItems == null || !matchedItems.Any())
                            {
                                continue;
                            }
                            
                            foreach (var item in matchedItems)
                            {
                                contentArea.Items.Remove(item);
                            }
                            
                            isChanged = true;
                        }

                        //Find expired blocks in TinyMCE
                        foreach (var propertyData in owner.Property.Where(x => x.PropertyValueType == typeof(XhtmlString)))
                        {
                            var xhtmlString = owner[propertyData.Name] as XhtmlString;

                            var matchedItems = xhtmlString?.Fragments.Where(x => x is ContentFragment fragment &&
                                fragment.ContentLink.CompareToIgnoreWorkID(blockContentLink)).ToList();
                            
                            if (matchedItems == null || !matchedItems.Any())
                            {
                                continue;
                            }

                            foreach (var item in matchedItems)
                            {
                                xhtmlString.Fragments.Remove(item);
                            }
                            
                            isChanged = true;
                        }
                        
                        if (!isChanged) continue;
                        
                        if (!expiredBlocks.Any(i =>
                                i.Item1 == blockContentLink.ID && i.Item2 == ((IContent)owner).ContentLink.ID))
                        {
                            expiredBlocks.Add(new Tuple<int, int>(blockContentLink.ID,
                                ((IContent)owner).ContentLink.ID));
                        }

                        var ownerIsEmptyContainerData = owner switch
                        {
                            ContainerBlock containerBlock => containerBlock.FirstColumn?.Items.Any() != true &&
                                                             containerBlock.SecondColumn?.Items.Any() != true,
                            OneColumnContainerBlock rowBlock => rowBlock.MainContent?.Items?.Any() != true,
                            _ => false
                        };

                        // if owner block is row block or container block and no block inside these blocks => these blocks are considered as expired items
                        if (ownerIsEmptyContainerData 
                            && owner is IVersionable ownerVersioningBlock 
                            && ownerVersioningBlock.StartPublish < DateTime.Now)
                        {
                            // set container data as expired item
                            ownerVersioningBlock.StopPublish = DateTime.Now;
                        }
                        
                        _contentRepository.Save((IContent) owner, SaveAction.Patch, AccessLevel.NoAccess);
                    }
                }
            }
        }

        return new Tuple<int, string>(expiredBlocks.Count, ExportReportToCsv(expiredBlocks));
    }

    private string ExportReportToCsv(List<Tuple<int, int>> expiredBlocks)
    {
        var exportTable = new DataTable();

        exportTable.Columns.Add("Block Id");
        exportTable.Columns.Add("Reference Id");

        foreach (var item in expiredBlocks)
        {
            var row = new object[] { item.Item1, item.Item2 };
            exportTable.Rows.Add(row);
        }

        return CsvHelper.ConvertDataTableToCsvString(exportTable);
    }
}