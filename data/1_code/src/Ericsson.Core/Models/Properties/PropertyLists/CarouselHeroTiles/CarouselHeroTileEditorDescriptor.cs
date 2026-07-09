using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.PropertyLists.CarouselHeroTiles
{
    public class CarouselHeroTileEditorDescriptor : CollectionEditorDescriptor<CarouselHeroTile>
    {
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            base.ModifyMetadata(metadata, attributes);
        }
    }
}
