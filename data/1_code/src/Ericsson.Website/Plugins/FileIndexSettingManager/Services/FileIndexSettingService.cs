using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Editor;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Website.Plugins.FileIndexSettingManager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Ericsson.Core.Global;

namespace Ericsson.Website.Plugins.FileIndexSettingManager.Services
{
    public class FileIndexSettingService : IFileIndexSettingService
    {
        private readonly IContentRepository _contentRepository;

        private static readonly Guid _blobContainerGuid = new("b89c641c-5791-435b-b312-cae97841d11b");
        private static readonly List<string> _indexableMimeTypes = Core.Global.FileIndexSetting.IndexableExtensions
                .Select(MimeTypeHelper.GetMimeTypeForFileExtension)
                .ToList();
        private readonly ContentAssetHelper _contentAssetHelper;
        private readonly IBlobFactory _blobFactory;
        private readonly IContentLoader _contentLoader;
        private readonly IMailService _mailService;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _contentModelUsage;

        public FileIndexSettingService(
            IContentRepository contentRepository,
            ContentAssetHelper contentAssetHelper,
            IBlobFactory blobFactory,
            IContentLoader contentLoader,
            IMailService mailService,
            IContentTypeRepository contentTypeRepository,
            IContentModelUsage contentModelUsage)
        {
            _contentRepository = contentRepository;
            _contentAssetHelper = contentAssetHelper;
            _blobFactory = blobFactory;
            _contentLoader = contentLoader;
            _mailService = mailService;
            _contentTypeRepository = contentTypeRepository;
            _contentModelUsage = contentModelUsage;
        }

        public List<AssetInfoReadModel> GetAssetInfo(GetAssetInfoRequestModel model)
        {
            ContentReference rootReference = new ContentReference(model.RootId);
            LocalContent rootContent = GetLocalContentData(rootReference);
            int maximumResultCount = Core.Global.FileIndexSetting.MaxSearchFileCount + 1;
            IEnumerable<IMediaSearchEngineSetting> assetInfos;
            switch (rootContent.Type)
            {
                case LocalContentType.Block: // Search for media in For this block folder
                case LocalContentType.Page: // search for media in For this page folder
                    ContentAssetFolder assetFolder = _contentAssetHelper.GetOrCreateAssetFolder((rootContent.ContentData as IContent).ContentLink);
                    assetInfos = GetIndexableDescendents(assetFolder.ContentLink);
                    break;

                case LocalContentType.Media:
                    IMediaSearchEngineSetting rootData = rootContent.ContentData as IMediaSearchEngineSetting;
                    assetInfos = _indexableMimeTypes.Contains(rootData.MimeType)
                        ? new List<IMediaSearchEngineSetting>() { rootData } // return the media itself if it's indexable
                        : new List<IMediaSearchEngineSetting>();
                    break;

                case LocalContentType.Folder: // Search for media under this folder
                    assetInfos = model.AlsoSearchInSubfolders
                        ? GetIndexableDescendents(rootReference)
                        : _contentLoader.GetChildren<IMediaSearchEngineSetting>(rootReference).Where(x => _indexableMimeTypes.Contains(x.MimeType));
                    break;

                default:
                    throw new NotImplementedException();
            }

            return assetInfos
                .Take(maximumResultCount)
                .Select(asset => new AssetInfoReadModel(asset)
                {
                    Url = PageEditing.GetEditUrl(asset.ContentLink),
                })
                .ToList();
        }

        private IEnumerable<IMediaSearchEngineSetting> GetIndexableDescendents(ContentReference rootReference)
        {
            IEnumerable<ContentReference> descendentIds = _contentLoader.GetDescendents(rootReference);
            foreach (ContentReference descendentId in descendentIds)
            {
                if (_contentLoader.TryGet(descendentId, out IMediaSearchEngineSetting content) && _indexableMimeTypes.Contains(content.MimeType))
                {
                    yield return content;
                }
            }
        }

        public void UpdateIndexValue(UpdateFileIndexValueRequestModel model)
        {
            foreach (int contentId in model.AffectedFileIds)
            {
                var contentRef = new ContentReference(contentId);
                IMediaSearchEngineSetting media = _contentRepository.Get<IMediaSearchEngineSetting>(contentRef);
                if (!_indexableMimeTypes.Contains(media.MimeType))
                {
                    continue;
                }

                var cloned = media.CreateWritableClone() as IMediaSearchEngineSetting;
                cloned.SearchEngineVisibility = model.NewIndexValue;
                cloned.ChangedBy = model.UpdatedBy;
                _contentRepository.Save(cloned, SaveAction.Patch, AccessLevel.NoAccess);
            }
        }

        private LocalContent GetLocalContentData(ContentReference contentReference)
        {
            if (_contentLoader.TryGet<IContent>(contentReference, out var content))
            {
                if (content is BlockData blockData)
                {
                    return new LocalContent
                    {
                        Type = LocalContentType.Block,
                        ContentData = blockData,
                    };
                }

                if (content is MediaData mediaData)
                {
                    return new LocalContent
                    {
                        Type = LocalContentType.Media,
                        ContentData = mediaData,
                    };
                }

                if (content is PageData pageData)
                {
                    return new LocalContent
                    {
                        Type = LocalContentType.Page,
                        ContentData = pageData,
                    };
                }

                if (content is ContentFolder folderData)
                {
                    return new LocalContent
                    {
                        Type = LocalContentType.Folder,
                        ContentData = folderData,
                    };
                }
            }

            throw new NotImplementedException("Unknown content type.");
        }

