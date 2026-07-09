using EPiServer.Core;
using EPiServer.DataAbstraction;
using System;

namespace Ericsson.Core.Services.Interfaces.Report
{
    public interface IReportQueryService
    {
        int GetRowCount(ContentReportQueryType reportQueryType,
            PageReference startPage,
            DateTime startDate,
            DateTime stopDate,
            string languageId,
            bool changedByCurrentUser,
            out int rowCount);

        PageDataCollection GetPages(
            ContentReportQueryType reportQueryType,
            PageReference startPage,
            DateTime? startDate,
            DateTime? stopDate,
            string languageId,
            bool changedByCurrentUser,
            string sortExpression,
            int startRowIndex,
            int maximumRows,
            out int rowCount);
    }
}