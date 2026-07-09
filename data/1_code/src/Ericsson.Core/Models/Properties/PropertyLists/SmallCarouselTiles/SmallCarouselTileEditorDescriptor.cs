using System;
using System.Collections.Generic;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.PropertyLists.SmallCarouselTiles
{
    public class SmallCarouselTileEditorDescriptor : CollectionEditorDescriptor<SmallCarouselTile>
    {
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            GridDefinition.ExcludedColumns.Add(nameof(SmallCarouselTile.ContentType));
            GridDefinition.ExcludedColumns.Add(nameof(SmallCarouselTile.Date));
            base.ModifyMetadata(metadata, attributes);
        }
    }
}
