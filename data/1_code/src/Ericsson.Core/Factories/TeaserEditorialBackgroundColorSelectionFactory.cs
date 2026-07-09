using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Factories;

public class TeaserEditorialBackgroundColorSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var defaultItem = new SelectItem {Value = "", Text = "No color"};
        metadata.InitialValue = defaultItem;

        return new List<SelectItem>
        {
            defaultItem,
            new() { Value = "bgc-blue", Text = "Blue" },
            new() { Value = Global.Theme.LightGrey, Text = "Light Grey" },
        };
    }
}