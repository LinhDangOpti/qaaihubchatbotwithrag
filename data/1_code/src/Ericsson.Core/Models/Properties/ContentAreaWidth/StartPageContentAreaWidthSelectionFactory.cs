using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ContentAreaWidth;

public class StartPageContentAreaWidthSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var defaultItem = new SelectItem { Text = ContentAreaWidthConstant.NormalText, Value = ContentAreaWidthConstant.NormalValue };
        
        if (metadata != null)
        {
            metadata.InitialValue = defaultItem;
        }
        
        return new List<SelectItem>
        {
            new() {Text = ContentAreaWidthConstant.NarrowText, Value = ContentAreaWidthConstant.NarrowValue},
            defaultItem,
            new() {Text = ContentAreaWidthConstant.WideText, Value = ContentAreaWidthConstant.WideValue},
            new() {Text = ContentAreaWidthConstant.FullText, Value = ContentAreaWidthConstant.FullValue}
        };
    }
}