using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties;

public class AlignCssClassSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return new List<SelectItem>
        {
            new() {Text = "Align left", Value = string.Empty},
            new() {Text = "Align center", Value = "align--center"},
        };
    }
}