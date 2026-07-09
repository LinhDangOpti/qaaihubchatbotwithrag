using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Editor;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Website.Plugins.CleanupQbankMedia.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Extend.Models;
using Qbank.Connector.EpiCore.Interfaces;

namespace Ericsson.Website.Plugins.CleanupQbankMedia.Helpers;

[ServiceConfiguration(typeof(ICleanQbankHelper))]
public class CleanQbankHelper : ICleanQbankHelper
{
    private readonly IContentRepository _contentRepository;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IContentLoader _contentLoader;

    private static readonly Guid BlobContainerGuid = new("4F06A162-CC16-4C3D-9FD0-F1CE1C6BC18C");
    private readonly IBlobFactory _blobFactory;
    private readonly IMailService _mailService;
    private readonly ISettingRepository _settingRepository;

    private readonly IContentModelUsage _iContentModelUsage;

    public CleanQbankHelper(IContentRepository contentRepository,
        IContentTypeRepository contentTypeRepository,
        IContentModelUsage contentModelUsage,
        IContentLoader contentLoader,
        IBlobFactory blobFactory,
        IMailService mailService,
        ISettingRepository settingRepository,
        IContentModelUsage iContentModelUsage)
    {
        _contentRepository = contentRepository;
        _contentTypeRepository = contentTypeRepository;
        _contentModelUsage = contentModelUsage;
        _contentLoader = contentLoader;
        _blobFactory = blobFactory;
        _mailService = mailService;
        _settingRepository = settingRepository;
        _iContentModelUsage = iContentModelUsage;
    }

    public List<QbankContentModel> GetQbankMediasByOriginQbankMediaIds(List<int> originQbankMediaIds,
        out List<int> originQbankIdsNotUse)
    {
        var models = new List<QbankContentModel>();

        originQbankIdsNotUse = new List<int>();

        if (!originQbankMediaIds.Any()) return models;

        var contentTypes = _contentTypeRepository.List()
            .Where(c => typeof(QBankMedia).IsAssignableFrom(c.ModelType));

        foreach (var contentType in contentTypes)
        {
            var modelUsages = _contentModelUsage.ListContentOfContentType(contentType);

            var modelList = modelUsages
                .Select(contentUsage => contentUsage.ContentLink.ToReferenceWithoutVersion())
                .Distinct()
                .Select(contentReference => _contentRepository.Get<IQBankEpiMedia>(contentReference))
                .Where(x => originQbankMediaIds.Contains(x.QBankMediaId))
                .OrderBy(x => x.QBankMediaId)
                .Select(model => new QbankContentModel
                {
                    Id = model.ContentLink.ID,
                    QbankMediaId = model.QBankMediaId,
                    QbankObjectId = model.QBankObjectId,
                    Name = model.Name,
                    Type = model.ContentTypeName(),
                    EditLink = PageEditing.GetEditUrl(model.ContentLink),
                    Url = UrlResolver.Current.GetUrl(model.ContentLink),
                    ListContentRefs = GetAllRefsToContent(model.ContentLink.ID),
                    //  Disabled = CheckHaveReference(model.ContentLink)
                })
                .ToList();

            models.AddRange(modelList);
        }

        var qbankIdsUsed = models.Select(x => x.QbankMediaId).Distinct().ToList();
        originQbankIdsNotUse =
            originQbankMediaIds.Where(originQbankId => !qbankIdsUsed.Contains(originQbankId)).ToList();

        return models;
    }

    private List<QbankContentModel> GetRefsToContent(int qbankId)
    {
        var contentsRefs = new List<QbankContentModel>();

        var references1 = _contentRepository.GetReferencesToContent(new ContentReference(qbankId), false)
            .Select(m => m.OwnerID)
            .DistinctBy(m => m.ID)
            .ToList();

        if (!references1.Any()) return contentsRefs;

        contentsRefs = references1
            .Select(x => _contentLoader.Get<IContent>(x))
            .Select(model => new QbankContentModel
            {
                Id = model.ContentLink.ID,
                Name = model.Name,
                Type = model.ContentTypeName(),
                EditLink = PageEditing.GetEditUrl(model.ContentLink),
                Url = model is PublicContentPage ? UrlResolver.Current.GetUrl(model.ContentLink) : "",
                PagesUrlRefs = model is PublicContentPage ? new List<string>() : GetPagesUrls(model.ContentLink)
            })
            .ToList();

        return contentsRefs;
    }

