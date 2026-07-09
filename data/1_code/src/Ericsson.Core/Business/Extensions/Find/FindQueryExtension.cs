using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api;
using EPiServer.Find.Cms;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System;
using System.Linq.Expressions;
using EPiServer;
using EPiServer.Find.Api.Querying;
using EPiServer.Find.Api.Querying.Queries;
using EPiServer.Globalization;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using IClient = EPiServer.Find.IClient;

namespace Ericsson.Core.Business.Extensions.Find
{
    /// <summary>
    /// Extension methods used for modify Episerver Find query
    /// </summary>
    public static class FindQueryExtension
    {
        public static Lazy<IClient> ClientLazy = new(() => ServiceLocator.Current.GetInstance<IClient>());

        public static Lazy<IContentRepository> RepoLazy = new(() =>
            ServiceLocator.Current.GetInstance<IContentRepository>());

        private static bool EnableLogQuery;
        
        static FindQueryExtension()
        {
            var configuration = ServiceLocator.Current.GetInstance<IConfiguration>();
            EnableLogQuery = configuration.GetValue<bool>("EpiFind:EnableLogQuery");
        }


        public static ITypeSearch<T> Paging<T>(this ITypeSearch<T> query, int pageNumber, int pageSize)
            where T : IContent
        {
            var offset = pageNumber > 0 ? (pageNumber - 1) * pageSize : 0;
            var pagingQuery = query.Skip(offset).Take(pageSize);
            return pagingQuery;
        }

        public static ITypeSearch<T> WithAncestor<T>(this ITypeSearch<T> query, ContentReference ancestorId,
            bool isAndOperator = true, bool includeDescendant = true)
            where T : IContent
        {
            if (ContentReference.IsNullOrEmpty(ancestorId))
            {
                return query;
            }


            var ancesterFilterBuilder = query.Client.BuildFilter<T>().GetAncestorFilter(ancestorId, includeDescendant);

            var ancestorQuery = isAndOperator
                ? query.Filter(ancesterFilterBuilder)
                : query.OrFilter(ancesterFilterBuilder);
            return ancestorQuery;
        }

        public static ITypeSearch<T> ApplyCommonFilter<T>(this ITypeSearch<T> query, bool filterReadAccess = true,
            bool filterCurrentPublished = true, bool excludeDelete = true)
            where T : PageData
        {
            if (filterReadAccess)
            {
                query = query.FilterOnReadAccess();
            }

            if (filterCurrentPublished)
            {
                query = query.CurrentlyPublished();
            }

            if (excludeDelete)
            {
                query = query.ExcludeDeleted();
            }

            return query;
        }

        public static ITypeSearch<T> SortbyPublishPage<T>(this ITypeSearch<T> query, bool descending = true)
            where T : PublicContentPage
        {
            return descending
                ? query.OrderByDescending(m => m.EricssonStartPublish())
                : query.OrderBy(m => m.EricssonStartPublish());
        }

        public static PagedResultModel<T> GetPagedResultAllLanguage<T>(this ITypeSearch<T> query, int pageSize,
            int pageNum, CultureInfo preferredCulture = null, bool isGetAll = false) where T : PageData
        {
            var result = query.ExcludeDeleted().CurrentlyPublished().FilterOnReadAccess()
                .GetContentResult();

            var items = preferredCulture != null
                ? result.Items.Select(t =>
                    RepoLazy.Value.Get<T>(t.ContentLink,
                        new LoaderOptions {LanguageLoaderOption.FallbackWithMaster(preferredCulture)})).ToList()
                : result.Items;

            var pagedModel = isGetAll == false
                ? new PagedResultModel<T>
                {
                    Items = items,
                    PageNumber = pageNum,
                    PageSize = pageSize,
                    TotalMatching = result.TotalMatching
                }
                : new PagedResultModel<T>
                {
                    Items = items,
                    PageNumber = 1,
                    PageSize = result.TotalMatching,
                    TotalMatching = result.TotalMatching
                };

            return pagedModel;
        }

