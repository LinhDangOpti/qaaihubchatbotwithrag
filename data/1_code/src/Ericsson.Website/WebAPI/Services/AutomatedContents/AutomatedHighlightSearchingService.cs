using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebAPI.Services.AutomatedContents;

[ServiceConfiguration(typeof(IAutomatedHighlightSearchingService), Lifecycle = ServiceInstanceScope.Scoped)]
public class AutomatedHighlightSearchingService : IAutomatedHighlightSearchingService
{
    private readonly IWebsiteCache _websiteCache = CachingProviderFactory.CreateCache();
    private readonly IContentRepository _contentRepository;
    private readonly IWebsiteLogger _websiteLogger;
    private readonly IClient _client;
    private readonly ICdnSwitcher _cdnSwitcher;

    public AutomatedHighlightSearchingService(IContentRepository contentRepository,
        IWebsiteLogger websiteLogger, IClient client, ICdnSwitcher cdnSwitcher)
    {
        _contentRepository = contentRepository;
        _websiteLogger = websiteLogger;
        _client = client;
        _cdnSwitcher = cdnSwitcher;
    }

    public ListWithPagingModel<PublicContentModel> BuildApiModel(string lang, ContentReference blockId,
        ContentReference pageId)
    {
        try
        {
            // NOTE: not count on the currentTypeId in cache key since a content has always its contentTypeId
            var cacheKey =
                $"GenericFeedController.GetGenericContentsAutomated_language:{lang}_blockId:{blockId}";

            if (_websiteCache.TryGet<ListWithPagingModel<PublicContentModel>>(cacheKey, out var apiPageModel))
            {
                return apiPageModel;
            }

            if (!_contentRepository.TryGet<AutomatedHighlightBlock>(blockId, out var block))
            {
                throw new Exception("The ID is not of the type \"Automated Highlight Block.\"");
            }

            var findResults = GetContentFromFind(block, pageId);

            //Set image type to use automated highlight block image profile for this model
            apiPageModel = findResults.ToApiModel(x =>
                ModelConversionHelper.ConvertPublicContentPageForWebApi(x,
                    imageType: Global.ResponsiveImageTypes.AutomatedHighlightBlock));

            apiPageModel.Result = true;

            // Insert value back to the cache with default expiry (on master cache key)
            _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());

            return apiPageModel;
        }
        catch (Exception e)
        {
            _websiteLogger.Error(e, "search automated highlight data error");
            var message = string.Format(LocalizationService.Current.GetString("/apimessages/automatedhighlightblock"),
                blockId);
            return ListWithPagingModel<PublicContentModel>.ErrorResult(message);
        }
    }

    private PagedResultModel<PublicContentPage> GetContentFromFind(AutomatedHighlightBlock block, ContentReference ownerPageId)
    {
        AscendingSortedSet<int> GetIds(IList<ContentReference> references)
        {
            return new AscendingSortedSet<int>(references?.Select(r => r.ID) ?? new List<int>());
        }

        var pageSize = block.DisplayOption == Global.Columns.TwoColumns ? 2 : 3;
        const int pageNum = 1;

        var contentTypeTags = GetIds(block.ContentTypeTags);
        var categoryTags = GetIds(block.CategoryTags);
        var marketTags = GetIds(block.MarketTags);
        var contentInternalTags = GetIds(block.InternalTags);
        var sortedWordClouds = block.WordCloudList
            ?.Select(_ => _.ToLowerInvariant())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .OrderBy(s => s)
            .Distinct()
            .ToList() ?? [];

        var language = ContentLanguage.PreferredCulture;

        var cacheKey =
            $"FindHelper.GetGenericPages_pageSize:site_{SiteDefinition.Current?.Id}:{pageSize}_pageNum:{pageNum}_language:{language.Name}";
        cacheKey += $"_categoryTags:{string.Join(",", categoryTags)}";
        cacheKey += $"_contentTypeTags:{string.Join(",", contentTypeTags)}";
        cacheKey += $"_contentInternalTags:{string.Join(",", contentInternalTags)}";
        cacheKey += $"_marketTags:{string.Join(",", marketTags)}";
        cacheKey += $"_wordClouds:{string.Join(",", sortedWordClouds)}";
        cacheKey += $"_ownerPageId:{ownerPageId}";
        // Try to get value from the cache.
        cacheKey = _cdnSwitcher.BuildCacheKey(cacheKey);
        if (_websiteCache.Get(cacheKey) is PagedResultModel<PublicContentPage> result)
        {
            return result;
        }

        // Construct query & build filters
        var query = _client.Search<PublicContentPage>(Language.None);
        query = query.QueryRelevantContentsByWordCloud(sortedWordClouds)
            .FilterCategoryTags(categoryTags)
            .FilterContentInternalTags(contentInternalTags)
            .FilterContentTypeTags(contentTypeTags)
            .FilterMarketTags(marketTags);

        // Add required master branch language first then override with preferred language
        query = query.Filter(t => t.IsMasterLanguageBranch.Match(true))
            .AddCurrentSiteFilter();
        var excludeIds = new List<int>();

        if (!ContentReference.IsNullOrEmpty(ownerPageId))
        {
            excludeIds.Add(ownerPageId.ID);
            query = query.Filter(_ => !_.ContentLink.Match(ownerPageId));
        }

        if (sortedWordClouds.Any())
        {
            query = query
                .OrderByScore()
                .ThenByDescending(_ => _.EricssonStartPublish());
        }
        else
        {
            query = query.OrderByDescending(_ => _.EricssonStartPublish());
        }


        result = query.Take(pageSize).GetResultsWithFallbackToPrioritizedPage(pageSize, ContentLanguage.PreferredCulture, excludeIds);
        // Insert result to the cache with default policy(expired on new content publish).
        _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());

        return result;
    }
}