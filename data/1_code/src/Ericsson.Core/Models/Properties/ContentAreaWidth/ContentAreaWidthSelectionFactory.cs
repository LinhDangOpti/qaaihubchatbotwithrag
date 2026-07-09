using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ContentAreaWidth;

public class ContentAreaWidthSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var defaultItem = new SelectItem { Text = ContentAreaWidthConstant.WideText, Value = ContentAreaWidthConstant.WideValue };
        if (metadata != null)
        {
            metadata.InitialValue = defaultItem;
        }
        return new List<SelectItem>
        {
            defaultItem,
            new() {Text = ContentAreaWidthConstant.NarrowText, Value = ContentAreaWidthConstant.NarrowValue},
            new() {Text = ContentAreaWidthConstant.FullText, Value = ContentAreaWidthConstant.FullValue}
        };
    }
}