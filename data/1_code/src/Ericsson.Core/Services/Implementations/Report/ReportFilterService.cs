using EPiServer.Core;
using EPiServer.Filters;
using EPiServer.Framework.Localization;
using Ericsson.Core.Services.Interfaces.Report;

namespace Ericsson.Core.Services.Implementations.Report
{
    /// <summary>
    /// Service to work with Ericsson custom reports filters
    /// </summary>
    public class ReportFilterService : IReportFilterService
    {
        private LocalizationService _localizationService;

        public ReportFilterService(LocalizationService localizationService) => _localizationService = localizationService;

        public void ReplaceAccessDeniedPages(PageDataCollection pages)
        {
            var filterAccess = new FilterAccess();
            var dummyPage = this.CreateDummyPage();
            for (var index = pages.Count - 1; index >= 0; --index)
            {
                if (filterAccess.ShouldFilter(pages[index]))
                {
                    pages.RemoveAt(index);
                    pages.Insert(index, dummyPage);
                }
            }
        }

        private PageData CreateDummyPage()
        {
            var stringValue = _localizationService.GetString("/exceptionmanager/exceptions/exception[@type='EPiServer.Core.AccessDeniedException']/title");
            var pageData = new PageData(ContentReference.RootPage);
            pageData.Property.Add("PageName", new PropertyString(stringValue));
            return pageData;
        }
    }
}