    private void UpdateQbankContentOnBlockPage(IQBankEpiMedia qBankEpiMedia)
    {
        if (qBankEpiMedia.MediaType != MediaType.Video) return;

        var references = _contentRepository.GetReferencesToContent(qBankEpiMedia.ContentLink, false)
            .Select(m => m.OwnerID)
            .DistinctBy(m => m.ID)
            .ToList();

        if (!references.Any()) return;

        var iContents = references
            .Select(x => _contentLoader.Get<IContent>(x))
            .ToList();

        //Update QBankMediaFile, QBankKalturaId of blocks/pages to null

        foreach (var ct in iContents)
        {
            if (ct is IHasQBankKalturaPicker iHasQBankKalturaPicker)
            {
                var allLangVersions = _contentRepository.GetLanguageBranches<IContent>(ct.ContentLink);
                switch (iHasQBankKalturaPicker)
                {
                    case BasePlacementVideoBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as BasePlacementVideoBlock;

                            var cloned = itemLang?.CreateWritableClone() as BasePlacementVideoBlock;

                            if (ContentReference.IsNullOrEmpty(cloned?.QBankMediaFile)) continue;

                            var qbankMedia = _contentLoader.Get<QBankMedia>(cloned.QBankMediaFile);

                            if (qbankMedia == null || qbankMedia.QBankMediaId != qBankEpiMedia.QBankMediaId) continue;

                            cloned.QBankKalturaId = string.Empty;
                            cloned.QBankMediaFile = null;
                            _contentRepository.Save(cloned as IContent, SaveAction.Patch,
                                AccessLevel.NoAccess);
                        }

                        break;
                    }

                    case BigHeroBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as BigHeroBlock;

                            var cloned = itemLang?.CreateWritableClone() as BigHeroBlock;

                            if (ContentReference.IsNullOrEmpty(cloned?.QBankMediaFile)) continue;

                            var qbankMedia = _contentLoader.Get<QBankMedia>(cloned.QBankMediaFile);

                            if (qbankMedia == null || qbankMedia.QBankMediaId != qBankEpiMedia.QBankMediaId) continue;

                            cloned.QBankKalturaId = string.Empty;
                            cloned.QBankMediaFile = null;
                            _contentRepository.Save(cloned as IContent, SaveAction.Patch,
                                AccessLevel.NoAccess);
                        }

                        break;
                    }

                    case TeaserEditorialWithVideoBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as TeaserEditorialWithVideoBlock;

                            var cloned = itemLang?.CreateWritableClone() as TeaserEditorialWithVideoBlock;

                            if (ContentReference.IsNullOrEmpty(cloned?.QBankMediaFile)) continue;

                            var qbankMedia = _contentLoader.Get<QBankMedia>(cloned.QBankMediaFile);

                            if (qbankMedia == null || qbankMedia.QBankMediaId != qBankEpiMedia.QBankMediaId) continue;

