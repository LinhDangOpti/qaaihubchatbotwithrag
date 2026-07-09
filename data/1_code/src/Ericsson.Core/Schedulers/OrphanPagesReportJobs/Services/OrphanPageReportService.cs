using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core.Schedulers.OrphanPagesReportJobs.Models;
using Ericsson.Core.Services.EriRelatedLinkServices;

namespace Ericsson.Core.Schedulers.OrphanPagesReportJobs.Services;

public interface IOrphanPageReportService
{
    public OrphanReportResult GetAllOrphanPages(CancellationToken cancellationToken = default);
}

[ServiceConfiguration(typeof(IOrphanPageReportService), Lifecycle = ServiceInstanceScope.Scoped)]
public class OrphanPageReportService : IOrphanPageReportService
{
    private readonly IEriRelatedLinkService _eriRelatedLinkService;
    private readonly IContentTypeRepository _contentTypeRepository;

    private bool _isInitialized;
    private static readonly object Locker = new();

    private readonly List<int> _validPageTypeIds = new();
    private readonly List<int> _validBlockTypeIds = new();
    private readonly List<int> _validContentTypeIds = new();


    public OrphanPageReportService(IEriRelatedLinkService eriRelatedLinkService, IContentTypeRepository contentTypeRepository)
    {
        _eriRelatedLinkService = eriRelatedLinkService;
        _contentTypeRepository = contentTypeRepository;
        InitCommonInformation();
    }

    readonly List<Type> _ignoreTypes = new List<Type>()
    {
        // typeof(MenuItemPage),
        // typeof(MenuSubItemPage),
        // typeof(MenuPlaceholderPage),
        // typeof(PlaceholderPage),
    };

    public OrphanReportResult GetAllOrphanPages(CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine();
        Console.WriteLine("-----------Start GetAllOrphanPages----------");
        var functionStopwatch = Stopwatch.StartNew();

        var blocksSummaryInfo = new List<ContentSummaryInfo>();
        var pagesSummaryInfo = new List<ContentSummaryInfo>();
        PopulateContentInfo(pagesSummaryInfo, blocksSummaryInfo, cancellationToken);
        var contentsWithPathsToOtherPagesThroughSoftLink =
            GetContentsWithPathsToOtherPagesUsingSoftLink(pagesSummaryInfo, cancellationToken);

        var pageIdsDictionary = pagesSummaryInfo.ToDictionary(i => i.ContentLink, i => i);
        var blockIdsDictionary = blocksSummaryInfo.ToDictionary(i => i.ContentLink, i => i);
        var pagesSoftLinkRelatedInfo = new List<RelatedContentInfoData>();

        bool ContentIsPage(ContentReference contentReference)
        {
            return pageIdsDictionary.ContainsKey(contentReference);
        }

        foreach (var summaryInfo in pageIdsDictionary)
        {
            var pageRelatedInfo = new RelatedContentInfoData
            {
                ContentReference = summaryInfo.Key
            };
            if (contentsWithPathsToOtherPagesThroughSoftLink.TryGetValue(summaryInfo.Key, out var pathsToPages))
            {
                pageRelatedInfo.PathToPages = pathsToPages.Select(p => new PropertyInfo
                {
                    ContentReference = p,
                }).ToList();
            }

            pagesSoftLinkRelatedInfo.Add(pageRelatedInfo);
        }

        // filter all contents that has no owner level is page in soft links information: content area, content reference....
        var pagesHasNoSoftLinkReferTo = pagesSoftLinkRelatedInfo.Where(d => !d.HasPathToOtherPages).ToList();

        Console.WriteLine($"Total pagesHasNoSoftLinkReferTo {pagesHasNoSoftLinkReferTo.Count}");
        
        var relatedContentInfoInPropertyList =
            _eriRelatedLinkService.GetRelatedContentsInPropertyLists(ContentReference.RootPage)
                .OrderBy(i => i.OwnerContentReference).ToList();

        var contentsWithPathsToPagesInPropertyList = contentsWithPathsToOtherPagesThroughSoftLink
            .ToDictionary(p => p.Key, p =>
                new RelatedContentInfoData
                {
                    ContentReference = p.Key,
                    PathToPages = p.Value.Select(r => new PropertyInfo
                    {
                        ContentReference = r
                    }).ToList()
                });

        IList<PropertyInfo> FindPathsToOtherPageInPropertyList(ContentSummaryInfo contentInfo, List<PropertyInfo> paths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentPaths = paths.ToList();
            // if found current content paths, return immediately
            if (contentsWithPathsToPagesInPropertyList.TryGetValue(contentInfo.ContentLink,
                    out var data))
            {
                currentPaths.AddRange(data.PathToPages);
                return currentPaths;
            }

            // otherwise, find in all others property list
            foreach (var propertyRelatedInfo in relatedContentInfoInPropertyList)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var guids = propertyRelatedInfo.GetRelatedGuids();
                // searching all property list that including current content through guid
                if (!guids.Contains(contentInfo.ContentGuid))
                {
                    continue;
                }

                var item = new PropertyInfo
                {
                    ContentReference = propertyRelatedInfo.OwnerContentReference,
                    PropertyName = propertyRelatedInfo.PropertyDefinition.Name
                };
                var ownerContentReference = propertyRelatedInfo.OwnerContentReference.ToReferenceWithoutVersion();
                // if property list of other pages refer to current content, add it to paths, and mark as found paths to page
                if (ContentIsPage(ownerContentReference))
                {
                    currentPaths.Add(item);
                    break;
                }

                if (!blockIdsDictionary.TryGetValue(ownerContentReference, out var ownerContentInfo))
                {
                    continue;
                }

                // otherwise, find paths to other pages of content that includes current content
                // through property list found in previous step
                var parentsPaths = FindPathsToOtherPageInPropertyList(ownerContentInfo, currentPaths);
                if (!parentsPaths.Any())
                {
                    continue;
                }

                currentPaths.AddRange(parentsPaths);
                break;
            }

            contentsWithPathsToPagesInPropertyList.TryAdd(contentInfo.ContentLink, new RelatedContentInfoData
            {
                ContentReference = contentInfo.ContentLink,
                PathToPages = currentPaths
            });
            return currentPaths;
        }

