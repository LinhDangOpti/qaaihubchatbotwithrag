using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ChartScaleTypeSelector;

public class ChartScaleTypeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return new List<SelectItem>
        {
            new() {Value = "time", Text = "Timeline"},
            new() {Value = "point", Text = "Text"},
        };
    }
}