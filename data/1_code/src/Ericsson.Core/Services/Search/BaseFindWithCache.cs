using EPiServer.Find;
using EPiServer.Find.Api;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Search.GenericSearch.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Search
{
    /// <summary>
    /// Query content from find index with auto using memory caching to reduce hit to find index
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    public abstract class BaseFindWithCache<TResult> where TResult : BaseSearchDetailItem
    {
        protected IWebsiteCache WebsiteCache = ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();
        protected IWebsiteLogger WebsiteLogger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        
        /// <summary>
        /// Search content from find index
        /// </summary>
        /// <param name="cacheKey">unique cache key to store after find from index (usually use parameters...)</param>
        /// <param name="queryFunc">Index query builder expression</param>
        /// <param name="pageNumber">page number</param>
        /// <param name="pageSize">page size</param>
        /// <param name="cacheReducer">cache reducer - which modified search data to a softer model before we stored it to memory</param>
        /// <param name="includeFields">specific fields of TResult need to include to response - if leave it empty all fields will be included to response
        /// - all properties not in this list will be ignored - reduce bandwidth between client and server</param>
        /// <param name="additionalPopulateAction">additional action for response data</param>
        /// <returns></returns>
        public async Task<SearchContentResponse<TResult>> SearchContents(
            string cacheKey, Func<ISearch<TResult>> queryFunc,
            int pageNumber = 1, int pageSize = 10,
            Action<SearchContentResponse<TResult>> cacheReducer = null,
            List<string> includeFields = null,
            Action<TResult, SearchHit<TResult>> additionalPopulateAction = null)
        {
            try
            {
                cacheKey = $"{cacheKey}_pageSize:{pageSize}_pageNumber:{pageNumber}";
                if (WebsiteCache.TryGet<SearchContentResponse<TResult>>(cacheKey, out var cacheData))
                {
                    return cacheData;
                }

                var dataSearch = await QueryAsync(queryFunc(), pageNumber, pageSize, includeFields, additionalPopulateAction);
                if (dataSearch?.IsSuccess != true)
                {
                    return dataSearch;
                }
                cacheReducer?.Invoke(dataSearch);
                WebsiteCache.Insert(cacheKey, dataSearch, WebsiteCache.GetCacheEvictionPolicy());

                return dataSearch;
            }
            catch (Exception e)
            {
                WebsiteLogger.Error(e, "SearchContents fail");
                throw;
            }

        }

        public async Task<SearchContentResponse<TResult>> QueryAsync(ISearch<TResult> query, int pageNumber, int pageSize, List<string> includeFields = null, Action<TResult, SearchHit<TResult>> additionalPopulateAction = null)
        {
            return await Task.Run(() =>
            {
                var result = new SearchContentResponse<TResult>()
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
                try
                {
                    var clock = Stopwatch.StartNew();
                    var offset = pageNumber > 0 ? (pageNumber - 1) * pageSize : 0;
                    var searchResults = query.Skip(offset).Take(pageSize).GetResult();

                    clock.Stop();
                    result.QueryTime = clock.ElapsedMilliseconds;

                    result.Data = DefaultPopulateSearchContent(searchResults, includeFields, additionalPopulateAction);

                    return result;
                }
                catch (Exception e)
                {
                    WebsiteLogger.Error(e, "QueryAsync fail");
                    result.ErrorMessage = $"search error {e.Message}";
                    return result;
                }
            });
        }

        
        /// <summary>
        /// Mapping find index item to response item
        /// </summary>
        /// <param name="searchResults">search index items</param>
        /// <param name="includeFields">specific fields of TResult need to include to response - if leave it empty all fields will be included to response
        /// - all properties not in this list will be ignored - reduce bandwidth between client and server</param>
        /// <param name="additionalPopulateAction">additional action for response data</param>
        /// <returns>List response results</returns>
        private List<TResult> DefaultPopulateSearchContent(SearchResults<TResult> searchResults, List<string> includeFields = null, Action<TResult, SearchHit<TResult>> additionalPopulateAction = null)
        {
            
            // only include fields will be set value, otherwise, value will be null
            var ignorePropertiesInfo = includeFields?.Any() == true
                ? typeof(TResult).GetProperties()
                    .Where(m => m.CanWrite && !includeFields.Exists(n => n.Equals(m.Name, StringComparison.OrdinalIgnoreCase))).ToList() : new List<PropertyInfo>(0);

            var itemsResponse = searchResults.Hits.Select(m =>
            {
                var doc = m.Document;
                additionalPopulateAction?.Invoke(doc, m);
                if (ignorePropertiesInfo.Any())
                {
                    ignorePropertiesInfo.ForEach(ignorePropertyInfo =>
                    {
                        ignorePropertyInfo.SetValue(doc, null);
                    });
                }
                return doc;
            }).ToList();
            return itemsResponse;
        }
    }
}
