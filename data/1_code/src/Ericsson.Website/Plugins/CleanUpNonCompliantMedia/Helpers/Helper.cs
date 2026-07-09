using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.Editor;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Interfaces;

namespace Ericsson.Website.Plugins.CleanUpNonCompliantMedia.Helpers;

[ServiceConfiguration(typeof(IHelper))]
public class Helper : IHelper
{
    private readonly IContentRepository _contentRepository;
    private readonly ISiteDefinitionRepository _siteDefinitionRepository;
    private static readonly Guid BlobContainerGuid = new("A41BE6EA-AB00-4165-AE20-67B32AD2A13A");
    private readonly IBlobFactory _blobFactory;
    private readonly IMailService _mailService;

    public Helper(ISiteDefinitionRepository siteDefinitionRepository,
                  IContentRepository contentRepository,
                  IBlobFactory blobFactory,
                  IMailService mailService)
    {
        _contentRepository = contentRepository;
        _siteDefinitionRepository = siteDefinitionRepository;
        _blobFactory = blobFactory;
        _mailService = mailService;
    }



    public IEnumerable<VideoContentModel> GetAllVideosWithoutRefInAssets()
    {
        var listVideoContents = new List<VideoContentModel>();
        var qbankFolderReferences = GetQbankAssetFolderReferences();
        foreach (var qbankFolderReference in qbankFolderReferences)
        {
            var listVideosForEachAsset = GetVideosInAsset(qbankFolderReference);

            foreach (var video in listVideosForEachAsset)
            {
                var iContentVideo = video as IContent;
                var publishedDate = iContentVideo.GetStartPublish();

                var fileName = ((MediaData)video).RouteSegment.Replace(',', '_');
                var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                var urlVideo = UrlResolver.Current.GetUrl(video.ContentLink);
                var host = new Uri(SiteDefinition.Current.SiteUrl, urlVideo).Host;

                var videoContent = new VideoContentModel
                {
                    Id = video.ContentLink.ID,
                    Name = fileName,
                    Type = video.ContentTypeName(),
                    FileExtension = fileExtension,
                    UploadBy = video.CreatedBy,
                    UploadedDate = publishedDate,
                    Url = PageEditing.GetEditUrl(video.ContentLink),
                    Site = host
                };

                listVideoContents.Add(videoContent);
            }
        }
        return listVideoContents;
    }


    private List<ContentReference> GetQbankAssetFolderReferences()
    {
        var folderModels = new List<ContentReference>();

        var availableSites = _siteDefinitionRepository.List();

        foreach (var siteDefinition in availableSites)
        {
            if (!_contentRepository.TryGet(siteDefinition.StartPage, out StartPage startPage)) continue;

            if (startPage == null) continue;

            var siteSettingsPage = _contentRepository.GetChildren<SiteSettingsPage>(startPage.ContentLink).FirstOrDefault();
            if (siteSettingsPage == null) continue;

            var settingsAvailable = VerifySettings(siteSettingsPage);
            if (!settingsAvailable) continue;

            folderModels.Add(siteSettingsPage.QbankContainer);
        }
        return folderModels;
    }

    private IEnumerable<IQBankEpiMedia> GetVideosInAsset(ContentReference assetReference)
    {
        var descendentIds = _contentRepository.GetDescendents(assetReference);
        foreach (var descendentId in descendentIds)
        {
            if (!_contentRepository.TryGet(descendentId, out IQBankEpiMedia content)) continue;
            if (content is not { MediaType: MediaType.Video }) continue;

            var referenceInformations = _contentRepository.GetReferencesToContent(descendentId, false);

            // if have links refer then continue
            if (referenceInformations.Any()) continue;
            yield return content;
        }
    }

    public bool VerifySettings(SiteSettingsPage siteSettingsPage)
    {
        return siteSettingsPage != null
               && !ContentReference.IsNullOrEmpty(siteSettingsPage.QbankContainer)
               && siteSettingsPage.QbankContainer != ContentReference.EmptyReference
               && _contentRepository.TryGet(siteSettingsPage.QbankContainer, out ContentFolder _);
    }

    public async Task DeleteVideosAsync(IEnumerable<int> ids, CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo)
    {
        if (actionRequesterInfo == null)
        {
            throw new ArgumentNullException("DeleteVideosRequesterInfo");
        }

        var jobStartedAtUtc = DateTime.UtcNow;
        var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
        var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
        await using (var stream = blob.OpenWrite())
        {
            await using StreamWriter writer = new(stream);
            // headers
            await writer.WriteLineAsync("ID,Name,Type,File Extension,Picked By,Picked Date,Edit Link,Site");
            try
            {
                foreach (var id in ids)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    var videoReference = new ContentReference(id);

                    if (!_contentRepository.TryGet(videoReference, out IQBankEpiMedia content)) continue;
                    if (content is not { MediaType: MediaType.Video }) continue;

                    var iContentVideo = content as IContent;
                    var publishedDate = iContentVideo.GetStartPublish();
                    var fileName = ((MediaData)iContentVideo).RouteSegment.Replace(',', '_');
                    var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                    var urlVideo = UrlResolver.Current.GetUrl(videoReference);
                    var host = new Uri(SiteDefinition.Current.SiteUrl, urlVideo).Host;

                    var videoContent = new VideoContentModel
                    {
                        Id = iContentVideo.ContentLink.ID,
                        Name = fileName,
                        Type = iContentVideo.ContentTypeName(),
                        FileExtension = fileExtension,
                        UploadBy = content.CreatedBy,
                        UploadedDate = publishedDate,
                        Url = PageEditing.GetEditUrl(videoReference),
                        Site = host
                    };

                    _contentRepository.Delete(videoReference, false, AccessLevel.NoAccess);

                    await writer.WriteLineAsync($"{videoContent.Id},{videoContent.Name},{videoContent.Type},{videoContent.FileExtension},{videoContent.UploadBy},{videoContent.UploadedDate},https://{actionRequesterInfo.RequestFromHost}{videoContent.Url},{videoContent.Site}");
                }
            }
            catch (Exception ex)
            {
                await writer.WriteLineAsync($"Some errors occurred. '{ex.Message}'");
            }
        }

        var reportDownloadUrl = $"https://{actionRequesterInfo.RequestFromHost}/CleanUpNonCompliantMedia/DownloadReport?blobId={blob.ID}";
        var jobFinishedAtUtc = DateTime.UtcNow;
        const string lineBreak = "<br/><br/>";
        await _mailService.SendAsync(new MailRequest
        {
            ToEmail = actionRequesterInfo.Email,
            Subject = "[Cleanup Videos Manager] Delete all videos without references",
            Body = $"Hello {actionRequesterInfo.DisplayName},"
            + lineBreak

            + "Your request to delete all videos without reference in Qbank assets has been completed."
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


}