        /// <summary>
        /// This job takes long time to run so it should always be run in a background thread. Do action and write log to a blob file then send a notification to requester's email.
        /// </summary>
        /// <returns>Report download url.</returns>
        public async Task ExportAllIndexableAssetsAsync(CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo)
        {
            if (actionRequesterInfo == null)
            {
                throw new ArgumentNullException("exportRequesterInfo");
            }

            DateTime jobStartedAtUtc = DateTime.UtcNow;
            Uri blobContainer = Blob.GetContainerIdentifier(_blobContainerGuid);
            Blob blob = _blobFactory.CreateBlob(blobContainer, ".csv");
            using (Stream stream = blob.OpenWrite())
            {
                using (StreamWriter writer = new(stream))
                {
                    // headers
                    await writer.WriteLineAsync($"Content ID,File Name,File Extension,EditUrl,Current Index Setting");
                    try
                    {
                        IEnumerable<IMediaSearchEngineSetting> indexableAssets = GetAllIndexableAssets();
                        foreach (IMediaSearchEngineSetting content in indexableAssets)
                        {
                            if (cancellationToken.IsCancellationRequested)
                            {
                                break;
                            }

                            string fileName = ((MediaData)content).RouteSegment.Replace(',', '_');
                            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                            await writer.WriteLineAsync($"{content.ContentLink.ID},{fileName},{fileExtension},https://{actionRequesterInfo.RequestFromHost}{PageEditing.GetEditUrl(content.ContentLink)},{content.SearchEngineVisibility?.Replace(',', '_')}");
                        };
                    }
                    catch (Exception ex)
                    {
                        await writer.WriteLineAsync($"Some errors occurred. '{ex.Message}'");
                    }
                }
            }

            string reportDownloadUrl = $"https://{actionRequesterInfo.RequestFromHost}/FileIndexSettingManager/DownloadReport?blobId={blob.ID}";
            DateTime jobFinishedAtUtc = DateTime.UtcNow;
            const string lineBreak = "<br/><br/>";
            await _mailService.SendAsync(new MailRequest
            {
                ToEmail = actionRequesterInfo.Email,
                Subject = "[File Index Setting Manager] All indexable files",
                Body = $"Hello {actionRequesterInfo.DisplayName},"
                + lineBreak

                + "Your request to export all indexable assets has been completed."
                + lineBreak

                + $"Job started at {jobStartedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                + lineBreak

                + $"Job {(cancellationToken.IsCancellationRequested ? "is cancelled" : "finished")} at {jobFinishedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                + lineBreak

                + $"You can download the detailed log here: <a href='{reportDownloadUrl}'>{reportDownloadUrl}</a>.",
            });
        }

        private IEnumerable<IMediaSearchEngineSetting> GetAllIndexableAssets()
        {
            IEnumerable<ContentReference> pdfReferences = _contentModelUsage
                                        .ListContentOfContentType(_contentTypeRepository.Load<PdfFile>())
                                        .Select(x => x.ContentLink.ToReferenceWithoutVersion())
                                        .Distinct();

            IEnumerable<ContentReference> officeReferences = _contentModelUsage
                .ListContentOfContentType(_contentTypeRepository.Load<OfficeFile>())
                .Select(x => x.ContentLink.ToReferenceWithoutVersion())
                .Distinct();

            IEnumerable<ContentReference> imageReferences = _contentModelUsage
                .ListContentOfContentType(_contentTypeRepository.Load<ImageFile>())
                .Select(x => x.ContentLink.ToReferenceWithoutVersion())
                .Distinct();

            IEnumerable<IMediaSearchEngineSetting> indexableAssets = Enumerable.Empty<IMediaSearchEngineSetting>()
                .Union(pdfReferences.Select(x => _contentLoader.Get<IMediaSearchEngineSetting>(x)))
                .Union(officeReferences.Select(x => _contentLoader.Get<IMediaSearchEngineSetting>(x)))
                .Union(imageReferences.Select(x => _contentLoader.Get<IMediaSearchEngineSetting>(x)))
                .Where(x => x != null);
            return indexableAssets;
        }

