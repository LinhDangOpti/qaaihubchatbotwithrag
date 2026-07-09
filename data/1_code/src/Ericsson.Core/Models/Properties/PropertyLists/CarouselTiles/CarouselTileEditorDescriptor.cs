using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles
{
    public class CarouselTileEditorDescriptor : CollectionEditorDescriptor<CarouselTile>
    {
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            GridDefinition.ExcludedColumns.Add(nameof(CarouselTile.HasImage));
            GridDefinition.ExcludedColumns.Add(nameof(CarouselTile.ImageCropOneOne));
            base.ModifyMetadata(metadata, attributes);
        }
    }
}
