using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Framework;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Search;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Extensions.Find
{
    public static class TagQueryExtension
    {
        /// <summary>
        /// Add content tags filter
        /// </summary>
        /// <param name="query">query to add content tags filter</param>
        /// <param name="contentTags">list available content tag ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ITypeSearch<T> WithContentTags<T>(this ITypeSearch<T> query, IList<ContentReference> contentTags) where T : PublicContentPage
        {
            var filter = BuildContentTagsFilter<T>(contentTags?.Select(m => m.ID).ToList());
            return query.Filter(filter);
        }

        /// <summary>
        /// Add content type tag filter
        /// </summary>
        /// <param name="query">query to add content type tag</param>
        /// <param name="contentTypeTags">available content type tags</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ITypeSearch<T> WithContentTypeTag<T>(this ITypeSearch<T> query, IList<ContentReference> contentTypeTags) where T : PublicContentPage
        {
            var filter = BuildContentTypeTagFilter<T>(contentTypeTags?.Select(m=>m.ID).ToList());
            return query.Filter(filter);
        }

        /// <summary>
        /// Add internal content tags filter
        /// </summary>
        /// <param name="query">query to add internal content tags filter</param>
        /// <param name="internalTags">internal content tags ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ITypeSearch<T> WithContentInternalTags<T>(this ITypeSearch<T> query, IList<ContentReference> internalTags) where T : PublicContentPage
        {
            var filter = BuildContentInternalTagsFilter<T>(internalTags?.Select(m => m.ID).ToList());
            return query.Filter(filter);
        }

        /// <summary>
        /// Add market tags filter
        /// </summary>
        /// <param name="query">query to add market tags filter</param>
        /// <param name="marketTags">available market tags ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ITypeSearch<T> WithMarketTags<T>(this ITypeSearch<T> query, IList<ContentReference> marketTags) where T : PublicContentPage
        {
            var filter = BuildMarketTagFilter<T>(marketTags?.Select(m => m.ID).ToList());
            return query.Filter(filter);
        }

        /// <summary>
        /// Build content tags filter
        /// </summary>
        /// <param name="contentTags">content tags ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static FilterBuilder<T> BuildContentTagsFilter<T>(IList<int> contentTags) where T : PublicContentPage
        {

            var filter = SearchClient.Instance.BuildFilter<T>();
            if (contentTags?.Any() == true)
            {

                filter = contentTags.Aggregate(filter, ((builder, categoryId) =>
                {
                    return builder.Or(t => t.ContentTags.MatchContained(x => x.ID, categoryId));
                }));
            }

            return filter;
        }

        /// <summary>
        /// Build content type tag filter
        /// </summary>
        /// <param name="contentTypeTagIDs">available content type tag ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static FilterBuilder<T> BuildContentTypeTagFilter<T>(List<int> contentTypeTagIDs) where T : PublicContentPage
        {

            var filter = SearchClient.Instance.BuildFilter<T>();
            if (contentTypeTagIDs?.Any() != true)
            {
                return filter;
            }
            filter = filter.And(m => m.ContentTypeTag.ID.In(contentTypeTagIDs));

            return filter;
        }

        /// <summary>
        /// Build internal content tags filter
        /// </summary>
        /// <param name="contentInternalTags">Available internal content tag ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static FilterBuilder<T> BuildContentInternalTagsFilter<T>(IList<int> contentInternalTags)
            where T : PublicContentPage
        {
            var filter = SearchClient.Instance.BuildFilter<T>();
            return contentInternalTags?.Any() != true
                ? filter :
                contentInternalTags.Aggregate(filter, (current, contentInternalTag) => current.Or(t => t.InternalTags.MatchContained(x => x.ID, contentInternalTag)));
        }

        /// <summary>
        /// Build market tag filter
        /// </summary>
        /// <param name="marketIds">Available market tags ids</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static FilterBuilder<T> BuildMarketTagFilter<T>(IList<int> marketIds) where T : PublicContentPage
        {
            var filter = SearchClient.Instance.BuildFilter<T>();
            if (marketIds?.Any() != true)
            {
                return filter;
            }

            var contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            foreach (var mId in marketIds)
            {
                // Find the parent market e.g. Africa, Asia...
                if (contentRepository.TryGet(new ContentReference(mId), out MarketTagPage currentMarket)
                    && contentRepository.TryGet(currentMarket.ParentLink, out MarketTagPage parentMarket))
                {
                    filter = filter.Or(t =>
                        t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, parentMarket.ContentLink.ID) &
                        t.IsMasterLanguageBranch.Match(true));
                }

                // Check if the market is continent e.g. Africa, Asia...
                // In this case, we need to add all of its sub markets
                var childMarkets = contentRepository.GetChildren<MarketTagPage>(new ContentReference(mId));
                foreach (var cmarket in childMarkets)
                {
                    filter = filter.Or(t =>
                        t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, cmarket.ContentLink.ID) &
                        t.IsMasterLanguageBranch.Match(true));
                }

                filter = filter.Or(t =>
                    t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, mId) & t.IsMasterLanguageBranch.Match(true));
            }

            return filter;
        }

        /// <summary>
        /// Build common cache key for IUsingFindTagFilter
        /// </summary>
        /// <param name="findTagFilter">filter to build cache key</param>
        /// <param name="searchText">search text</param>
        /// <returns></returns>
        public static string BuildCommonCacheKey(this IUsingFindTagFilter findTagFilter, string searchText)
        {
            if (findTagFilter == null)
            {
                return string.Empty;
            }

            var cacheKey = $"text:{searchText}";
            void AppendTagKeyIfNeeded(string fieldName, IList<ContentReference> references)
            {
                if (references?.Any() != true)
                {
                    return;
                }

                var contentTagsString = string.Join(",", references.Select(m => m.ID).OrderByDescending(m => m));
                cacheKey = $"{fieldName}:{contentTagsString}_{cacheKey}";
            }
            AppendTagKeyIfNeeded(nameof(IUsingFindTagFilter.ContentTypeTags), findTagFilter.ContentTypeTags);
            AppendTagKeyIfNeeded(nameof(IUsingFindTagFilter.MarketTags), findTagFilter.MarketTags);
            AppendTagKeyIfNeeded(nameof(IUsingFindTagFilter.InternalTags), findTagFilter.InternalTags);
            AppendTagKeyIfNeeded(nameof(IUsingFindTagFilter.CategoryTags), findTagFilter.CategoryTags);

            if (findTagFilter is not IContent content)
            {
                return cacheKey;
            }

            cacheKey = $"type:{nameof(IUsingFindTagFilter)}_id:{content.ContentLink}_lang:{(content as ILocalizable)?.Language.Name}_{cacheKey}";

            return cacheKey.GetHashCode().ToString();
        }

    }
}