        private IEnumerable<IMediaSearchEngineSetting> GetAllIndexableAssetsForEditing()
        {
            IEnumerable<ContentReference> pdfReferences = _contentModelUsage
                                        .ListContentOfContentType(_contentTypeRepository.Load<PdfFile>())
                                        .Select(x => x.ContentLink.ToReferenceWithoutVersion())
                                        .Distinct();

            IEnumerable<ContentReference> officeReferences = _contentModelUsage
                .ListContentOfContentType(_contentTypeRepository.Load<OfficeFile>())
                .Select(x => x.ContentLink.ToReferenceWithoutVersion())
                .Distinct();

            IEnumerable<ContentReference> imageReferences = _contentModelUsage
                .ListContentOfContentType(_contentTypeRepository.Load<ImageFile>())
                .Select(x => x.ContentLink.ToReferenceWithoutVersion())
                .Distinct();

            IEnumerable<IMediaSearchEngineSetting> indexableAssets = Enumerable.Empty<IMediaSearchEngineSetting>()
                .Union(pdfReferences.Select(x => _contentRepository.Get<IMediaSearchEngineSetting>(x)))
                .Union(officeReferences.Select(x => _contentRepository.Get<IMediaSearchEngineSetting>(x)))
                .Union(imageReferences.Select(x => _contentRepository.Get<IMediaSearchEngineSetting>(x)))
                .Where(x => x != null);
            return indexableAssets;
        }

        public Stream DownloadReport(Uri blobId)
        {
            Blob blob = _blobFactory.GetBlob(blobId);
            if (blob == null)
            {
                return null;
            }

            Stream readStream = blob.OpenRead();
            return readStream;
        }

        public void DeleteAllReports()
        {
            _blobFactory.Delete(Blob.GetContainerIdentifier(_blobContainerGuid));
        }

        /// <summary>
        /// This job takes long time to run so it should always be run in a background thread. Do action and write log to a blob file then send a notification to requester's email.
        /// </summary>
        /// <returns>Report download url.</returns>
        public async Task UpdateAllAssetsWithEmptyIndexSettingAsync(CancellationToken cancellationToken, ActionRequesterInfo actionRequesterInfo)
        {
            if (actionRequesterInfo == null)
            {
                throw new ArgumentNullException("exportRequesterInfo");
            }
            const string newIndexSetting = RobotConfiguration.NoindexNofollow;
            DateTime jobStartedAtUtc = DateTime.UtcNow;
            Uri blobContainer = Blob.GetContainerIdentifier(_blobContainerGuid);
            Blob blob = _blobFactory.CreateBlob(blobContainer, ".csv");
            using (Stream stream = blob.OpenWrite())
            {
                using (StreamWriter writer = new(stream))
                {
                    // headers
                    await writer.WriteLineAsync($"Content ID,File Name,File Extension,EditUrl,New Index Setting,Succeeded,Error");
                    try
                    {
                        IEnumerable<IMediaSearchEngineSetting> assetsWithEmptyIndexSettings = GetAllIndexableAssetsForEditing()
                            .Where(x => string.IsNullOrEmpty(x.SearchEngineVisibility));
                        foreach (IMediaSearchEngineSetting content in assetsWithEmptyIndexSettings)
                        {
                            if (cancellationToken.IsCancellationRequested)
                            {
                                break;
                            }

                            bool succeeded = false;
                            string errorMessage = string.Empty;
                            try
                            {
                                var cloned = content.CreateWritableClone() as IMediaSearchEngineSetting;
                                cloned.SearchEngineVisibility = newIndexSetting;
                                cloned.ChangedBy = actionRequesterInfo.Signum;
                                _contentRepository.Save(cloned, SaveAction.Patch, AccessLevel.NoAccess);
                                succeeded = true;
                            }
                            catch (Exception ex)
                            {
                                errorMessage = ex.Message;
                            }

                            string fileName = ((MediaData)content).RouteSegment.Replace(',', '_');
                            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                            await writer.WriteLineAsync($"{content.ContentLink.ID},{fileName},{fileExtension},https://{actionRequesterInfo.RequestFromHost}{PageEditing.GetEditUrl(content.ContentLink)},{newIndexSetting.Replace(',', '_')},{succeeded},\"{errorMessage}\"");
                        };
                    }
                    catch (Exception ex)
                    {
                        await writer.WriteLineAsync($"Some errors occurred. '{ex.Message}'");
                    }
                }
            }

            string reportDownloadUrl = $"https://{actionRequesterInfo.RequestFromHost}/FileIndexSettingManager/DownloadReport?blobId={blob.ID}";
            DateTime jobFinishedAtUtc = DateTime.UtcNow;
            const string lineBreak = "<br/><br/>";
            await _mailService.SendAsync(new MailRequest
            {
                ToEmail = actionRequesterInfo.Email,
                Subject = "[File Index Setting Manager] Updated assets",
                Body = $"Hello {actionRequesterInfo.DisplayName},"
                + lineBreak

                + "Your request to update all assets with empty index setting has been completed."
                + lineBreak

                + $"Job started at {jobStartedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                + lineBreak

                + $"Job {(cancellationToken.IsCancellationRequested ? "is cancelled" : "finished")} at {jobFinishedAtUtc:yyyy-MM-dd HH:mm:ss} UTC."
                + lineBreak
                + $"You can download the detailed log here: <a href='{reportDownloadUrl}'>{reportDownloadUrl}</a>.",
            });
        }

        private class LocalContent
        {
            public LocalContentType Type { get; set; }
            public ContentData ContentData { get; set; }
        }

        private enum LocalContentType
        {
            Block,
            Page,
            Media,
            Folder,
        }
    }
}