using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.MediaWithOffsetInfo;

public class TextBoxPositionSelectionFactory : ISelectionFactory
{
    public static string LeftCssClass => "row-reverse";
    
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return
        [
            new SelectItem { Text = "Right", Value = string.Empty },
            new SelectItem { Text = "Left", Value = LeftCssClass }
        ];
    }
}