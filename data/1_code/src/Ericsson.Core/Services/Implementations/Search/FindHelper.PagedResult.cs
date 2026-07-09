using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Paging;

namespace Ericsson.Core.Services.Implementations.Search;

public partial class FindHelper
{
    /// <inheritdoc />
    /// <summary>
    /// Gets the Find's search paged result with the specified query, page size and current page number.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query">The query.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (starting from 1).</param>
    /// <returns></returns>
    public PagedResultModel<T> GetPagedResult<T>(ITypeSearch<T> query, int pageSize, int pageNum) where T : PageData
    {
        var result = query.FilterForVisitor().GetContentResult();
        var pagedModel = new PagedResultModel<T>
        {
            Items = result.Items,
            PageNumber = pageNum,
            PageSize = pageSize,
            TotalMatching = result.TotalMatching
        };

        return pagedModel;
    }

    /// <summary>
    /// Gets the Find's search paged result with the specified query, page size and current page number.
    /// Note: This method will ignore current language and retrieve all language versions.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query">The query.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (starting from 1).</param>
    /// <param name="preferredCulture">The preferred culture to select page language. If supplied, will attempt to retrieve preferred language first and fallback to master</param>
    /// <param name="isGetAll">Get all items.</param>
    /// <returns></returns>
    public PagedResultModel<T> GetPagedResultAllLanguage<T>(ITypeSearch<T> query, int pageSize,
        int pageNum, CultureInfo preferredCulture = null) where T : PageData
    {
        var result = query.ExcludeDeleted().CurrentlyPublished().FilterOnReadAccess()
            .GetContentResult();

        var items = preferredCulture != null
            ? result.Items.Select(t =>
                _contentRepository.Get<T>(t.ContentLink,
                    new LoaderOptions { LanguageLoaderOption.FallbackWithMaster(preferredCulture) })).ToList()
            : result.Items;

        return new PagedResultModel<T>
        {
            SearchResult = result.SearchResult,
            Items = items,
            PageNumber = pageNum,
            PageSize = pageSize,
            TotalMatching = result.TotalMatching
        };
    }

    /// <summary>
    /// Gets the Find's search paged result with the specified query, page size and current page number.
    /// Note: This method will ignore current language and retrieve all language versions.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query">The query.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (starting from 1).</param>
    /// <param name="preferredCulture">The preferred culture to select page language. If supplied, will attempt to retrieve preferred language first and fallback to master</param>
    /// <returns></returns>
    public PagedResultModel<T> GetPagedResultAllLanguageForRelatedContent<T>(ITypeSearch<T> query, int pageSize,
        int pageNum, CultureInfo preferredCulture = null) where T : PageData
    {
        var pagedModel = GetPagedResultAllLanguage(query, pageSize, pageNum, preferredCulture);
        pagedModel.Items = pagedModel.Items.OrderByDescending(t => t.StartPublish);
        return pagedModel;
    }

    /// <summary>
    /// Gets the Find's search paged result with the specified query, page size and current page number.
    /// Note: This method will ignore current language and retrieve all language versions.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number (starting from 1).</param>
    /// <param name="preferredCulture">The preferred culture to select page language. If supplied, will attempt to retrieve preferred language first and fallback to master</param>
    /// <returns></returns>
    public PagedResultModel<PodcastPage> GetPagedResultAllLanguageForRelatedPodcast(ITypeSearch<PodcastPage> query,
        int pageSize,
        int pageNum, CultureInfo preferredCulture = null)
    {
        var pagedModel = GetPagedResultAllLanguage(query, pageSize, pageNum, preferredCulture);
        pagedModel.Items = pagedModel.Items.OrderByDescending(t => t.EpisodeNumber);
        return pagedModel;
    }

    
    /// <summary>
    /// Get paged result for RApp products, ensuring unique products by Code across all languages.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="pageSize"></param>
    /// <param name="pageNum"></param>
    /// <param name="preferredCulture"></param>
    /// <returns></returns>
    public async Task<PagedResultModel<ProductPage>> GetPagedResultAllLanguageForRAppProduct(ITypeSearch<ProductPage> query, string sorting,
        int pageSize, int pageNum, CultureInfo preferredCulture = null)
    {
        // Because of multiple language versions of the same product existing,
        // we need to first get all results, then filter for unique Codes, and finally apply paging.
        var result = await query.Take(500)
            .ExcludeDeleted().CurrentlyPublished().FilterOnReadAccess()
            .GetContentResultAsync();

        var items = preferredCulture != null
            ? result.Items.Select(t =>
                _contentRepository.Get<ProductPage>(t.ContentLink,
                    [LanguageLoaderOption.FallbackWithMaster(preferredCulture)])).ToList()
            : result.Items;

        if (result.TotalMatching <= 0)
        {
            return new PagedResultModel<ProductPage>
            {
                SearchResult = result.SearchResult,
                Items = items,
                PageNumber = pageNum,
                PageSize = pageSize,
                TotalMatching = result.TotalMatching
            };
        }

        // Paging
        var uniqueItems = items
            .DistinctBy(i => i.Code);

        if (sorting.Equals("alphabet", StringComparison.OrdinalIgnoreCase))
        {
            uniqueItems = uniqueItems.OrderBy(i => i.Name);
        }
        else
        {
            uniqueItems = uniqueItems
                .OrderBy(i => i.Name.StartsWith(Global.CompanyName, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(i => i.Name);
        }
        
        uniqueItems = uniqueItems.ToList();
        
        var pagedUniqueItems = uniqueItems
            .Skip((pageNum - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResultModel<ProductPage>
        {
            SearchResult = result.SearchResult,
            Items = pagedUniqueItems,
            PageNumber = pageNum,
            PageSize = pageSize,
            TotalMatching = uniqueItems.Count()
        };
    }
}