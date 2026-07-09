using System.Collections.Generic;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles;
using static Ericsson.Core.Global;
namespace Ericsson.Core.Models.Blocks
{

    [ContentType(DisplayName = "Carousel block", GUID = "421B418F-22F0-40C4-9FA8-630A1F256855", Description = "",
        Order = 20,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "carousel-block.png")]
    public class CarouselBlock : SiteBlockData, IFullWidthBlock
    {
        [CultureSpecific]
        [EditorDescriptor(EditorDescriptorType = typeof(CarouselTileEditorDescriptor))]
        [FriendlyUrlItemList(nameof(CarouselTile.Button), null)]
        [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
        public virtual IList<CarouselTile> Tiles { get; set; }
    }
}