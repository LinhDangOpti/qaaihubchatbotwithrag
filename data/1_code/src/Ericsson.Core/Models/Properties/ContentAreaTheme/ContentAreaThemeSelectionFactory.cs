using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ContentAreaTheme;

public class ContentAreaThemeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return new List<SelectItem>
        {
            new() {Value = Global.Theme.BgWhite, Text = "White"},
            new() {Value = Global.Theme.LightGrey, Text = "Light grey"}
        };
    }
}