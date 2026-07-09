using System.Data;
using Ericsson.Application.Contracts.DatabaseExecutor.KalturaVideo;
using Ericsson.Application.Contracts.DatabaseExecutor.LinkStatus;
using Ericsson.Application.Contracts.DatabaseExecutor.MediaData;
using Ericsson.Application.Contracts.DatabaseExecutor.OrphanPages;
using Ericsson.Application.Contracts.DatabaseExecutor.ReferencedContentResolver;
using Ericsson.Application.Contracts.DatabaseExecutor.ScheduledJobLog;
using Ericsson.Application.Contracts.Dtos;

namespace Ericsson.Application.Contracts.DatabaseExecutor;

public interface IDatabaseExecutorService
{
    List<KalturaVideoDto> GetAllKalturaVideos();
    
    List<ScheduledJobLogDto> GetFailedJobs(DateTime from, DateTime to);
    
    DateTime GetLastSuccessfulJobExecutionTime(Guid jobId);
    
    UnusedMediaDto GetUnusedReferenceMedia(string mediaTypeIds, int globalBlockFolderId, string? searchQuery = null, int pageNumber = 1, int pageSize = 10);
    
    PagedResultDto<SoftLinkDto> GetRecycleBrokenLinks(List<int> excludedIds, int skipCount = 0, int maxResults = 10);

    PagedResultDto<SoftLinkDto> GetBrokenLinks(BrokenLinkListFilterDto input);
    
    List<BrokenLinkContentReferenceDto> GetContentReferencesForBrokenLinks(string brokenLink, int rootPageId);

    List<int> GetAllHttpStatusCode();
    
    int DeleteEricssonLog(long[] ids);
    
    bool DeletePrioritizedLandingPages(DataTable data);

    List<ContentSoftLinkDto> GetReferencesInContentSoftLinkByExternalUrl(string url, int? rootId);

    List<ContentSoftLinkDto> GetReferencesInContentPropertyByExternalUrl(string url, int? rootId, List<int> propertyTypeIds);

    List<ContentSoftLinkDto> GetRelatedInformationInPropertyList(Guid contentPropertyId, List<int> propertyDefinitionIds);
    
    List<ReferenceInformationDto> GetReferencesToContentInSoftLinkForEriRelatedLinkService(string? rootPath, IList<int>? contentTypeIds);
    
    List<RelatedInfoDto> GetRelatedContentsInPropertyListsForEriRelatedLinkService(string? contentTreeStructure,
        IList<int>? contentTypeIds, IList<int>? propertyDefinitionIds);
    
    List<RelatedInfoDto> GetReferencesInPropertyListsForEriRelatedLinkService(int contentId, IList<int> propertyDefinitionIds);

    List<ContentSummaryInfoDto> GetDescendantShortInfoForEriRelatedLinkService(string? rootPath,
        IList<int>? contentTypeIds);
}