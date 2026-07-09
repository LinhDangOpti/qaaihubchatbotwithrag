using System.Collections.Generic;
using System.IO;
using EPiServer.Core;
using Ericsson.Website.Reports.ContentMailOwner.Models.Request;
using Ericsson.Website.Reports.ContentMailOwner.Models.Response;

namespace Ericsson.Website.Reports.ContentMailOwner.Services
{
    public interface IContentMailReportService
    {
        /// <summary>
        /// get all report of mail owner
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        MailOwnerReportResponse GetReports(MailOwnerSearchRequest query);

        /// <summary>
        /// get all page data that satify the query
        /// </summary>
        /// <param name="query"></param>
        /// <param name="total"></param>
        /// <returns></returns>
        ICollection<PageData> SearchPages(MailOwnerSearchRequest query, out int total);

        /// <summary>
        /// export all data that sastify the query
        /// </summary>
        /// <param name="query"></param>
        /// <returns>memory stream of export data</returns>
        MemoryStream ExportAll(MailOwnerSearchRequest query);
    }
}