                            cloned.QBankKalturaId = string.Empty;
                            cloned.QBankMediaFile = null;
                            _contentRepository.Save(cloned as IContent, SaveAction.Patch,
                                AccessLevel.NoAccess);
                        }

                        break;
                    }

                    case VideoBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as VideoBlock;

                            var cloned = itemLang?.CreateWritableClone() as VideoBlock;

                            if (ContentReference.IsNullOrEmpty(cloned?.QBankMediaFile)) continue;

                            var qbankMedia = _contentLoader.Get<QBankMedia>(cloned.QBankMediaFile);

                            if (qbankMedia == null || qbankMedia.QBankMediaId != qBankEpiMedia.QBankMediaId) continue;

                            cloned.QBankKalturaId = string.Empty;
                            cloned.QBankMediaFile = null;
                            _contentRepository.Save(cloned as IContent, SaveAction.Patch,
                                AccessLevel.NoAccess);
                        }

                        break;
                    }

                    case PodcastPage:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as PodcastPage;

                            var cloned = itemLang?.CreateWritableClone() as PodcastPage;

                            if (ContentReference.IsNullOrEmpty(cloned?.QBankMediaFile)) continue;

                            var qbankMedia = _contentLoader.Get<QBankMedia>(cloned.QBankMediaFile);

                            if (qbankMedia == null || qbankMedia.QBankMediaId != qBankEpiMedia.QBankMediaId) continue;

                            cloned.QBankKalturaId = string.Empty;
                            cloned.QBankMediaFile = null;
                            _contentRepository.Save(cloned, SaveAction.Patch,
                                AccessLevel.NoAccess);
                        }

                        break;
                    }

                    case VideoPage:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as VideoPage;

                            var cloned = itemLang?.CreateWritableClone() as VideoPage;

                            if (ContentReference.IsNullOrEmpty(cloned?.QBankMediaFile)) continue;

                            var qbankMedia = _contentLoader.Get<QBankMedia>(cloned.QBankMediaFile);

                            if (qbankMedia == null || qbankMedia.QBankMediaId != qBankEpiMedia.QBankMediaId) continue;

                            cloned.QBankKalturaId = string.Empty;
                            cloned.QBankMediaFile = null;
                            _contentRepository.Save(cloned, SaveAction.Patch,
                                AccessLevel.NoAccess);
                        }

                        break;
                    }
                }
            }
        }
    }

    private List<string> GetPagesUrls(ContentReference content)
    {
        var references = _contentRepository.GetReferencesToContent(content, false)
            .Select(m => m.OwnerID)
            .DistinctBy(m => m.ID)
            .ToList();

        var urlRefs = references
            .Select(m => UrlResolver.Current.GetUrl(m))
            .ToList();

        return urlRefs;
    }

    private bool CheckHaveReference(ContentReference content)
    {
        var referenceInformations = _contentRepository.GetReferencesToContent(content, false)
            .DistinctBy(m => m.OwnerID.ID);

        return referenceInformations.Any();
    }

    public async Task DeleteQbankMediaAsync(IEnumerable<int> ids, CancellationToken cancellationToken,
        ActionRequesterInfo actionRequesterInfo)
    {
        if (actionRequesterInfo == null)
        {
            throw new ArgumentNullException("DeleteQbankRequesterInfo");
        }

        var contentIdsModel = GetqbankIdBlockPageIds();

        var jobStartedAtUtc = DateTime.UtcNow;
        var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
        var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
        await using (var stream = blob.OpenWrite())
        {
            await using StreamWriter writer = new(stream);
            // headers
            await writer.WriteLineAsync(
                "ID,ID Media ID,Internal ID Object ID,Name,Type,File Extension,Uploaded By,Uploaded Date,Edit Link,Link,Site");
            try
            {
                foreach (var id in ids)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    var mediaReference = new ContentReference(id);

                    if (!_contentRepository.TryGet(mediaReference, out IQBankEpiMedia content)) continue;

                    if (CheckHaveReference(mediaReference))
                    {
                        UpdateQbankContentOnBlockPage(content);
                    }
                    else
                    {
                        UpdateSpecialTypes(contentIdsModel, id);
                    }

                    var iContentMediaData = content as IContent;
                    var publishedDate = iContentMediaData.GetStartPublish();
                    var fileName = content.RouteSegment.Replace(',', '_');
                    var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                    var urlMedia = UrlResolver.Current.GetUrl(mediaReference);
                    var host = new Uri(SiteDefinition.Current.SiteUrl, urlMedia).Host;

                    try
                    {
                        _contentRepository.Delete(mediaReference, true, AccessLevel.NoAccess);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    await writer.WriteLineAsync(
                        $"{iContentMediaData.ContentLink.ID},{content.QBankMediaId},{content.QBankObjectId},{fileName},{iContentMediaData.ContentTypeName()},{fileExtension},{content.CreatedBy},{publishedDate},https://{actionRequesterInfo.RequestFromHost}{PageEditing.GetEditUrl(mediaReference)},{UrlResolver.Current.GetUrl(mediaReference)},{host}");
                }
            }
            catch (Exception ex)
            {
                await writer.WriteLineAsync($"Some errors occurred. '{ex.Message}'");
            }
        }

        var reportDownloadUrl =
            $"https://{actionRequesterInfo.RequestFromHost}/CleanupQbankMedia/DownloadReport?blobId={blob.ID}";
        var jobFinishedAtUtc = DateTime.UtcNow;
        const string lineBreak = "<br/><br/>";
        await _mailService.SendAsync(new MailRequest
        {
            ToEmail = actionRequesterInfo.Email,
            Subject = "[Clean Qbank Medias Manager] Delete selected Qbank medias from Excel file",
            Body = $"Hello {actionRequesterInfo.DisplayName},"
                   + lineBreak
                   + "Your request to Delete selected Qbank medias from Excel file has been completed."
                   + lineBreak
                   + $"Job started at {jobStartedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                   + lineBreak
                   + $"Job {(cancellationToken.IsCancellationRequested ? "is cancelled" : "finished")} at {jobFinishedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                   + lineBreak
                   + $"You can download the detailed log here: <a href='{reportDownloadUrl}'>{reportDownloadUrl}</a>.",
        });
    }

    public Stream DownloadReport(Uri blobId)
    {
        var blob = _blobFactory.GetBlob(blobId);
        var readStream = blob?.OpenRead();
        return readStream;
    }

    private bool VerifySiteSetting(SiteSettingsPage settingsPage, out OfficeFile excelFile)
    {
        excelFile = new OfficeFile();

        var checkExcelFile = settingsPage != null
                             && !ContentReference.IsNullOrEmpty(settingsPage.OriginQbankMediaIds)
                             && settingsPage.OriginQbankMediaIds != ContentReference.EmptyReference
                             && _contentRepository.TryGet(settingsPage.OriginQbankMediaIds, out excelFile);

        var excelMimeTypes = Global.ExcelFileExtension.ExcelExtensions.Select(MimeTypeHelper.GetMimeTypeForFileExtension).ToList();
        
        return checkExcelFile && excelMimeTypes.Contains(excelFile.MimeType);
    }

    public List<int> GetOriginQbankMediaIds()
    {
        var settingPage = _settingRepository.SiteSettings;

        var listIds = new List<int>();

        if (!VerifySiteSetting(settingPage, out var excelFile)) return listIds;

        var csvFileBlob = _blobFactory.GetBlob(excelFile.BinaryData.ID);

        using var streamCsv = csvFileBlob.OpenRead();
        using var dt = ExcelHelper.ImportExcelToDataTable(streamCsv);
        listIds = GetQbankIds(dt);

        return listIds;
    }

    private List<int> GetQbankIds(DataTable dt)
    {
        var lstIds = new List<int>();

        const string mediaIdColumnName = "ID\nMedia ID";

        if (!dt.Columns.Contains(mediaIdColumnName)) return lstIds;

        foreach (DataRow row in dt.Rows)
        {
            if (int.TryParse(row[mediaIdColumnName].ToString()?.Trim(), out var id))
            {
                lstIds.Add(id);
            }
        }

        return lstIds;
    }

    private List<ContentIdsModel> GetqbankIdBlockPageIds()
    {
        var contentIdsModels = new List<ContentIdsModel>();

        // Detect images in CarouselBlock, CarouselHeroBlock, TileTeasersBlock, PodcastPage

        //CarouselBlock
        var carouselBlockType = _contentTypeRepository.Load<CarouselBlock>();

        var carouselBlockIds = _iContentModelUsage.ListContentOfContentType(carouselBlockType)
            .Select(m => m.ContentLink.ID)
            .Distinct();

        foreach (var carouselBlockId in carouselBlockIds)
        {
            var allLangVersionsCarouselBlocks =
                _contentRepository.GetLanguageBranches<CarouselBlock>(new ContentReference(carouselBlockId));

            foreach (var carouselBlock in allLangVersionsCarouselBlocks)
            {
                var tiles = carouselBlock.Tiles;

                if (tiles == null || !tiles.Any()) continue;

                foreach (var tile in tiles)
                {
                    if (ContentReference.IsNullOrEmpty(tile.Image)) continue;

                    contentIdsModels.Add(
                        new ContentIdsModel
                        {
                            qbankId = tile.Image.ID,
                            blockPageId = (carouselBlock as IContent).ContentLink.ID
                        }
                    );
                }
            }
        }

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

                    contentIdsModels.Add(
                        new ContentIdsModel
                        {
                            qbankId = tile.Image.ID,
                            blockPageId = (carouselHeroBlock as IContent).ContentLink.ID
                        }
                    );
                }
            }
        }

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

                    contentIdsModels.Add(
                        new ContentIdsModel
                        {
                            qbankId = tile.Image.ID,
                            blockPageId = (tileTeasersBlock as IContent).ContentLink.ID
                        }
                    );
                }
            }
        }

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

                    contentIdsModels.Add(
                        new ContentIdsModel
                        {
                            qbankId = guest.Avatar.ID,
                            blockPageId = (podcastPage as IContent).ContentLink.ID
                        }
                    );
                }
            }
        }

        return contentIdsModels;
    }

    private List<QbankContentModel> GetRefsToContentOfSpecialTypes(int qbankId)
    {
        var contentModels = new List<QbankContentModel>();
        var contentIdsModels = GetqbankIdBlockPageIds();
        if (contentIdsModels.Any())
        {
            var imageTitles = contentIdsModels.Where(m => m.qbankId == qbankId).ToList();
            if (imageTitles.Any())
            {
                contentModels = imageTitles
                    .Select(x => _contentLoader.Get<IContent>(new ContentReference(x.blockPageId)))
                    .Select(model => new QbankContentModel
                    {
                        Id = model.ContentLink.ID,
                        Name = model.Name,
                        Type = model.ContentTypeName(),
                        EditLink = PageEditing.GetEditUrl(model.ContentLink),
                        Url = model is PublicContentPage ? UrlResolver.Current.GetUrl(model.ContentLink) : "",
                        PagesUrlRefs = model is PublicContentPage ? new List<string>() : GetPagesUrls(model.ContentLink)
                    })
                    .ToList();
            }
        }

        return contentModels;
    }

    private List<QbankContentModel> GetAllRefsToContent(int qbankId)
    {
        var refsToContents = GetRefsToContent(qbankId);
        var refsToContentOfSpecialTypes = GetRefsToContentOfSpecialTypes(qbankId);
        refsToContents.AddRange(refsToContentOfSpecialTypes);
        return refsToContents;
    }

    private void UpdateSpecialTypes(List<ContentIdsModel> contentIdsModel, int qBankId)
    {
        var specialTypes = contentIdsModel.Where(m => m.qbankId == qBankId).Distinct().ToList();
        if (specialTypes.Any())
        {
            foreach (var item in specialTypes)
            {
                var iContent = _contentLoader.Get<IContent>(new ContentReference(item.blockPageId));
                var allLangVersions = _contentRepository.GetLanguageBranches<IContent>(iContent.ContentLink);
                switch (iContent)
                {
                    //CarouselBlock
                    case CarouselBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as CarouselBlock;

                            var cloned = itemLang?.CreateWritableClone() as CarouselBlock;

                            if (cloned?.Tiles == null || !cloned.Tiles.Any()) continue;

                            cloned.Tiles = cloned.Tiles.Where(m => m.Image.ID != qBankId).ToList();

                            _contentRepository.Save(cloned as IContent, SaveAction.Patch, AccessLevel.NoAccess);
                        }

                        break;
                    }

                    //CarouselHeroBlock
                    case CarouselHeroBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as CarouselHeroBlock;

                            var cloned = itemLang?.CreateWritableClone() as CarouselHeroBlock;

                            if (cloned?.Tiles == null || !cloned.Tiles.Any()) continue;

                            cloned.Tiles = cloned.Tiles.Where(m => m.Image.ID != qBankId).ToList();

                            _contentRepository.Save(cloned as IContent, SaveAction.Patch, AccessLevel.NoAccess);
                        }

                        break;
                    }

                    //TileTeasersBlock
                    case TileTeasersBlock:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as TileTeasersBlock;

                            var cloned = itemLang?.CreateWritableClone() as TileTeasersBlock;

                            if (cloned?.ImageTiles == null || !cloned.ImageTiles.Any()) continue;

                            cloned.ImageTiles = cloned.ImageTiles.Where(m => m.Image.ID != qBankId).ToList();

                            _contentRepository.Save(cloned as IContent, SaveAction.Patch, AccessLevel.NoAccess);
                        }

                        break;
                    }

                    //PodcastPage
                    case PodcastPage:
                    {
                        foreach (var itemLanguageVersion in allLangVersions)
                        {
                            var itemLang = itemLanguageVersion as PodcastPage;

                            var cloned = itemLang?.CreateWritableClone() as PodcastPage;

                            if (cloned?.Guests == null || !cloned.Guests.Any()) continue;

                            cloned.Guests = cloned.Guests.Where(m => m.Avatar.ID != qBankId).ToList();

                            _contentRepository.Save(cloned, SaveAction.Patch, AccessLevel.NoAccess);
                        }

                        break;
                    }
                }
            }
        }
    }
}