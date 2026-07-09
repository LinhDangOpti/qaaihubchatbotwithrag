using System;

namespace Ericsson.Website.Reports.Pages.ViewModels
{
    public class PagesReportQueryModel
    {
        public int ReportType { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int StartPage { get; set; }

        public bool PublishedByMe { get; set; }

        public string LanguageBranch { get; set; }

        public int PageSize { get; set; } = 20;

        public int PageNumber { get; set; }
    }
}