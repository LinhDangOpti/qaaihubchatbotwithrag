using System.Collections.Generic;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselHeroTiles;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "797B46DC-33D3-4206-BDF3-20820DCCCFEF", GroupName = Global.TypeGroupNames.Heros,Order = 20)]
    [SiteImageUrl(StaticGraphicsFolderPath + "carousel-hero-block.png")]
    public class CarouselHeroBlock : SiteBlockData, IHeroSectionItem, IFullWidthBlock
    {
        [CultureSpecific]
        [EditorDescriptor(EditorDescriptorType = typeof(CarouselHeroTileEditorDescriptor))]
        [FriendlyUrlItemList(nameof(CarouselHeroTile.Button), null)]
        [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
        public virtual IList<CarouselHeroTile> Tiles { get; set; }
    }
}