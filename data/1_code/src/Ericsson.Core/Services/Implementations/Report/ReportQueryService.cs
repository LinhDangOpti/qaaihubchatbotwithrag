using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using Ericsson.Core.Services.Interfaces.Report;
using Microsoft.AspNetCore.Http;
using System;
using System.Globalization;
using System.Linq;

namespace Ericsson.Core.Services.Implementations.Report
{
    /// <summary>
    /// Service used to create custom report using database query
    /// </summary>
    public class ReportQueryService : IReportQueryService
    {
        private int _rowCount;
        private readonly IReportFilterService _reportFilterService;
        private readonly IContentRepository _contentRepository;
        private readonly IContentReportQueryService _reportQueryService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReportQueryService(
          IContentRepository contentRepository,
          IReportFilterService reportFilterService,
          IContentReportQueryService contentReportQueryService, 
          IHttpContextAccessor httpContextAccessor)
        {
            _contentRepository = contentRepository;
            _reportFilterService = reportFilterService;
            _reportQueryService = contentReportQueryService;
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetRowCount(ContentReportQueryType reportQueryType,
          PageReference startPage,
          DateTime startDate,
          DateTime stopDate,
          string languageId,
          bool changedByCurrentUser,
          out int rowCount)
        {
            rowCount = _rowCount;
            return _rowCount;
        }

        public PageDataCollection GetPages(ContentReportQueryType reportQueryType,
          PageReference startPage,
          DateTime? startDate,
          DateTime? stopDate,
          string languageId,
          bool changedByCurrentUser,
          string sortExpression,
          int startRowIndex,
          int maximumRows,
          out int rowCount)
        {
            if (maximumRows <= 0)
                maximumRows = int.MaxValue;
            var num = startRowIndex / maximumRows;
            var str = changedByCurrentUser ? _httpContextAccessor.HttpContext?.User.Identity?.Name : null;
            var sortDirection = 0;
            var reportSortColumn = ContentReportSortColumn.StartPublish;
            if (!string.IsNullOrEmpty(sortExpression))
            {
                var strArray = sortExpression.Split(' ');
                reportSortColumn = (ContentReportSortColumn)Enum.Parse(typeof(ContentReportSortColumn), strArray[0]);
                if (strArray.Length == 2 && string.Equals(strArray[1], "DESC", StringComparison.OrdinalIgnoreCase))
                    sortDirection = 1;
            }
            var cultureInfo = string.IsNullOrEmpty(languageId) ? null : CultureInfo.GetCultureInfo(languageId);
            var query = new ContentReportQuery
            {
                Root = startPage,
                StartDate = startDate,
                EndDate = stopDate,
                Language = cultureInfo,
                ChangeBy = str,
                SortColumn = reportSortColumn,
                SortDirection = sortDirection,
                PageSize = maximumRows,
                PageNumber = num,
                TypeOfQuery = reportQueryType,
            };
            ref var local = ref _rowCount;
            var source = _reportQueryService.Get(query, out local);
            rowCount = _rowCount;
            var pages = new PageDataCollection(source.Count());
            foreach (var contentLink in source)
            {
                if (_contentRepository.Get<IContent>(contentLink) is PageData page)
                    pages.Add(page);
            }
            _reportFilterService.ReplaceAccessDeniedPages(pages);
            return pages;
        }
    }
}