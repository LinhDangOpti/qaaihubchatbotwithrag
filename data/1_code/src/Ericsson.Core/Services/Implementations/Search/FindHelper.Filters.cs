using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Services.Implementations.Search;

public partial class FindHelper
{
    #region Common Filters

    /// <summary>
    /// Builds the root node filter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="rootPageId">The root page identifier.</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildRootNodeFilter<T>(int rootPageId) where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        filter = filter.And(t => t.Ancestors().Match(rootPageId.ToString()));
        return filter;
    }

    /// <summary>
    /// Add CategoryTags anf ContentTypeTags filters to a TypeSearch for <seealso cref="PublicContentPage"/>
    /// </summary>
    private ITypeSearch<T> AddCommonFilters<T>(ITypeSearch<T> typeSearch, int rootId,
        IList<int> categoryTags, IList<int> typeTags) where T : PublicContentPage
    {
        // Add filters for given root & tags

        if (rootId > 0)
            typeSearch = typeSearch.Filter(t => BuildRootNodeFilter<T>(rootId));

        if (categoryTags != null && categoryTags.Any())
            typeSearch = typeSearch.Filter(t => BuildCategoryTagsFilter<T>(categoryTags, false));

        if (typeTags != null && typeTags.Any())
            typeSearch = typeSearch.Filter(t => BuildContentTypeTagFilter<T>(typeTags));

        return typeSearch;
    }

    /// <summary>
    /// Adds the default order and paging for a public content search query.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="typeSearch">The type search.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (page number starting from 1).</param>
    /// <returns></returns>
    private ITypeSearch<T> AddDefaultOrderAndPaging<T>(ITypeSearch<T> typeSearch, int pageSize, int pageNum)
        where T : PublicContentPage
    {
        // NOTE: we skip pageNum - 1 * pageSize because pageNum is an index starting from 1.
        return typeSearch.OrderBy(x => x.EricssonStartPublish(), SortMissing.Last, SortOrder.Descending, true)
            .Skip((pageNum <= 0 ? 0 : pageNum - 1) * pageSize).Take(pageSize);
    }

    /// <summary>
    /// Adds the default order and paging for a public content search query when apply boosting for Find filter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="typeSearch">The type search.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (page number starting from 1).</param>
    /// <returns></returns>
    private ITypeSearch<T> AddDefaultOrderAndPagingBoosting<T>(ITypeSearch<T> typeSearch, int pageSize, int pageNum)
        where T : PublicContentPage
    {
        // NOTE: we skip pageNum - 1 * pageSize because pageNum is an index starting from 1.
        return typeSearch.Skip((pageNum <= 0 ? 0 : pageNum - 1) * pageSize).Take(pageSize);
    }

    /// <summary>
    /// Add filter to excludes the current page. This is used for listing related contents, but the current page should be excluded from the result.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="typeSearch">The type search.</param>
    /// <param name="currentContentId">The current content identifier.</param>
    /// <returns></returns>
    private ITypeSearch<T> ExcludeCurrentPageFilter<T>(ITypeSearch<T> typeSearch, int currentContentId)
        where T : PublicContentPage
    {
        return typeSearch.Filter(t => !t.ContentLink.ID.Match(currentContentId));
    }

    /// <summary>
    /// Adds the current site filter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="typeSearch">The type search.</param>
    /// <returns></returns>
    private ITypeSearch<T> AddCurrentSiteFilter<T>(ITypeSearch<T> typeSearch)
        where T : PublicContentPage
    {
        return typeSearch.FilterOnCurrentSite();
    }

    #endregion

    #region rApp Filters

    private FilterBuilder<T> BuildRAppFilter<T>(string filter, List<string> values) where T : ProductPage
    {
        var buildFilter = _client.BuildFilter<T>();

        if (!values.Any()) return buildFilter;
        
        foreach (var value in values)
        {
            buildFilter = buildFilter.Or(i => i.RAppFilterCollection.Match($"{filter}:{value}"));
        }

        return buildFilter;
    }

    #endregion

    #region Marketplace Filters

    /// <summary>
    /// Build the product features filter
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="features">List of features</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildProductFeaturesFilter<T>(IList<KeyValuePair<string, string>> features)
        where T : MarketplaceProductPage
    {
        var filter = _client.BuildFilter<T>();

        if (features.Any())
        {
            var groupFilters = features
                .GroupBy(i => i.Key)
                .Select(grp => grp.ToList())
                .ToList();

            foreach (var group in groupFilters)
            {
                filter = filter.And(t => BuildMarketplaceInsideDropdownFilter<MarketplaceProductPage>(group));
            }
        }

        return filter;
    }

    private FilterBuilder<T> BuildMarketplaceInsideDropdownFilter<T>(IList<KeyValuePair<string, string>> group)
        where T : MarketplaceProductPage
    {
        var filter = _client.BuildFilter<T>();

        if (group.Any())
        {
            foreach (var pair in group)
            {
                filter = filter.Or(t =>
                    t.ProductFeatures.MatchItem(p => p.Name.Match(pair.Key) & p.Value.Match(pair.Value)));
            }
        }

        return filter;
    }

    private FilterBuilder<T> BuildMarketplaceCompanyFilter<T>(IList<string> companies) where T : MarketplaceProductPage
    {
        var filter = _client.BuildFilter<T>();

        if (companies.Any())
        {
            foreach (var company in companies)
            {
                filter = filter.Or(i => i.CompanyName.Match(company));
            }
        }

        return filter;
    }

    private FilterBuilder<T> BuildMarketplaceBadgeFilter<T>(IList<string> badges) where T : MarketplaceProductPage
    {
        var filter = _client.BuildFilter<T>();

        if (badges.Any())
        {
            foreach (var badge in badges)
            {
                filter = filter.Or(i => i.BadgeIds.Match(badge));
            }
        }

        return filter;
    }

    private FilterBuilder<T> BuildProductInformationFilter<T>(IList<KeyValuePair<string, string>> features)
        where T : MarketplaceProductPage
    {
        var filter = _client.BuildFilter<T>();

        if (features.Any())
        {
            foreach (var feature in features)
            {
                filter = filter.Or(t =>
                    t.ProductInformation.MatchItem(p => p.Name.Match(feature.Key) & p.Value.Match(feature.Value)));
            }
        }

        return filter;
    }

    private FilterBuilder<T> ExcludeContentTypeTagFilter<T>(IList<ContentReference> contentTypeTags)
        where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();

        if (contentTypeTags != null && contentTypeTags.Any())
        {
            foreach (var contentType in contentTypeTags)
            {
                filter = filter.And(t => !t.ContentTypeTag.ID.Match(contentType.ID));
            }
        }

        return filter;
    }

    private FilterBuilder<T> ExcludeAncestorsFilter<T>(IList<ContentReference> pages) where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        if (pages?.Any() != true)
        {
            return filter;
        }

        foreach (var page in pages.Distinct())
        {
            var pageId = page.ToReferenceWithoutVersion().ToString();
            filter = filter.And(t => !t.Ancestors().Match(pageId));
        }

        return filter;
    }

    #endregion

    #region Tag Filters

    /// <summary>
    /// Builds the category tags filter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="categoryTags">The list of category tag ids.</param>
    /// <param name="useAndOperator">True if the operator to combine filters is "AND" instead of "OR"</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildCategoryTagsFilter<T>(IEnumerable<int> categoryTags, bool useAndOperator = false)
        where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        if (categoryTags.Any())
        {
            foreach (var category in categoryTags)
            {
                filter = useAndOperator
                    ? filter.And(t => t.ContentTags.MatchContained(x => x.ID, category))
                    : filter.Or(t => t.ContentTags.MatchContained(x => x.ID, category));
            }
        }

        return filter;
    }

    /// <summary>
    /// Builds the category tags filter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="contentInternalTags">The list of content internal tag ids.</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildContentInternalTagsFilter<T>(IEnumerable<int> contentInternalTags)
        where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        if (contentInternalTags.Any())
        {
            foreach (var contentInternalTag in contentInternalTags)
            {
                filter = filter.Or(t => t.InternalTags.MatchContained(x => x.ID, contentInternalTag));
            }
        }

        return filter;
    }

    /// <summary>
    /// Builds the content type tags filter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="contentTypeTags">The list of content type tag ids.</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildContentTypeTagFilter<T>(IEnumerable<int> contentTypeTags) where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        if (contentTypeTags.Any())
        {
            foreach (var contentType in contentTypeTags)
            {
                filter = filter.Or(t => t.ContentTypeTag.ID.Match(contentType));
            }
        }

        return filter;
    }

    /// <summary>
    /// Builds the author tags filter.
    /// </summary>
    /// <param name="authorIds">The list of author ids.</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildAuthorTagsFilter<T>(IList<int> authorIds) where T : AuthorRelatedPage
    {
        var filter = _client.BuildFilter<T>();
        if (authorIds.Any())
        {
            foreach (var authorId in authorIds)
            {
                filter = filter.Or(t => t.ContributorTags.MatchContained(x => x.ID, authorId));
            }
        }

        return filter;
    }

    /// <summary>
    /// Builds the location (market) tags filter.
    /// WARNING: This method does not handle the logic with global market tag page,
    /// so a call to this should already have the global market tag page added in the parameter.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="contentTypeTags">The list of location (market) tag ids.</param>
    /// <returns></returns>
    private FilterBuilder<T> BuildLocationTagFilter<T>(IList<int> locationTags) where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        if (locationTags.Any())
        {
            foreach (var location in locationTags)
            {
                // Check if the location is regional (continent such as Africa, Asia ...)
                // In this case, we need to add all of its children.
                var childLocations = _contentRepository.GetChildren<MarketTagPage>(new ContentReference(location))
                    .ToList();

                // Find the parent location (continent such as Africa, Asia ...)
                var currentLocation = _contentRepository.Get<MarketTagPage>(new ContentReference(location));
                if (currentLocation != null &&
                    _contentRepository.TryGet(currentLocation.ParentLink, out MarketTagPage parentLocation))
                {
                    filter = filter.Or(t => t.MarketVisible.MatchContained(c => c.ID, parentLocation.ContentLink.ID));
                }

                if (childLocations.Any())
                {
                    foreach (var childLocation in childLocations)
                    {
                        filter = filter.Or(t =>
                            t.MarketVisible.MatchContained(c => c.ID, childLocation.ContentLink.ID));
                    }
                }

                filter = filter.Or(t => t.MarketVisible.MatchContained(c => c.ID, location));
            }
        }

        return filter;
    }

    /// <summary>
    /// Build filter bases on the VisibleAssginedMarketIDs
    /// </summary>
    private FilterBuilder<T> BuildMarketTagFilter<T>(IEnumerable<int> marketIds) where T : PublicContentPage
    {
        var filter = _client.BuildFilter<T>();
        if (!marketIds.Any() || marketIds.Contains(Global.DefaultLocationId))
        {
            return filter.And(m => m.IsMasterLanguageBranch.Match(true));
        }

        foreach (var mId in marketIds)
        {
            // Find the parent market e.g. Africa, Asia...
            if (_contentRepository.TryGet(new ContentReference(mId), out MarketTagPage currentMarket)
                && _contentRepository.TryGet(currentMarket.ParentLink, out MarketTagPage parentMarket))
            {
                filter = filter.Or(t =>
                    t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, parentMarket.ContentLink.ID) &
                    t.IsMasterLanguageBranch.Match(true));
            }

            // Check if the market is continent e.g. Africa, Asia...
            // In this case, we need to add all of its sub markets
            var childMarkets = _contentRepository.GetChildren<MarketTagPage>(new ContentReference(mId));
            if (childMarkets.Any())
            {
                foreach (var cmarket in childMarkets)
                {
                    filter = filter.Or(t =>
                        t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, cmarket.ContentLink.ID) &
                        t.IsMasterLanguageBranch.Match(true));
                }
            }

            filter = filter.Or(t =>
                t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, mId) & t.IsMasterLanguageBranch.Match(true));
        }

        return filter;
    }

    /// <summary>
    /// Builds the hash tags filter.
    /// </summary>
    /// <param name="hashTags">The list of hash tags.</param>
    /// <returns></returns>
    private FilterBuilder<PublicContentPage> BuildHashTagsFilter(IList<string> hashTags)
    {
        var filter = _client.BuildFilter<PublicContentPage>();
        if (hashTags.Any())
        {
            foreach (var hashTag in hashTags)
            {
                filter = filter.Or(t => t.DisplayHashTags().Match(hashTag));
            }
        }

        return filter;
    }

    #endregion

    #region Podcast Filters

    /// <summary>
    /// Filter video pages paging.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="typeSearch">The type search.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (page number starting from 1).</param>
    ///  /// <param name="isGetAll">Get al items.</param>
    /// <returns></returns>
    private ITypeSearch<T> AddPodcastPaging<T>(ITypeSearch<T> typeSearch, int pageSize, int pageNum,
        bool isGetAll = false)
        where T : PublicContentPage
    {
        return isGetAll == false
            ? typeSearch.OrderBy(x => x.StartPublish, SortMissing.Last, SortOrder.Descending, true)
                .Skip((pageNum <= 0 ? 0 : pageNum - 1) * pageSize).Take(pageSize)
            : typeSearch.OrderBy(x => x.StartPublish, SortMissing.Last, SortOrder.Descending, true).Take(999);
    }

    /// <summary>
    /// Filter video pages.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="typeSearch">The type search.</param>
    /// <returns></returns>
    private ITypeSearch<T> PodcastFilter<T>(ITypeSearch<T> typeSearch) where T : PublicContentPage
    {
        var vdePages = typeSearch.Filter(t => t.MatchType(typeof(VideoPage)) | t.MatchType(typeof(PodcastPage)));
        var vdoExisted = vdePages.Filter(t =>
            ((t as VideoPage).VideoId.Exists() & !(t as VideoPage).VideoId.Match(""))
            | ((t as VideoPage).QBankKalturaId.Exists() & !(t as VideoPage).QBankKalturaId.Match(""))
            | ((t as PodcastPage).QBankKalturaId.Exists() & !(t as PodcastPage).QBankKalturaId.Match(""))
            | ((t as PodcastPage).AudioId.Exists() & !(t as PodcastPage).AudioId.Match(""))
        );
        return vdoExisted;
    }

    #endregion

    #region Channel Partner Filters

    /// <summary>
    /// Builds channel partners filtered list
    /// </summary>
    /// <param name="country"></param>
    /// <param name="productArea"></param>
    /// <returns></returns>
    private FilterBuilder<ChannelPartnerPage> GetChannelPartnerFilter(string country, string productArea)
    {
        var filterBuilder = SearchClient.Instance.BuildFilter<ChannelPartnerPage>();

        if (!string.IsNullOrEmpty(country))
        {
            filterBuilder = filterBuilder.And(x => x.Location.Match(country));
        }

        if (!string.IsNullOrEmpty(productArea))
        {
            filterBuilder =
                filterBuilder.And(x => x.ProductAreaList.MatchContained(i => i.ID, int.Parse(productArea)));
        }

        return filterBuilder;
    }

    #endregion
}