using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ContentAreaWidth;

public class ContentAreaPromoWidthSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var defaultItem = new SelectItem
            { Text = ContentAreaWidthConstant.PromoNormalText, Value = ContentAreaWidthConstant.PromoNormalValue };
        if (metadata != null)
        {
            metadata.InitialValue = defaultItem;
        }

        return new List<SelectItem>
        {
            defaultItem,
            new() { Text = ContentAreaWidthConstant.PromoWideText, Value = ContentAreaWidthConstant.PromoWideValue }
        };
    }
}