using EPiServer.Core;

namespace Ericsson.Core.Services.Interfaces.Report
{
    public interface IReportFilterService
    {
        void ReplaceAccessDeniedPages(PageDataCollection pages);
    }
}
