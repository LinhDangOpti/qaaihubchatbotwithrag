using System.Collections.Generic;

namespace Ericsson.Website.Reports.Pages.ViewModels
{
    public class PagesReportResponseModel
    {
        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }

        public IList<PageModel> Data { get; set; }

        public bool Success { get; set; }

    }
}