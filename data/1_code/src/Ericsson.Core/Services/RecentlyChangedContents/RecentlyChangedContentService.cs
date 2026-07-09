#nullable enable
using AutoMapper;
using EPiServer.Core;
using EPiServer.Logging;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.Dds.RecentlyChangedContents;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;
using Ericsson.Core.Services.Interfaces.Repository.RecentlyChangedContents;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;

namespace Ericsson.Core.Services.RecentlyChangedContents
{
    public class RecentlyChangedContentService : IRecentlyChangedContentService
    {
        private readonly IRecentlyChangedContentWriteRepository _recentlyChangedContentWriteRepository;
        private readonly IRecentlyChangedContentReadRepository _recentlyChangedContentReadRepository;
        private readonly IMapper _mapper;
        private readonly ILogger _logger = LogManager.GetLogger(typeof(RecentlyChangedContentService));
        protected readonly RecentlyChangedContentsDdsSettings ContentSettings;
        private readonly IContentRepository _contentRepository;


        public RecentlyChangedContentService(
            IRecentlyChangedContentWriteRepository recentlyChangedContentWriteRepository,
            IRecentlyChangedContentReadRepository recentlyChangedContentReadRepository,
            IRecentlyChangedDdsService recentlyChangedDdsService, IMapper mapper, IContentRepository contentRepository)
        {
            _recentlyChangedContentWriteRepository = recentlyChangedContentWriteRepository;
            _recentlyChangedContentReadRepository = recentlyChangedContentReadRepository;
            ContentSettings = recentlyChangedDdsService.GetOrCreateSetting();
            _mapper = mapper;
            _contentRepository = contentRepository;
        }

        public Task AppendChangedContentsAsync(IList<IContent> contents, ContentEventType contentEventType,
            ContentDeviceType contentDevice,
            DateTime savedTime, CancellationToken cancellationToken = default)
        {
            try
            {
                if (ContentSettings.IsDisabled)
                {
                    return Task.CompletedTask;
                }

                if (!EventTypeIsEnable(contentEventType))
                {
                    return Task.CompletedTask;
                }

                if (ContentSettings.EnableDeviceTypes?.Contains(contentDevice) != true)
                {
                    return Task.CompletedTask;
                }

                var addContents = contents.Select(content =>
                    {
                        var changeTrackable = content as IChangeTrackable;
                        var lastModifiedDateUtc = changeTrackable!.Saved.ToUniversalTime();

                        var contentSaved =
                            RecentlyChangedContentWriteModel.FromContent(content, contentEventType, contentDevice,
                                savedTime, lastModifiedDateUtc, changeTrackable.ChangedBy);
                        return _mapper.Map<RecentlyChangedContent>(contentSaved);
                    }
                ).ToList();

                return _recentlyChangedContentWriteRepository.AddChangedContentsAsync(addContents, cancellationToken);
            }
            catch (Exception e)
            {
                _logger.Error("append changed contents async error", e);
                return Task.CompletedTask;
            }
        }

        public Task AppendChangedContentAsync(IContent content, ContentEventType contentEventType,
            ContentDeviceType deviceType,
            DateTime savedTime,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (ContentSettings.IsDisabled)
                {
                    return Task.CompletedTask;
                }

                if (!EventTypeIsEnable(contentEventType))
                {
                    return Task.CompletedTask;
                }

                if (!DeviceTypeIsEnable(deviceType))
                {
                    return Task.CompletedTask;
                }

                var addContents = new List<RecentlyChangedContent>();
                switch (content)
                {
                    case BlockData blockContent:
                    {
                        var contents = new List<PageData>();
                        var blockChangeTrackable = blockContent as IChangeTrackable;
                        var lastModifiedDateUtc = blockChangeTrackable!.Saved.ToUniversalTime();
                        var modifiedBlockId = content.ContentLink.ToString();

                        _contentRepository.GetPageReferences(blockContent, ref contents);
                        addContents = contents.Select(_ =>
                            {
                                var latestPublishedContent = _.LoadLatestPublishedContent();
                                var contentSaved =
                                    RecentlyChangedContentWriteModel.FromContent(latestPublishedContent,
                                        contentEventType, deviceType, savedTime, lastModifiedDateUtc,
                                        blockChangeTrackable.ChangedBy, modifiedBlockId);

                                return _mapper.Map<RecentlyChangedContent>(contentSaved);
                            }
                        ).ToList();
                        break;
                    }
                    case PublicContentPage page:
                    {
                        var lastModifiedDateUtc = page.Saved.ToUniversalTime();
                        var contentSaved =
                            RecentlyChangedContentWriteModel.FromContent(content, contentEventType, deviceType,
                                savedTime, lastModifiedDateUtc, page.ChangedBy);

                        var addedContent = _mapper.Map<RecentlyChangedContent>(contentSaved);

                        addContents = new List<RecentlyChangedContent>
                        {
                            addedContent
                        };
                        break;
                    }
                }

                return _recentlyChangedContentWriteRepository.AddChangedContentsAsync(addContents, cancellationToken);
            }
            catch (Exception e)
            {
                _logger.Error("append changed content async error", e);
                return Task.CompletedTask;
            }
        }

