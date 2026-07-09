using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ImageGallery;

public class ImageGalleryTypeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return new List<SelectItem>
        {
            new() {Value = Global.ImageGalleryTypes.Large, Text = Global.ImageGalleryTypes.Large},
            new() {Value = Global.ImageGalleryTypes.Small, Text = Global.ImageGalleryTypes.Small},
        };
    }
}