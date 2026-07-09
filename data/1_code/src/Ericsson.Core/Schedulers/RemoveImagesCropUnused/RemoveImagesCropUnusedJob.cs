using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.RemoveImagesCropUnused.Models;
using Ericsson.Core.Services.Interfaces.Logging;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Ericsson.Core.Schedulers.RemoveImagesCropUnused
{
    [ScheduledPlugIn(DisplayName = "Remove all images cropping unused - customized",
        Description = "This job remove all images cropping unused")]
    public class RemoveImagesCropUnusedJob : ScheduledJobBase
    {
        private static readonly Guid BlobContainerGuid = new Guid("A3E8E2B1-C503-4C74-A934-C29F21DE4662");

        private readonly IContentRepository _contentRepository;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly IWebsiteLogger _logger;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _iContentModelUsage;
        private readonly IBlobFactory _blobFactory;
        private readonly ISiteDefinitionRepository _siteDefinitionRepository;
        private CancellationToken CancellationToken => _cancellationTokenSource.Token;

        private const string SettingsIncorrect =
            "Qbank folder has not been setup in Site Settings page for the site {0}.";

        public RemoveImagesCropUnusedJob()
        {
            IsStoppable = true;
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _cancellationTokenSource = new CancellationTokenSource();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            _iContentModelUsage = ServiceLocator.Current.GetInstance<IContentModelUsage>();
            _blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
            _siteDefinitionRepository = ServiceLocator.Current.GetInstance<ISiteDefinitionRepository>();
        }

        /// <summary>
        /// Called when a user clicks on Stop for a manually started job, or when ASP.NET shuts down.
        /// </summary>
        public override void Stop()
        {
            OnStatusChanged("Remove all images cropping unused execution was canceled");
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

                OnStatusChanged("Starting remove all images cropping unused");

                var availableSites = _siteDefinitionRepository.List();

                var sitesStatus = new List<RemoveImageStatus>();
                foreach (var siteDefinition in availableSites)
                {
                    var siteStatus = new RemoveImageStatus
                    {
                        SiteDefinition = siteDefinition
                    };
                    sitesStatus.Add(siteStatus);

                    if (_contentRepository.TryGet(siteDefinition.StartPage, out StartPage startPage))
                    {
                        var siteSettingsPage = _contentRepository
                            .GetChildren<SiteSettingsPage>(startPage.ContentLink).FirstOrDefault();
                        if (siteSettingsPage != null)
                        {
                            var settingsAvailable = VerifySettings(siteSettingsPage);
                            if (!settingsAvailable)
                            {
                                var message = string.Format(SettingsIncorrect, siteDefinition.Name);
                                OnStatusChanged(message);
                                continue;
                            }

                            var qbankContainer = siteSettingsPage.QbankContainer;
                            var siteImageContents = ExecuteRemovingOnEachSite(qbankContainer, siteDefinition.Name);
                            siteStatus.ImageContents = siteImageContents;
                        }
                        else
                        {
                            siteStatus.GlobalError = "Site setting is invalid";
                        }
                    }
                    else
                    {
                        siteStatus.GlobalError = "Start page is invalid";
                    }
                }

                // only export success item
                var listRemovedSuccessItems = sitesStatus.SelectMany(_ => _.ImageContents)
                    .Where(_ => !_.HasError).ToList();

                var dataToExport = DataToExportCsv(listRemovedSuccessItems);

                OnStatusChanged("Removing finished. Writing down logs...");

                CancellationToken.ThrowIfCancellationRequested();
                Uri blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
                Blob blob = _blobFactory.CreateBlob(blobContainer, ".csv");
                using (Stream stream = blob.OpenWrite())
                {
                    var writer = new StreamWriter(stream);
                    writer.WriteLine(dataToExport);
                    writer.Flush();
                }

                var errorMessageBuilder = new StringBuilder();

                foreach (var siteStatus in sitesStatus)
                {
                    var site = siteStatus.SiteDefinition;
                    var siteError = string.Empty;
                    if (!string.IsNullOrWhiteSpace(siteStatus.GlobalError))
                    {
                        siteError = $" <pre style=\"margin-left: 20px;\"> - {siteStatus.GlobalError}</pre>";
                    }
                    else
                    {
                        var errors = siteStatus.ImageContents.Where(_ => _.HasError).ToList();
                        if (errors.Any())
                        {
                            siteError = string.Join("", errors.Select(_ => $"<pre style=\"margin-left: 20px;\"> - {_}</pre>"));
                        }
                    }
                    if (string.IsNullOrWhiteSpace(siteError))
                    {
                        continue;
                    }

                    errorMessageBuilder.Append($" - Site: {site.Name}");
                    errorMessageBuilder.Append(siteError);
                }

                var summaryInfo = $" - Total images has been removed: {listRemovedSuccessItems.Count}";
                var fileName = $"remove-old-images-cropped-unused_{DateTime.UtcNow:yyyy-MM-dd}";
                var downloadLink =
                    $" - The details list can be downloaded here: <a href='/remove-images-crop-job/download-log?blobId={blob.ID}&fileName={fileName}' " +
                    $"target='_blank' rel='noopener'>{fileName}.csv</a>";

                if (errorMessageBuilder.Length > 0)
                {
                    var errorMessage = errorMessageBuilder.ToString();
                    throw new Exception(
                        $"Job execution completed but has errors </br>{summaryInfo}<br/>{downloadLink} <br> - Errors Detail: <br><pre>{errorMessage}</pre>");
                }

                return $"Job execution completed </br>{summaryInfo}<br/>{downloadLink}";
            }
            catch (Exception ex)
            {
                if (_cancellationTokenSource.IsCancellationRequested)
                {
                    return "Stop of job was call.";
                }

                OnStatusChanged($"An error occurred: {ex.Message}.");
                _logger.Error(ex, "Remove all images cropping unused");
                throw;
            }
        }

        private List<ImageContent> ExecuteRemovingOnEachSite(ContentReference contentFolder, string site)
        {
            var blockContentsRemoved = new List<ImageContent>();

            var unUsedBlocksIds = new List<int>();

            var blocks = GetQBankEpiMediaDescendents(contentFolder).Select(m => m.ContentLink);

            foreach (var block in blocks)
            {
                OnStatusChanged($"Start checking references of block id {block.ID} - site: {site}");
                var referenceInformations = _contentRepository.GetReferencesToContent(block, false);

                // if have links refer then continue
                if (referenceInformations.Any()) continue;

                //if have no links refer then add to unUsedBlocksIds
                unUsedBlocksIds.Add(block.ID);
            }

            OnStatusChanged($"Total unused blocks :{unUsedBlocksIds.Count}");
            var listExcludeQBankMediaIds = new List<int>();

            // Detect images in CarouselBlock, CarouselHeroBlock, TileTeasersBlock, PodcastPage

            //CarouselBlock
            OnStatusChanged($"Start getting carousel blocks - site: {site}");
            var carouselBlockType = _contentTypeRepository.Load<CarouselBlock>();

            var carouselBlockIds = _iContentModelUsage.ListContentOfContentType(carouselBlockType)
                .Select(m => m.ContentLink.ID)
                .Distinct();

            foreach (var carouselBlockId in carouselBlockIds)
            {
                var allLangVersionsCarouselBlocks =
                    _contentRepository.GetLanguageBranches<CarouselBlock>(new ContentReference(carouselBlockId)).ToList();
                
                foreach (var carouselBlock in allLangVersionsCarouselBlocks)
                {
                    var tiles = carouselBlock.Tiles;

                    if (tiles == null || !tiles.Any()) continue;

                    foreach (var tile in tiles)
                    {
                        if (ContentReference.IsNullOrEmpty(tile.Image)) continue;

                        var qBankMediaId = tile.Image.ID;
                        listExcludeQBankMediaIds.Add(qBankMediaId);
                    }
                }
            }

            OnStatusChanged($"Start getting carousel hero blocks - site: {site}");
            //CarouselHeroBlock
            var carouselHeroBlockType = _contentTypeRepository.Load<CarouselHeroBlock>();

            var carouselHeroBlockIds = _iContentModelUsage.ListContentOfContentType(carouselHeroBlockType)
                .Select(m => m.ContentLink.ID)
                .Distinct();

            foreach (var carouselHeroBlockId in carouselHeroBlockIds)
            {
                var allLangVersionsCarouselHeroBlocks =
                    _contentRepository.GetLanguageBranches<CarouselHeroBlock>(
                        new ContentReference(carouselHeroBlockId));

                foreach (var carouselHeroBlock in allLangVersionsCarouselHeroBlocks)
                {
                    var tiles = carouselHeroBlock.Tiles;

                    if (tiles == null || !tiles.Any()) continue;

                    foreach (var tile in tiles)
                    {
                        if (ContentReference.IsNullOrEmpty(tile.Image)) continue;

                        var qBankMediaId = tile.Image.ID;
                        listExcludeQBankMediaIds.Add(qBankMediaId);
                    }
                }
            }

            OnStatusChanged($"Start getting teaser blocks - site: {site}");
            //TileTeasersBlock
            var tileTeasersBlockType = _contentTypeRepository.Load<TileTeasersBlock>();

            var tileTeasersBlockIds = _iContentModelUsage.ListContentOfContentType(tileTeasersBlockType)
                .Select(m => m.ContentLink.ID)
                .Distinct();

            foreach (var tileTeasersBlockId in tileTeasersBlockIds)
            {
                var allLangVersionsTileTeasersBlocks =
                    _contentRepository.GetLanguageBranches<TileTeasersBlock>(new ContentReference(tileTeasersBlockId));

                foreach (var tileTeasersBlock in allLangVersionsTileTeasersBlocks)
                {
                    var tiles = tileTeasersBlock.ImageTiles;

                    if (tiles == null || !tiles.Any()) continue;

                    foreach (var tile in tiles)
                    {
                        if (ContentReference.IsNullOrEmpty(tile.Image)) continue;

                        var qBankMediaId = tile.Image.ID;
                        listExcludeQBankMediaIds.Add(qBankMediaId);
                    }
                }
            }

            OnStatusChanged($"Start getting podcast pages - site: {site}");
            //PodcastPage
            var podcastPageType = _contentTypeRepository.Load<PodcastPage>();

            var podcastPageIds = _iContentModelUsage.ListContentOfContentType(podcastPageType)
                .Select(m => m.ContentLink.ID)
                .Distinct();

            foreach (var podcastPageId in podcastPageIds)
            {
                var allLangVersionsPodcastPages =
                    _contentRepository.GetLanguageBranches<PodcastPage>(new ContentReference(podcastPageId));

                foreach (var podcastPage in allLangVersionsPodcastPages)
                {
                    if (podcastPage.Guests?.Any() != true) continue;
                    foreach (var guest in podcastPage.Guests)
                    {
                        if (ContentReference.IsNullOrEmpty(guest.Avatar)) continue;
                        listExcludeQBankMediaIds.Add(guest.Avatar.ID);
                    }
                }
            }

            //Exclude images in CarouselBlock, CarouselHeroBlock, TileTeasersBlock, PodcastPage
            var remainUnUsedBlocksIds = unUsedBlocksIds.Except(listExcludeQBankMediaIds).ToList();

            OnStatusChanged($"Total unused items after filter: {remainUnUsedBlocksIds.Count} - site: {site}");
            // throw new Exception($"{String.Join(",", remainUnUsedBlocksIds)}");
            foreach (var id in remainUnUsedBlocksIds)
            {
                CancellationToken.ThrowIfCancellationRequested();
                var qbankReference = new ContentReference(id);
                var qBankMediaItem = _contentRepository.Get<IQBankEpiMedia>(qbankReference);
                var blockContent = new ImageContent
                {
                    BlockId = qBankMediaItem.ContentLink.ID,
                    BlockName = qBankMediaItem.Name,
                    BlockType = qBankMediaItem.ContentTypeName(),
                    Site = site
                };

                blockContentsRemoved.Add(blockContent);

                try
                {
                    _contentRepository.Delete(qbankReference, false, AccessLevel.NoAccess);
                }
                catch (Exception e)
                {
                    var contentMessage = $"{qBankMediaItem.Name}-{qBankMediaItem.ContentLink}";
                    _logger.Error(e, $"Remove content {contentMessage}-error");
                    blockContent.HasError = true;
                    blockContent.ErrorMessage = e.Message;
                }
            }

            return blockContentsRemoved;
        }

        private string DataToExportCsv(List<ImageContent> blockContents)
        {
            var exportTable = new DataTable();

            exportTable.Columns.Add("Asset ID");
            exportTable.Columns.Add("Name");
            exportTable.Columns.Add("Type");
            exportTable.Columns.Add("Site");

            foreach (var item in blockContents)
            {
                CancellationToken.ThrowIfCancellationRequested();
                var row = new object[] {item.BlockId, item.BlockName, item.BlockType, item.Site};
                exportTable.Rows.Add(row);
            }

            return CsvHelper.ConvertDataTableToCsvString(exportTable);
        }

        private IEnumerable<IQBankEpiMedia> GetQBankEpiMediaDescendents(ContentReference rootReference)
        {
            var descendentIds = _contentRepository.GetDescendents(rootReference).ToList();
            OnStatusChanged($"Total descendants items under {rootReference}: {descendentIds.Count}");
            foreach (var descendentId in descendentIds)
            {
                CancellationToken.ThrowIfCancellationRequested();
                if (!_contentRepository.TryGet(descendentId, out IQBankEpiMedia content)) continue;
                if (content is not {MediaType: MediaType.Image}) continue;
                yield return content;
            }
        }

        public bool VerifySettings(SiteSettingsPage siteSettingsPage)
        {
            ContentFolder sitemapFolder;
            if (siteSettingsPage != null && (ContentReference.IsNullOrEmpty(siteSettingsPage.QbankContainer)
                                             || siteSettingsPage.QbankContainer == ContentReference.EmptyReference
                                             || !_contentRepository.TryGet(siteSettingsPage.QbankContainer,
                                                 out sitemapFolder)))
            {
                return false;
            }

            return true;
        }
    }
}