using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.MarketoBlock;

public class RedirectOptionsSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        yield return new SelectItem { Text = "'Thank you' message", Value = Global.MarketoRedirect.Message };
        yield return new SelectItem { Text = "'Thank you' page", Value = Global.MarketoRedirect.Url};
        yield return new SelectItem { Text = "Popup", Value = Global.MarketoRedirect.Popup };
    }
}