using System.Collections.Generic;
using EPiServer.DataAbstraction;

namespace Ericsson.Website.Reports.Pages.ViewModels
{
    public class PagesReportViewModel
    {
        public int ReportType { get; set; }

        public IList<LanguageBranch> LanguageBranches { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }
    }
}
