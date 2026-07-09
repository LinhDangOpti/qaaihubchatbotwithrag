using System.Collections.Generic;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Properties.PropertyLists.SmallCarouselTiles;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "46214AA6-644B-4AC4-9290-B7508512683D", Order = 139, GroupName = TypeGroupNames.Content)]
[SiteImageUrl(StaticGraphicsFolderPath + "carousel-block.png")]
[AvailableForContentArea(ContentType = typeof(StartPage))]
[AllowedBlocksInTinyMce(typeof(StartPage))]
public class SmallCarouselBlock : SiteBlockData, IFullWidthBlock
{
    [CultureSpecific]
    [EditorDescriptor(EditorDescriptorType = typeof(SmallCarouselTileEditorDescriptor))]
    [FriendlyUrlItemList(nameof(SmallCarouselTile.Link), null)]
    [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
    public virtual IList<SmallCarouselTile> Tiles { get; set; }
}