        /// <summary>
        /// Get results of current query with fallback contents to latest prioritized page when current query
        /// doesn't have enough data
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <param name="pageSize"></param>
        /// <param name="preferredCulture"></param>
        /// <param name="excludePageIds"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static PagedResultModel<PublicContentPage> GetResultsWithFallbackToPrioritizedPage<T>(
            this ITypeSearch<T> query, int pageSize, CultureInfo preferredCulture = null,
            IList<int> excludePageIds = null) where T : PublicContentPage
        {
            var prioritizedQuery = query.Client
                .Search<PublicContentPage>()
                .Filter(_ => _.IsPrioritizedLandingPage.Match(true))
                .Filter(_ => _.IsMasterLanguageBranch.Match(true))
                .FilterOnCurrentSite();
            
            if (excludePageIds?.Any() == true)
            {
                var excludePageIdsFilter = query.Client.BuildFilter<PublicContentPage>();
                foreach (var pageId in excludePageIds)
                {
                    excludePageIdsFilter = excludePageIdsFilter.And(_ => !_.ContentLink.ID.Match(pageId));
                }

                prioritizedQuery = prioritizedQuery.Filter(excludePageIdsFilter);
            }

            prioritizedQuery = prioritizedQuery.OrderByDescending(_ => _.Changed);
            return query.GetPagedResultWithFallbackQuery(pageSize, prioritizedQuery, preferredCulture);
        }

