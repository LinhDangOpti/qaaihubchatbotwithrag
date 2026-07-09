using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Tools.PortfolioFaker.Models.SelectionFactory;

public class HttpStatusCodeFakerSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return
        [
            new SelectItem { Text = "", Value = "" },
            new SelectItem { Text = "400 - Bad Request", Value = "400" },
            new SelectItem { Text = "401 - Unauthorized", Value = "401" },
            new SelectItem { Text = "403 - Forbidden", Value = "403" },
            new SelectItem { Text = "404 - Not Found", Value = "404" },
            new SelectItem { Text = "500 - Internal Server Error", Value = "500" },
            new SelectItem { Text = "502 - Bad Gateway", Value = "502" },
            new SelectItem { Text = "503 - Service Unavailable", Value = "503" },
            new SelectItem { Text = "504 - Gateway Timeout", Value = "504" }
        ];
    }
}