using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Editor;
using EPiServer.Find.Cms;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;

namespace Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Helpers;

[ServiceConfiguration(typeof(IHelper))]
public class Helper : IHelper
{
    private readonly IContentRepository _contentRepository;
    private static readonly Guid BlobContainerGuid = new("A41BE6EA-AB00-4165-AE20-67B32AD2A13A");
    private readonly IBlobFactory _blobFactory;
    private readonly IMailService _mailService;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IContentModelUsage _contentModelUsage;

    public Helper(IContentRepository contentRepository,
                  IBlobFactory blobFactory,
                  IMailService mailService,
                  IContentTypeRepository contentTypeRepository,
                  IContentModelUsage contentModelUsage)
    {
        _contentRepository = contentRepository;
        _blobFactory = blobFactory;
        _mailService = mailService;
        _contentTypeRepository = contentTypeRepository;
        _contentModelUsage = contentModelUsage;
    }



    public IEnumerable<MediaContentModel> GetFilesUploadedViaForms(out int totalFiles, bool isGetAll = true)
    {
        var listFilesContents = new List<MediaContentModel>();

        var listValidIds = GetValidFolderIds();

        var allUploadedFiles = new List<MediaData>();

        foreach (var validId in listValidIds)
        {
            var folderReference = new ContentReference(validId);
            var listUploadedFiles = _contentRepository.GetChildren<MediaData>(folderReference);
            allUploadedFiles.AddRange(listUploadedFiles);
        }

        var realAllUploadedFiles = new List<MediaData>();
        foreach (var media in allUploadedFiles)
        {
            var fileName = media.RouteSegment.Replace(',', '_');
            if (!IsFileUploadedViaForm(fileName)) continue;
            realAllUploadedFiles.Add(media);
        }

        totalFiles = realAllUploadedFiles.Count;

        if (!isGetAll && totalFiles > 200)
        {
            realAllUploadedFiles = realAllUploadedFiles.Take(200).ToList();
        }

        foreach (var media in realAllUploadedFiles)
        {
            var urlMedia = UrlResolver.Current.GetUrl(media.ContentLink);

            var publishedDate = media.GetStartPublish();
            var fileName = media.RouteSegment.Replace(',', '_');
            var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
            var host = new Uri(SiteDefinition.Current.SiteUrl, urlMedia).Host;

            var fileContent = new MediaContentModel
            {
                Id = media.ContentLink.ID,
                Name = fileName,
                Type = media.ContentTypeName(),
                FileExtension = fileExtension,
                UploadBy = media.CreatedBy,
                UploadedDate = publishedDate,
                EditLink = PageEditing.GetEditUrl(media.ContentLink),
                Link = urlMedia,
                Site = host
            };

            listFilesContents.Add(fileContent);
        }

        return listFilesContents;
    }

    private List<int> GetValidFolderIds()
    {
        // get all usages of ContentFolder, including versions
        var contentType = _contentTypeRepository.Load<ContentFolder>();
        var contentUsages = _contentModelUsage.ListContentOfContentType(contentType);
        var detectedString = "Uploaded Files";
        var lstFoldersIds = new List<int>();
        foreach (var contentUsage in contentUsages)
        {
            if (contentUsage.Name.Equals(detectedString))
            {
                lstFoldersIds.Add(contentUsage.ContentLink.ID);
            }
        }

        var listIdsDistinct = lstFoldersIds.Distinct().ToList();
        var listValidIds = ListValidIdsFolder(listIdsDistinct);

        return listValidIds;
    }

    private bool IsFolderUploadOfForm(int folderId)
    {
        var folderReference = new ContentReference(folderId);
        var ancestors = _contentRepository.GetAncestors(folderReference);
        var parent = ancestors.FirstOrDefault();
        return parent is ContentAssetFolder;
    }

    private List<int> ListValidIdsFolder(IEnumerable<int> folderIds)
    {
        return folderIds.Where(IsFolderUploadOfForm).ToList();
    }