        public async Task<IList<RecentlyChangedContentReadModel>> GetChangedContentsAsync(IEnumerable<long> ids,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var contents = await _recentlyChangedContentReadRepository.GetChangedContentsAsync(
                    _ => ids.Contains(_.Id),
                    cancellationToken);

                return _mapper.Map<IList<RecentlyChangedContentReadModel>>(contents);
            }
            catch (Exception e)
            {
                _logger.Error($"Get contents error {JsonConvert.SerializeObject(ids)}", e);
                return new List<RecentlyChangedContentReadModel>(0);
            }
        }


        public async Task<IList<RecentlyChangedContentReadModel>> GetChangedContentsAsync(DateTime? from, DateTime? to,
            ContentEventType? contentEventType = null,
            ContentDeviceType? contentDeviceType = null,
            string? languageCode = null, string? editBy = null,
            string? contentId = null, CancellationToken cancellationToken = default)
        {
            var contents = await _recentlyChangedContentReadRepository.GetChangedContentsAsync(from, to,
                contentEventType, contentDeviceType, languageCode, editBy, contentId, cancellationToken);

            return contents.Select(c => _mapper.Map<RecentlyChangedContentReadModel>(c)).ToList();
        }

        public Task<int> RemoveChangedContentsAsync(DateTime? from = null, DateTime? to = null,
            ContentEventType? contentEventType = null,
            ContentDeviceType? contentDeviceType = null, CancellationToken cancellationToken = default)
        {
            return _recentlyChangedContentWriteRepository.RemoveChangedContentsAsync(
                item => from < item.CreatedAtUtc && item.CreatedAtUtc < to, cancellationToken);
        }

        public Task<int> RemoveChangedContentsAsync(ICollection<long> deleteIds,
            CancellationToken cancellationToken = default)
        {
            return !deleteIds.Any()
                ? Task.FromResult(0)
                : _recentlyChangedContentWriteRepository.RemoveChangedContentsAsync(deleteIds, cancellationToken);
        }

        #region Private func

        private bool EventTypeIsEnable(ContentEventType contentEventType)
        {
            return ContentSettings.EnableEventTypes?.Contains(contentEventType) == true;
        }

        private bool DeviceTypeIsEnable(ContentDeviceType contentDeviceType)
        {
            return ContentSettings.EnableDeviceTypes?.Contains(contentDeviceType) == true;
        }

        public static ContentDeviceType GetDeviceType(HttpContext? context)
        {
            if (context?.Request != null)
            {
                if (context.Request.Headers.TryGetValue(Global.RequestDevice, out var device) &&
                    Enum.TryParse(device, out ContentDeviceType contentDeviceType))
                {
                    return contentDeviceType;
                }

                return ContentDeviceType.Client;
            }

            return ContentDeviceType.System;
        }

        #endregion

        public static IList<UpdateModifiedDateInfo> GetPagesInfo(IList<RecentlyChangedContentReadModel> contents)
        {
            var contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            var updateContents = new List<UpdateModifiedDateInfo>();
            var contentLinksByLanguage = contents.OrderByDescending(_ => _.CreatedAtUtc)
                .GroupBy(item => item.LanguageCode).ToList();
            contentLinksByLanguage.ForEach(contentLinkByLang =>
            {
                // only get latest version of each published content
                var contentLinksOfLastPublished = contentLinkByLang.GroupBy(_ => _.ContentLink.ID)
                    .Where(_ => _.Any())
                    .Select(_ => _.MaxBy(c => c.CreatedAtUtc))
                    .Select(_ => _!.ContentLink);
                var currentFetchedLang = new CultureInfo(contentLinkByLang.Key);

                var pages = contentRepository
                    .GetItems(contentLinksOfLastPublished, currentFetchedLang)
                    .OfType<PublicContentPage>()
                    // only update published content
                    .Where(_ => _.IsContentPublished())
                    .DistinctBy(_ => _.ContentLink.ID)
                    .Select(page =>
                    {
                        // looking back the content from recently changed contents to getting its real modified date time
                        var updateDbInfo = contentLinkByLang.FirstOrDefault(recentChangedContent =>
                            recentChangedContent.ContentLink.ID == page.ContentLink.ID);
                        var updateContent = new UpdateModifiedDateInfo
                        {
                            Id = updateDbInfo?.Id ?? 0,
                            ModifiedDateUtc = updateDbInfo?.LastModifiedDateUtc ?? DateTime.MinValue,
                            VersionSavedTimeUtc = updateDbInfo?.VersionSavedTimeUtc ?? DateTime.MinValue,
                            UpdatePage = page,
                            ModifiedBlockId = updateDbInfo?.ModifiedBlockId
                        };

                        return updateContent;
                    });

                updateContents.AddRange(pages);
            });

            return updateContents;
        }
    }
}