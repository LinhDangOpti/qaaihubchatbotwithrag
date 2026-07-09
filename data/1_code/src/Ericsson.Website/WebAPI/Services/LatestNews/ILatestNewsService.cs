using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.WebApi.Models.LatestNews;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ericsson.Website.WebAPI.Services.LatestNews;

public interface ILatestNewsService 
{
    /// <summary>
    /// Get the news pages (including press releases) base on filters. This method is used by latest news page.
    /// </summary>
    /// <param name="requestCacheKey"></param>
    /// <param name="typeFilters">The type filter list. (1 = All Press Release & News, 2 = General Press Release, 3 = Regulatory Press Release, 4 = News Item).</param>
    /// <param name="queryText">The query text.</param>
    /// <param name="categoryTags">The category tags.</param>
    /// <param name="locationTags">The location (market) tags.</param>
    /// <param name="language">The language.</param>
    /// <param name="fromDate">From date.</param>
    /// <param name="toDate">To date.</param>
    /// <param name="pageSize">Size of the page.</param>
    /// <param name="pageNum">The page number.</param>
    /// <returns></returns>
    PagedResultModel<PublicContentPage> GetNewsPages(string requestCacheKey, IList<int> typeFilters, string queryText, IList<int> categoryTags,
        IList<int> locationTags,
        CultureInfo language, DateTime? fromDate = null, DateTime? toDate = null, int pageSize = 10,
        int pageNum = 1);

    public PagedResultModel<PublicContentPage> GetNewsPages(LatestNewsRequest requestData, HttpContext context,
        bool isFromApi = false);

    public ListWithPagingModel<PublicContentModel> BuildApiModel(LatestNewsRequest newsRequest, HttpContext context, bool isFromApi = false, bool shouldCache = true);

}