using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api.Querying;
using EPiServer.Find.Api.Querying.Filters;
using EPiServer.Find.Api.Querying.Queries;
using EPiServer.Find.Framework;
using EPiServer.Find.Helpers.Text;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.Extensions.Find;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Blocks.GenericSearch;
using Ericsson.Core.Services.Search.GenericSearch.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using EPiServer.Find.Cms;

namespace Ericsson.Core.Services.Search.GenericSearch
{
    [ServiceConfiguration(ServiceType = typeof(IGenericSearchService<GenericSearchItem>), Lifecycle = ServiceInstanceScope.Scoped)]
    public class GenericSearchService : BaseFindWithCache<GenericSearchItem>, IGenericSearchService<GenericSearchItem>
    {
        private readonly IContentRepository _contentRepository;
        public GenericSearchService(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<SearchContentResponse<GenericSearchItem>> Search(string blockId, string searchText, int pageNumber, string searchLanguage)
        {
            ArgumentNullException.ThrowIfNull(blockId);
            ArgumentNullException.ThrowIfNull(searchLanguage);

            var loaderOptions = new LoaderOptions()
                .Add(LanguageLoaderOption.FallbackWithMaster(new CultureInfo(searchLanguage)));

            if (!ContentReference.TryParse(blockId, out var blockReference) || !_contentRepository.TryGet<GenericSearchBlock>(blockReference, loaderOptions, out var existedBlock))
            {
                throw new Exception("Block is not existed");
            }

            return await Search(existedBlock, searchText, pageNumber, searchLanguage);
        }

        public async Task<SearchContentResponse<GenericSearchItem>> Search(GenericSearchBlock block, string searchText, int pageNumber, string searchLanguage)
        {
            var rootSearchCacheKey = $"searchLanguage:{searchLanguage}_root";
            if (!ContentReference.IsNullOrEmpty(block.SearchRoot))
            {
                rootSearchCacheKey += $"{block.SearchRoot.ID}";
                if (block.IncludeSubfolder)
                {
                    rootSearchCacheKey = $"{rootSearchCacheKey}_recursive";
                }

                rootSearchCacheKey = $"{rootSearchCacheKey}_{block.SearchRoot}";
            }

            var commonTagsKey = block.BuildCommonCacheKey(searchText);

            var blockCommonCacheKey = $"{rootSearchCacheKey}_{commonTagsKey}";
            // get 100 items then distinct and order - due to the order requirement, can't order in find index, need collect to memory then re-order
            var searchResponse = await SearchContents(blockCommonCacheKey,
                () => BuildAutoCompleteQuery(block, searchText),
                pageNumber, 100,
                (responseData) => OrderAndPopulateContentData(responseData, block, searchLanguage),
                additionalPopulateAction: (item, hit) =>
                {
                    item.Score = hit.Score;
                });

            return searchResponse;
        }

        #region Builder query area

        /// <summary>
        /// Build auto complete query
        /// </summary>
        /// <param name="block">generic block to get filter settings</param>
        /// <param name="searchText">search text</param>
        /// <returns></returns>
        private ISearch<GenericSearchItem> BuildAutoCompleteQuery(GenericSearchBlock block, string searchText)
        {
            searchText = FormatSearchText(searchText);
            var baseQuery = SearchClient.Instance.Search<PublicContentPage>(Language.None)
                .WithContentInternalTags(block.InternalTags)
                .WithContentTypeTag(block.ContentTypeTags)
                .WithContentTags(block.CategoryTags)
                .WithMarketTags(block.MarketTags);

            if (!ContentReference.IsNullOrEmpty(block.SearchRoot))
            {
                baseQuery = baseQuery.WithAncestor(block.SearchRoot, true,
                    includeDescendant: block.IncludeSubfolder);
            }

            baseQuery = baseQuery.ApplyCommonFilter().FilterOnCurrentSite();
            // with search text query, need to build specific score boost
            if (searchText.IsNotNullOrEmpty())
            {
                Expression<Func<PublicContentPage, string>> fieldSelector = block.UsingNameForSearch
                    ? page => page.Name
                    : page => page.Heading;

                void BuildSearchTextQuery(ISearchContext context)
                {
                    var query = new BoolQuery()
                    {
                        Should = {
                            BuildSearchContainsQuery(context, searchText, fieldSelector),
                            BuildSearchPrefixQuery(searchText, fieldSelector)
                        },
                        MinimumNumberShouldMatch = 1
                    };
                    if (context.RequestBody.Query != null)
                    {
                        query.Must.Add(context.RequestBody.Query);
                    }

                    context.RequestBody.Query = query;
                }

                baseQuery = new Search<PublicContentPage, IQuery>(baseQuery, BuildSearchTextQuery);

            }
            var searchQuery = baseQuery.Select(m => new GenericSearchItem()
            {
                Id = m.ContentLink.ID,
                HeadingFromFind = m.Heading,
                Name = m.Name,
                PublishDate = m.EricssonStartPublish(),
                IsMasterLanguage = m.IsMasterLanguageBranch,
                Language = m.Language.Name,
            });
            return searchQuery;
        }

        /// <summary>
        /// Query search text as prefix
        /// </summary>
        /// <param name="searchText">search text</param>
        /// <param name="fieldSelector">field to query prefix</param>
        /// <returns></returns>
        private IQuery BuildSearchPrefixQuery(string searchText, Expression<Func<PublicContentPage, string>> fieldSelector)
        {
            var fieldName = GetFieldNameInFind(fieldSelector, FieldType.Lowercase);

            // prefix search consider as the 
            var prefixQuery = new ConstantScoreQuery(new PrefixFilter(fieldName, searchText))
            {
                Boost = 10000
            };
            return prefixQuery;
        }

        /// <summary>
        /// Query search text as contains text
        /// </summary>
        /// <param name="context">search context</param>
        /// <param name="searchText">search text</param>
        /// <param name="fieldSelector">field to query search text</param>
        /// <returns></returns>
        private IQuery BuildSearchContainsQuery(ISearchContext context, string searchText, Expression<Func<PublicContentPage, string>> fieldSelector)
        {
            var fieldNameForAnalyzed = GetFieldNameInFind(fieldSelector);

            // the contains mode is consider second highest weight for query search text
            var containsQuery = new BoolQuery()
            {
                MinimumNumberShouldMatch = 1,
                Boost = 1000
            };

            if (searchText.IsNullOrWhiteSpace())
            {
                return containsQuery;
            }

            var wordsSearch =
                BuildMultiFieldQueryStringQuery(searchText, fieldNameForAnalyzed, 20, context.Analyzer);
            containsQuery.Should.Add(wordsSearch);
            var textList = searchText.Split(" ").Select(m => m.Trim()).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();

            // need to split search text to multiple part
            // 1. full search text query - highest prioritize => match => highest score
            // 2. full search text query - search ignore last word - due to last word can be incomplete words - user's typing
            // 3. search last word as prefix of phase - lowest score
            if (textList.Count > 1)
            {
                var fullSearchTextQuery = BuildMultiFieldQueryStringQuery($@"""{searchText}""", fieldNameForAnalyzed, 500, context.Analyzer);
                containsQuery.Should.Add(fullSearchTextQuery);

                // search ignore last word
                if (textList.Count > 2)
                {
                    var phaseIgnoreLastWordString = string.Join(" ", textList.Take(textList.Count - 1));
                    var phaseQueryIgnoreLastWord = BuildMultiFieldQueryStringQuery($@"""{phaseIgnoreLastWordString}""",
                        fieldNameForAnalyzed, 300, context.Analyzer);
                    containsQuery.Should.Add(phaseQueryIgnoreLastWord);
                }
            }

            // with last word we search it as prefix of phase
            var searchWithWildCardText = textList.LastOrDefault();
            var lastWordWildCardSearch =
                BuildMultiFieldQueryStringQuery($@"{searchWithWildCardText}*", fieldNameForAnalyzed, 0, context.Analyzer);
            containsQuery.Should.Add(lastWordWildCardSearch);

            return containsQuery;
        }

        #region helper region

        private string GetFieldNameInFind(Expression<Func<PublicContentPage, string>> fieldSelector,
            FieldType fieldType = FieldType.Standard)
        {
            return fieldType switch
            {
                FieldType.Standard => SearchClient.Instance.Conventions.FieldNameConvention.GetFieldNameForAnalyzed(
                    fieldSelector),
                FieldType.Lowercase => SearchClient.Instance.Conventions.FieldNameConvention.GetFieldNameForLowercase(
                    fieldSelector),
                _ => SearchClient.Instance.Conventions.FieldNameConvention.GetFieldNameForAnalyzed(fieldSelector)
            };
        }
        private MultiFieldQueryStringQuery BuildMultiFieldQueryStringQuery(string text, string fieldName, double boost, Language language = null)
        {
            language ??= Language.None;
            return new MultiFieldQueryStringQuery(text)
            {
                Fields = new List<string>() { fieldName },
                Analyzer = language.QueryAnalyzer,
                Boost = boost
            };
        }

        private void OrderAndPopulateContentData(SearchContentResponse<GenericSearchItem> searchDataResponse, GenericSearchBlock block, string searchLanguage)
        {
            if (searchDataResponse?.Data?.Any() != true)
            {
                return;
            }

            var result = new List<GenericSearchItem>();
            Func<GenericSearchItem, string> headingFilter =
                block.UsingNameForSearch
                    ? item => item.Name
                    : item => item.HeadingFromFind;

            var itemsByIdWithOrder = searchDataResponse.Data
                .Select(m =>
                {
                    m.Heading = headingFilter(m);
                    return m;
                })
                .GroupBy(m => $"{m.Heading}_{m.Id}")
                .Where(i => i.Any())
                .OrderByDescending(m =>
                {
                    var sortOrder = m.Max(n => n.Score) ?? int.MinValue;
                    return sortOrder;
                }).ThenBy(m => m.Key);

            foreach (var itemById in itemsByIdWithOrder
                         .TakeWhile(_ => result.Count != block.NumberOfShowingItems))
            {
                var prioritizeItem = itemById.OrderByDescending(item =>
                {
                    // if is master => show content 
                    double sortOrder = item.IsMasterLanguage
                        ? 100
                        // => if not => check is current lang
                        : item.Language.Equals(searchLanguage, StringComparison.OrdinalIgnoreCase)
                            ? 50
                            : 0;
                    sortOrder += item.Score ?? int.MinValue;
                    return sortOrder;
                }).ThenBy(m => m.Heading).FirstOrDefault();
                if (prioritizeItem == null)
                {
                    continue;
                }
                result.Add(prioritizeItem);
            }

            searchDataResponse.Data = result;
        }

        /// <summary>
        /// Replace all unnecessary space of search text
        /// </summary>
        /// <param name="searchText">search text</param>
        /// <returns></returns>
        private string FormatSearchText(string searchText)
        {
            if (searchText.IsNullOrWhiteSpace())
            {
                return string.Empty;
            }

            searchText = searchText.ToLowerInvariant().Trim();
            while (searchText.IndexOf("  ", StringComparison.Ordinal) > -1)
            {
                searchText = searchText.Replace("  ", " ");
            }

            return searchText;
        }

        private enum FieldType
        {
            Standard,
            Lowercase
        }
        #endregion

        #endregion
    }

}
