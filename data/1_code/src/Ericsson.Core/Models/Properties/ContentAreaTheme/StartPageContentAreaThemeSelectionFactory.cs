using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ContentAreaTheme;

public class StartPageContentAreaThemeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var defaultItem = new SelectItem {Value = Global.Theme.BgWhite, Text = "White"};

        if (metadata != null)
        {
            metadata.InitialValue = defaultItem;
        }

        return new List<SelectItem>
        {
            defaultItem,
            new() {Value = Global.Theme.LightGrey, Text = "Light grey"},
            new() {Value = Global.Theme.DarkGrey, Text = "Dark grey"}
        };
    }
}