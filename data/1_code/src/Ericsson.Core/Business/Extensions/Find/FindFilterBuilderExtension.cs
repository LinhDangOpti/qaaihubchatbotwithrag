using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Extensions.Find
{
    public static class FindFilterBuilderExtension
    {
        public static Lazy<IContentRepository> RepoLazy = new(() => ServiceLocator.Current.GetInstance<IContentRepository>());
        
        /// <summary>
        /// Build ancestor filter for specific type
        /// </summary>
        /// <returns></returns>
        public static FilterBuilder<T> GetAncestorFilter<T>(this FilterBuilder<T> filter, ContentReference ancestorId, bool includeDescendant = true)
            where T : IContent
        {
            if (ContentReference.IsNullOrEmpty(ancestorId))
            {
                return filter;
            }


            var ancesterFilterBuilder = filter.Client.BuildFilter<T>();
            if (includeDescendant)
            {
                var ancestorString = ancestorId.ToReferenceWithoutVersion().ToString();
                ancesterFilterBuilder = ancesterFilterBuilder.And(m => m.Ancestors().Match(ancestorString));
            }
            else
            {
                ancesterFilterBuilder = ancesterFilterBuilder.And(m => m.ParentLink.Match(ancestorId));
            }

            var ancestorQuery = filter.And(m => ancesterFilterBuilder);
            return ancestorQuery;
        }

        public static FilterBuilder<T> BuildCategoryTagsFilter<T>(this FilterBuilder<T> filter, ICollection<int> categoryTags, bool useAndOperator = false)
         where T : PublicContentPage
        {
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
        /// Builds the author tags filter.
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="authorIds">The list of author ids.</param>
        /// <returns></returns>
        public static FilterBuilder<T> BuildAuthorTagsFilter<T>(this FilterBuilder<T> filter, ICollection<int> authorIds) where T : AuthorRelatedPage
        {
            if (authorIds?.Any() != true)
            {
                return filter;
            }
            foreach (var authorId in authorIds)
            {
                filter = filter.Or(t => t.ContributorTags.MatchContained(x => x.ID, authorId));
            }

            return filter;
        }

        /// <summary>
        /// Builds the content type tags filter.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <param name="contentTypeTags">The list of content type tag ids.</param>
        /// <returns></returns>
        public static FilterBuilder<T> BuildContentTypeTagFilter<T>(this FilterBuilder<T> filter, ICollection<int> contentTypeTags) where T : PublicContentPage
        {
            if (contentTypeTags?.Any() != true)
            {
                return filter;
            }
            foreach (var contentType in contentTypeTags)
            {
                filter = filter.Or(t => t.ContentTypeTag.ID.Match(contentType));
            }

            return filter;
        }

        /// <summary>
        /// Builds the category tags filter.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <param name="contentInternalTags">The list of content internal tag ids.</param>
        /// <returns></returns>
        public static FilterBuilder<T> BuildContentInternalTagsFilter<T>(this FilterBuilder<T> filter, ICollection<int> contentInternalTags)
            where T : PublicContentPage
        {
            if (contentInternalTags?.Any() != true)
            {
                return filter;
            }
            foreach (var contentInternalTag in contentInternalTags)
            {
                filter = filter.Or(t => t.InternalTags.MatchContained(x => x.ID, contentInternalTag));
            }

            return filter;
        }


        /// <summary>
        /// Builds the root node filter.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <param name="rootPageId">The root page identifier.</param>
        /// <returns></returns>
        public static FilterBuilder<T> BuildRootNodeFilter<T>(this FilterBuilder<T> filter, int rootPageId) where T : IContent
        {
            if (rootPageId != 0)
            {
                filter = filter.And(t => t.Ancestors().Match(rootPageId.ToString()));
            }
            return filter;
        }

        /// <summary>
        /// Add current site filter to current search filter
        /// </summary>
        /// <param name="typeSearch"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ITypeSearch<T> AddCurrentSiteFilter<T>(this ITypeSearch<T> typeSearch)
            where T : IContent
        {
            return typeSearch.FilterOnCurrentSite();
        }

        /// <summary>
        /// Build market tags filter
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="marketIds">list market ids need to filter</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static FilterBuilder<T> BuildMarketTagFilter<T>(this FilterBuilder<T> filter, ICollection<int> marketIds) where T : PublicContentPage
        {
            if (!marketIds.Any() || marketIds.Contains(Global.DefaultLocationId))
            {
                return filter.And(m => m.IsMasterLanguageBranch.Match(true));
            }

            foreach (var mId in marketIds)
            {
                // Find the parent market e.g. Africa, Asia...
                if (RepoLazy.Value.TryGet(new ContentReference(mId), out MarketTagPage currentMarket)
                    && RepoLazy.Value.TryGet(currentMarket.ParentLink, out MarketTagPage parentMarket))
                {
                    filter = filter.Or(t =>
                        t.VisibleAssignedMarketIDs().MatchContained(i => i.ID, parentMarket.ContentLink.ID) &
                        t.IsMasterLanguageBranch.Match(true));
                }

                // Check if the market is continent e.g. Africa, Asia...
                // In this case, we need to add all of its sub markets
                var childMarkets = RepoLazy.Value.GetChildren<MarketTagPage>(new ContentReference(mId)).ToList();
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
    }
}
