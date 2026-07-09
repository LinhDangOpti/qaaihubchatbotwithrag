using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Models.ViewModels.Pages;

public class EtrReportPageModel : PageViewModel<EtrReportPage>
{
    public string AuthorNames { get; set; }
    public string ImageUrl { get; set; }
    public EtrReportPageModel(EtrReportPage currentPage) : base(currentPage)
    {
        AuthorNames = string.Empty;
        ImageUrl = string.Empty;
    }
}