    public async Task DeleteMediasAsync(IEnumerable<int> ids, CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo)
    {
        if (actionRequesterInfo == null)
        {
            throw new ArgumentNullException("DeleteFilesRequesterInfo");
        }

        var jobStartedAtUtc = DateTime.UtcNow;
        var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
        var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
        await using (var stream = blob.OpenWrite())
        {
            await using StreamWriter writer = new(stream);
            // headers
            await writer.WriteLineAsync("ID,Name,Type,File Extension,Uploaded By,Uploaded Date,Edit Link,Link,Site");
            try
            {
                foreach (var id in ids)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    var mediaReference = new ContentReference(id);

                    if (!_contentRepository.TryGet(mediaReference, out MediaData content)) continue;

                    var iContentMediaData = content as IContent;
                    var publishedDate = iContentMediaData.GetStartPublish();
                    var fileName = content.RouteSegment.Replace(',', '_');
                    var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                    var urlMedia = UrlResolver.Current.GetUrl(mediaReference);
                    var host = new Uri(SiteDefinition.Current.SiteUrl, urlMedia).Host;

                    var mediaContent = new MediaContentModel
                    {
                        Id = iContentMediaData.ContentLink.ID,
                        Name = fileName,
                        Type = iContentMediaData.ContentTypeName(),
                        FileExtension = fileExtension,
                        UploadBy = content.CreatedBy,
                        UploadedDate = publishedDate,
                        EditLink = PageEditing.GetEditUrl(mediaReference),
                        Link = UrlResolver.Current.GetUrl(mediaReference),
                        Site = host
                    };

                    try
                    {
                        _contentRepository.Delete(mediaReference, false, AccessLevel.NoAccess);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    await writer.WriteLineAsync($"{mediaContent.Id},{mediaContent.Name},{mediaContent.Type},{mediaContent.FileExtension},{mediaContent.UploadBy},{mediaContent.UploadedDate},https://{actionRequesterInfo.RequestFromHost}{mediaContent.EditLink},{mediaContent.Link},{mediaContent.Site}");
                }
            }
            catch (Exception ex)
            {
                await writer.WriteLineAsync($"Some errors occurred. '{ex.Message}'");
            }
        }

        var reportDownloadUrl = $"https://{actionRequesterInfo.RequestFromHost}/CleanFilesUploadedViaForms/DownloadReport?blobId={blob.ID}";
        var jobFinishedAtUtc = DateTime.UtcNow;
        const string lineBreak = "<br/><br/>";
        await _mailService.SendAsync(new MailRequest
        {
            ToEmail = actionRequesterInfo.Email,
            Subject = "[Clean Files Manager] Delete Files Uploaded Via Forms",
            Body = $"Hello {actionRequesterInfo.DisplayName},"
            + lineBreak

            + "Your request to Delete Files Uploaded Via Forms has been completed."
            + lineBreak

            + $"Job started at {jobStartedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
            + lineBreak

            + $"Job {(cancellationToken.IsCancellationRequested ? "is cancelled" : "finished")} at {jobFinishedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
            + lineBreak

            + $"You can download the detailed log here: <a href='{reportDownloadUrl}'>{reportDownloadUrl}</a>.",
        });
    }

    public async Task ExportAll(CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo)
    {

        if (actionRequesterInfo == null)
        {
            throw new ArgumentNullException("ExportAllFilesRequesterInfo");
        }

        var jobStartedAtUtc = DateTime.UtcNow;
        var blobContainer = Blob.GetContainerIdentifier(BlobContainerGuid);
        var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
        await using (var stream = blob.OpenWrite())
        {
            await using StreamWriter writer = new(stream);
            // headers
            await writer.WriteLineAsync("ID,Name,Type,File Extension,Uploaded By,Uploaded Date,Edit Link,Link,Site");
            try
            {
                var allMediasUploadedViaForm = GetFilesUploadedViaForms(out int totalFiles);

                foreach (var mediaContent in allMediasUploadedViaForm)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    await writer.WriteLineAsync(
                      $"{mediaContent.Id},{mediaContent.Name},{mediaContent.Type},{mediaContent.FileExtension},{mediaContent.UploadBy},{mediaContent.UploadedDate},https://{actionRequesterInfo.RequestFromHost}{mediaContent.EditLink},{mediaContent.Link},{mediaContent.Site}");
                }
            }
            catch (Exception ex)
            {
                await writer.WriteLineAsync($"Some errors occurred. '{ex.Message}'");
            }

        }
        var reportDownloadUrl = $"https://{actionRequesterInfo.RequestFromHost}/CleanFilesUploadedViaForms/DownloadReport?blobId={blob.ID}";
        var jobFinishedAtUtc = DateTime.UtcNow;
        const string lineBreak = "<br/><br/>";
        await _mailService.SendAsync(new MailRequest
        {
            ToEmail = actionRequesterInfo.Email,
            Subject = "[Export Files Manager] Export All Files Uploaded Via Forms",
            Body = $"Hello {actionRequesterInfo.DisplayName},"
                   + lineBreak

                   + "Your request to Export All Files Uploaded Via Forms has been completed."
                   + lineBreak

                   + $"Job started at {jobStartedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                   + lineBreak

                   + $"Job {(cancellationToken.IsCancellationRequested ? "is cancelled" : "finished")} at {jobFinishedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                   + lineBreak

                   + $"You can download the detailed log here: <a href='{reportDownloadUrl}'>{reportDownloadUrl}</a>.",
        });
    }
    private bool IsFileUploadedViaForm(string fileName)
    {
        fileName = fileName.Trim();
        var index1 = fileName.LastIndexOf("_", StringComparison.Ordinal);
        var index2 = fileName.LastIndexOf(".", StringComparison.Ordinal);
        if (index2 - index1 < 19) return false;

        var endOfString = fileName.Substring(index1 + 1, index2 - index1 - 1);
        return endOfString.All(char.IsDigit);
    }

    public List<int> GetAllIds()
    {
        var listValidIds = GetValidFolderIds();

        var allUploadedFiles = new List<MediaData>();

        foreach (var validId in listValidIds)
        {
            var folderReference = new ContentReference(validId);
            var listUploadedFiles = _contentRepository.GetChildren<MediaData>(folderReference);
            allUploadedFiles.AddRange(listUploadedFiles);
        }

        var realAllUploadedFiles = new List<MediaData>();
        foreach (var media in allUploadedFiles)
        {
            var fileName = media.RouteSegment.Replace(',', '_');
            if (!IsFileUploadedViaForm(fileName)) continue;
            realAllUploadedFiles.Add(media);
        }

        return realAllUploadedFiles.Select(file => file.ContentLink.ID).ToList();
    }

    public Stream DownloadReport(Uri blobId)
    {
        var blob = _blobFactory.GetBlob(blobId);
        var readStream = blob?.OpenRead();
        return readStream;
    }
}