        /// <summary>
        /// Get results of current query with fallback contents to contents of fallback query when current query
        /// doesn't have enough data,
        /// </summary>
        /// <param name="query"></param>
        /// <param name="pageSize"></param>
        /// <param name="fallbackQuery"></param>
        /// <param name="preferredCulture"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static PagedResultModel<T> GetPagedResultWithFallbackQuery<T>(this ITypeSearch<T> query, int pageSize,
            ITypeSearch<T> fallbackQuery, CultureInfo preferredCulture = null) where T : PageData
        {
            List<T> GetItemsInLanguage(IEnumerable<T> masterItems)
            {
                var items = preferredCulture != null
                    ? masterItems.Select(t => RepoLazy.Value.Get<T>(t.ContentLink, new LoaderOptions {LanguageLoaderOption.FallbackWithMaster(preferredCulture)})).ToList()
                    : masterItems;

                return items.ToList();
            }

            var result = query.ApplyCommonFilter().Take(pageSize).GetContentResult();


            var items = GetItemsInLanguage(result.Items);
            var totalMatch = result.TotalMatching;
            if (totalMatch < pageSize)
            {
                var fallbackCount = pageSize - totalMatch;
                var fallbackContentResults = fallbackQuery.ApplyCommonFilter().Take(fallbackCount).GetContentResult();
                var fallbackItems = GetItemsInLanguage(fallbackContentResults.Items);
                items.AddRange(fallbackItems);
                totalMatch = items.Count;
            }

            var pagedModel = new PagedResultModel<T>
            {
                Items = items,
                PageNumber = 1,
                PageSize = pageSize,
                TotalMatching = totalMatch
            };

            return pagedModel;
        }
        public static ITypeSearch<T> AddDefaultOrderAndPaging<T>(this ITypeSearch<T> typeSearch, int pageSize,
            int pageNum)
            where T : PublicContentPage
        {
            // NOTE: we skip pageNum - 1 * pageSize because pageNum is an index starting from 1.
            return typeSearch.OrderBy(x => x.EricssonStartPublish(), SortMissing.Last, SortOrder.Descending, true)
                .Skip((pageNum <= 0 ? 0 : pageNum - 1) * pageSize).Take(pageSize);
        }

        public static ITypeSearch<T> FilterRootNode<T>(this ITypeSearch<T> query, int rootNodeId)
            where T : IContent
        {
            if (rootNodeId > 0)
            {
                query = query.Filter(ClientLazy.Value.BuildFilter<T>().BuildRootNodeFilter(rootNodeId));
            }

            return query;
        }

        public static ITypeSearch<T> FilterCategoryTags<T>(this ITypeSearch<T> query, ICollection<int> categoryTagIds)
            where T : PublicContentPage
        {
            if (categoryTagIds?.Any() == true)
            {
                query = query.Filter(ClientLazy.Value.BuildFilter<T>().BuildCategoryTagsFilter(categoryTagIds));
            }

            return query;
        }

        public static ITypeSearch<T> FilterContentTypeTags<T>(this ITypeSearch<T> query,
            ICollection<int> contentTypeTagIds)
            where T : PublicContentPage
        {
            if (contentTypeTagIds?.Any() == true)
            {
                query = query.Filter(ClientLazy.Value.BuildFilter<T>().BuildContentTypeTagFilter(contentTypeTagIds));
            }

            return query;
        }
        
        public static ITypeSearch<T> FilterContentTypes<T>(this ITypeSearch<T> query,
            ICollection<int> contentTypeTagIds)
            where T : PublicContentPage
        {
            if (contentTypeTagIds?.Any() == true)
            {
                query = query.Filter(content => content.ContentTypeID.In(contentTypeTagIds));
            }

            return query;
        }

        /// <summary>
        /// Filter video pages.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="typeSearch">The type search.</param>
        /// <returns></returns>
        public static ITypeSearch<T> PodcastFilter<T>(this ITypeSearch<T> typeSearch) where T : PublicContentPage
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


        public static ITypeSearch<T> FilterContentInternalTags<T>(this ITypeSearch<T> query,
            ICollection<int> contentInternalTagIds)
            where T : PublicContentPage
        {
            if (contentInternalTagIds?.Any() == true)
            {
                query = query.Filter(ClientLazy.Value.BuildFilter<T>()
                    .BuildContentInternalTagsFilter(contentInternalTagIds));
            }

            return query;
        }

        public static ITypeSearch<T> FilterContentInDateRange<T>(this ITypeSearch<T> query, DateTime? fromDate,
            DateTime? toDate)
            where T : PublicContentPage
        {
            if (fromDate.HasValue)
            {
                query = query.Filter(t => t.StartPublish.GreaterThan(fromDate.Value));
            }

            if (toDate.HasValue)
            {
                query = query.Filter(t => t.StartPublish.LessThan(toDate.Value));
            }

            return query;
        }

        public static ITypeSearch<T> FilterMarketTags<T>(this ITypeSearch<T> query, ICollection<int> marketTagIds)
            where T : PublicContentPage
        {
            if (marketTagIds?.Any() == true)
            {
                query = query.Filter(ClientLazy.Value.BuildFilter<T>().BuildMarketTagFilter(marketTagIds));
            }

            return query;
        }

        public static ITypeSearch<T> FilterAuthorTags<T>(this ITypeSearch<T> query, ICollection<int> authorTagIds)
            where T : AuthorRelatedPage
        {
            if (authorTagIds?.Any() == true)
            {
                query = query.Filter(ClientLazy.Value.BuildFilter<T>().BuildAuthorTagsFilter(authorTagIds));
            }

            return query;
        }

        public static string BuildKeyFromList(IList<int> list)
        {
            if (list?.Any() != true)
            {
                return string.Empty;
            }

            return string.Join(";", list);
        }

        /// <summary>
        /// Add PLP contents as fallback contents of query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public static ITypeSearch<PublicContentPage> AddPrioritizedPageFilterAsFallback(
            this ITypeSearch<PublicContentPage> query)
        {
            return query.AddFilterAsFallback(query.Client.BuildFilter<PublicContentPage>()
                .And(_ => _.IsPrioritizedLandingPage.Match(true)));
        }

        /// <summary>
        /// Add a filter as a fallback content in case primary query doesn't have enough data
        /// </summary>
        /// <param name="query"></param>
        /// <param name="fallbackFilter"></param>
        /// <returns></returns>
        public static ITypeSearch<PublicContentPage> AddFilterAsFallback(
            this ITypeSearch<PublicContentPage> query, FilterBuilder<PublicContentPage> fallbackFilter)
        {
            var primaryQueryBoosting = 1000;
            var fallbackQueryBoosting = 1;
            query = new Search<PublicContentPage, IQuery>(query, context =>
            {
                var scoreQueries = new BoolQuery();

                var fallbackQuery = new ConstantScoreQuery(fallbackFilter)
                {
                    Boost = fallbackQueryBoosting
                };
                scoreQueries.Should.Add(fallbackQuery);
                context.RequestBody.Query = scoreQueries;
                if (context.RequestBody.Query == null)
                {
                    return;
                }

                if (context.RequestBody.Query is BoostableQuery boostableQuery)
                {
                    boostableQuery.Boost = primaryQueryBoosting;
                    scoreQueries.Should.Add(boostableQuery);
                    return;
                }

                var wrapQuery = new BoolQuery
                {
                    Must = {context.RequestBody.Query},
                    Boost = primaryQueryBoosting
                };
                scoreQueries.Should.Add(wrapQuery);
            });
            return query;
        }

        public static ITypeSearch<T> WithRelevantContentsByWordCloud<T>(
            this ITypeSearch<T> query, double wordCloudTotalBoost,
            string wordClouds) where T : PublicContentPage
        {
            var searchTextsInfo = wordClouds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select((s, index) => (s, (double) (20 - index))).ToList();
            return query.WithRelevantContentsByWordCloud(searchTextsInfo, wordCloudTotalBoost);
        }

        /// <summary>
        /// Adds a word-cloud relevance filter to the search query, boosting results
        /// that contain the same word-cloud terms as the current content.
        /// </summary>
        /// <typeparam name="T">Content type inheriting from <see cref="PublicContentPage"/>.</typeparam>
        /// <param name="query">The search query to modify.</param>
        /// <param name="searchTextsInfo">Word-cloud terms with their boost values.</param>
        /// <param name="wordCloudTotalBoost">Optional overall boost factor.</param>
        /// <returns>The updated search query.</returns>
        public static ITypeSearch<T> WithRelevantContentsByWordCloud<T>(
            this ITypeSearch<T> query, IList<(string Text, double Boost)> searchTextsInfo,
            double? wordCloudTotalBoost = null)
            where T : PublicContentPage
        {
            var language = CultureInfo.GetCultureInfo("en");

            // word cloud only apply for english version
            if (ContentLanguage.PreferredCulture.Name != language.Name || !searchTextsInfo.Any())
            {
                return query;
            }

            var wordCloudQuery = query;
            var cleanTextData = searchTextsInfo.DistinctBy(s => s.Text)
                .Where(s => !string.IsNullOrWhiteSpace(s.Text)).ToList();
            if (cleanTextData.Count == 0)
            {
                return query;
            }
            
            Expression<Func<PublicContentPage, object>> fieldSelector = page => page.WordCloudFlatten;
            var fieldNameForAnalyzed =
                query.Client.Conventions.FieldNameConvention.GetFieldNameForSearch(fieldSelector, Language.None);
            
            wordCloudQuery = new Search<T, IQuery>(wordCloudQuery, context =>
            {
                var textQuery = new BoolQuery
                {
                    MinimumNumberShouldMatch = 1,
                    Boost = wordCloudTotalBoost
                };
                foreach (var searchTextInfo in cleanTextData)
                {
                    var searchText = searchTextInfo.Text.Quote();
                    var queryString = new MultiFieldQueryStringQuery($"\"{searchText}\"")
                    {
                        RawQuery = searchText,
                        Analyzer = context.Analyzer?.QueryAnalyzer,
                        Fields = new List<string>
                        {
                            fieldNameForAnalyzed
                        },
                        Boost = searchTextInfo.Boost,
                    };
                    textQuery.Should.Add(queryString);
                }

                if (context.RequestBody.Query != null)
                {
                    textQuery.Must.Add(context.RequestBody.Query);
                }

                context.RequestBody.Query = textQuery;
            });

            return wordCloudQuery;
        }

        public static ITypeSearch<PublicContentPage> QueryRelevantContentsByWordCloud(
            this ITypeSearch<PublicContentPage> query,
            IList<string> searchTextsInfo)
        {
            var language = CultureInfo.GetCultureInfo("en");

            // word cloud only apply for english version
            if (ContentLanguage.PreferredCulture.Name != language.Name || !searchTextsInfo.Any())
            {
                return query;
            }

            var wordCloudQuery = query;
            // .Filter(_ => _.Language.Name.MatchCaseInsensitive(language.Name))
            // .Filter(_ => _.WordCloudFlatten.Exists());

            Expression<Func<PublicContentPage, object>> fieldToSearchCount = page => page.WordCloudFlatten;
            var fieldNameForAnalyzed =
                query.Client.Conventions.FieldNameConvention.GetFieldNameForSearch(fieldToSearchCount, Language.None);

            wordCloudQuery = new Search<PublicContentPage, IQuery>(wordCloudQuery, context =>
            {
                var textQuery = new BoolQuery
                {
                    MinimumNumberShouldMatch = 1,
                    // Boost = 1000
                };
                foreach (var searchTextInfo in searchTextsInfo)
                {
                    var searchText = searchTextInfo.Replace(" ", "").Quote();
                    // due to we store flatten word cloud like ",word1, word1, word1, - ,word2,"
                    // we need to search word lik ",{word}," to make sure it match whole search word
                    var queryString = new MultiFieldQueryStringQuery(searchText)
                    {
                        RawQuery = searchText,
                        Analyzer = context.Analyzer?.QueryAnalyzer,
                        Fields = new List<string>
                        {
                            fieldNameForAnalyzed
                        },
                        // DefaultOperator = BooleanOperator.And,
                        Boost = 1000,
                    };
                    textQuery.Should.Add(queryString);
                }

                if (context.RequestBody.Query != null)
                {
                    textQuery.Must.Add(context.RequestBody.Query);
                }

                context.RequestBody.Query = textQuery;
            });

            return wordCloudQuery;
        }

        /// <summary>
        /// Log the request body sent to Episerver Find to make debugging and issue resolution easier.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="forceLog">force log request, no matter setting is</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ITypeSearch<T> WithLog<T>(this ITypeSearch<T> query, bool forceLog = false)
        {
            return WithLogInternal(query, forceLog) as ITypeSearch<T>; 
        }
        
        public static ISearch<T> WithLog<T>(this ISearch<T> query, bool forceLog = false)
        {
           return WithLogInternal(query, forceLog);
        }

        private static ISearch<T> WithLogInternal<T>(this ISearch<T> query, bool forceLog = false)
        {
            var shouldLogQuery = forceLog || EnableLogQuery;
            if (!shouldLogQuery)
            {
                return query;
            }

            return new Search<T, IQuery>(query, context =>
            {
                try
                {
                    var jsonBody = JsonConvert.SerializeObject(context.RequestBody);
                    InjectServicesHelper.WebLogger.Information($"Episerver find request data - {jsonBody}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });
        }
        
        public static ITypeSearch<T> FilterForEveryone<T>(
            this ITypeSearch<T> query) where T: class
        {
            return query.Filter(s=>!s.MatchTypeHierarchy(typeof(IContentSecurable)) 
                                   | (s as IContentSecurable).RolesWithReadAccess().Match("Everyone"));
        }
        
    }
}