        functionStopwatch.Restart();
        // with all contents have no links from other pages through soft links: content area, content reference...
        // need to check if content is refer from other pages through property list or not
        foreach (var pageInfo in pagesHasNoSoftLinkReferTo)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var paths = new List<PropertyInfo>();
            var contentInfo = pageIdsDictionary[pageInfo.ContentReference];
            FindPathsToOtherPageInPropertyList(contentInfo, paths);
        }

        functionStopwatch.Stop();
        Console.WriteLine($"Total time get property link data {functionStopwatch.Elapsed}");
        functionStopwatch.Restart();

        var result = new OrphanReportResult
        {
            ContentsHasSoftLinkReferTo = new OrphanReportPerformanceInfo
            {
                Items = pagesSoftLinkRelatedInfo.Where(d => d.HasPathToOtherPages)
            },
            ContentsHasNoSoftLinkReferTo = new OrphanReportPerformanceInfo
            {
                Items = pagesSoftLinkRelatedInfo.Where(d => !d.HasPathToOtherPages)
            },
            ContentsHasPropertyListReferTo = new OrphanReportPerformanceInfo
            {
                Items = contentsWithPathsToPagesInPropertyList.Where(p => pageIdsDictionary.ContainsKey(p.Key))
                    .Select(p => p.Value).Where(d => d.HasPathToOtherPages)
            },
            ContentsHasNoPropertyListReferTo = new OrphanReportPerformanceInfo
            {
                Items = contentsWithPathsToPagesInPropertyList.Where(p => pageIdsDictionary.ContainsKey(p.Key))
                    .Select(p => p.Value).Where(d => !d.HasPathToOtherPages)
            },
        };
        stopwatch.Stop();
        Console.WriteLine($"Total execute time:{stopwatch.Elapsed} and time load all items {functionStopwatch.Elapsed}");
        return result;
    }

    /// <summary>
    /// Check and grouping all content owners to dictionary
    /// </summary>
    /// <param name="pagesSummaryInfo"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private Dictionary<ContentReference, IList<ContentReference>> GetContentsWithPathsToOtherPagesUsingSoftLink(
        IList<ContentSummaryInfo> pagesSummaryInfo, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        cancellationToken.ThrowIfCancellationRequested();
        var blockNPageTypeIds = GetAllValidContentTypeIds();
        var pageIdsDictionary = pagesSummaryInfo.ToDictionary(i => i.ContentLink, i => i);

        cancellationToken.ThrowIfCancellationRequested();
        var contentAndReferences = _eriRelatedLinkService
            .GetReferToContentsInSoftLinks(ContentReference.RootPage, blockNPageTypeIds)
            .Where(e => e.OwnerID != e.ReferencedID)
            .OrderBy(e => e.ReferencedID)
            .ToList();

        var softLinksRelatedLookup = contentAndReferences.ToLookup(e => e.ReferencedID, e => e.OwnerID);

        var contentsWithPathsToAnyPage =
            new Dictionary<ContentReference, IList<ContentReference>>();

        // find paths to other pages through soft links as content area, content reference...
        IList<ContentReference> FindRelatedPathsToAnyPages(ContentReference contentReference,
            List<ContentReference> pathsToParents)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentPathsToParents = pathsToParents.ToList();
            // if paths of content already found, won't find again, add found paths to results paths of current content
            if (contentsWithPathsToAnyPage.TryGetValue(contentReference, out var existingParentPathsToPage))
            {
                currentPathsToParents.AddRange(existingParentPathsToPage);
                return currentPathsToParents;
            }

            // otherwise, find in paths to other pages of owners contents that include current content
            var parents = softLinksRelatedLookup[contentReference].DistinctBy(r => r.ID).OrderBy(r => r.ID).ToList();
            if (!parents.Any())
            {
                var result = new List<ContentReference>();
                contentsWithPathsToAnyPage.TryAdd(contentReference, result);
                return result;
            }

            foreach (var parent in parents)
            {
                cancellationToken.ThrowIfCancellationRequested();
                // this to avoid cycle loop, if met a pages in cycle reference, consider that pages has no paths
                if (currentPathsToParents.Contains(parent))
                {
                    continue;
                }

                // if parent is page => add parent to paths, return paths to page immediately
                if (pageIdsDictionary.ContainsKey(parent))
                {
                    currentPathsToParents.Add(parent);
                    break;
                }

                // otherwise, find paths to page of parent
                var parentPathsToPage = FindRelatedPathsToAnyPages(parent, currentPathsToParents);
                if (parentPathsToPage.Any())
                {
                    currentPathsToParents.AddRange(parentPathsToPage);
                    break;
                }
            }

            // add found paths of content to dictionary to memorize data, reduce times to find other items
            contentsWithPathsToAnyPage.Add(contentReference, currentPathsToParents);
            return currentPathsToParents;
        }


        foreach (var information in contentAndReferences.DistinctBy(e => e.ReferencedID))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentPaths = new List<ContentReference>();
            FindRelatedPathsToAnyPages(information.ReferencedID, currentPaths);
        }

        stopwatch.Stop();
        Console.WriteLine($"Total time get soft link data {stopwatch.Elapsed}");
        return contentsWithPathsToAnyPage;
    }

    private void PopulateContentInfo(IList<ContentSummaryInfo> pagesSummaryInfo,
        IList<ContentSummaryInfo> blocksSummaryInfo, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var blockNPageTypeIds = GetAllValidContentTypeIds();
        var pageTypesId = GetValidPageTypeIds();

        cancellationToken.ThrowIfCancellationRequested();
        var allBlockNPagesInfo =
            _eriRelatedLinkService.GetDescendantShortInfo(ContentReference.RootPage, blockNPageTypeIds);

        foreach (var contentInfo in allBlockNPagesInfo)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (pageTypesId.Contains(contentInfo.ContentTypeId))
            {
                pagesSummaryInfo.Add(contentInfo);
                continue;
            }

            blocksSummaryInfo.Add(contentInfo);
        }

        Console.WriteLine($"Summary total pages : {pagesSummaryInfo.Count} - total blocks: {blocksSummaryInfo.Count}");
    }

    /// <summary>
    /// initialize data then reuse, finding all valid types that using within service
    /// </summary>
    private void InitCommonInformation()
    {
        lock (Locker)
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;
            var validContentTypes = _contentTypeRepository.List()
                .Where(t => t.ModelType != null).ToList();
            var blockAndPageTypes = validContentTypes.Where(t => t.ModelType.IsAssignableTo(typeof(PageData))
                                                                 || t.ModelType.IsAssignableTo(typeof(BlockData)))
                .ToList();
            var blockAndPageTypeIds = blockAndPageTypes.Select(t => t.ID).ToList();
            _validContentTypeIds.AddRange(blockAndPageTypeIds);
            _validPageTypeIds.AddRange(blockAndPageTypes.Where(t =>
                    t.ModelType.IsAssignableTo(typeof(PageData)) && !_ignoreTypes.Contains(t.ModelType))
                .Select(t => t.ID));
        }
    }

    /// <summary>
    /// get all valid blocks and pages types from database then store in memory
    /// </summary>
    /// <returns></returns>
    private IList<int> GetAllValidContentTypeIds()
    {
        InitCommonInformation();
        return _validContentTypeIds;
    }

    /// <summary>
    /// get all valid page types from database then store in memory
    /// </summary>
    /// <returns></returns>
    private IList<int> GetValidPageTypeIds()
    {
        InitCommonInformation();
        return _validPageTypeIds;
    }

    private IList<int> GetValidBlockTypeIds()
    {
        InitCommonInformation();
        return _validBlockTypeIds;
    }

}