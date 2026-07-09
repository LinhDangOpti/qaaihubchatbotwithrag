using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(DisplayName = "Box block", GUID = "8F8030E5-1C8E-4673-B406-8033198BCF11",
    Description = "",
    Order = 15,
    GroupName = TypeGroupNames.Content)]
[SiteImageUrl(StaticGraphicsFolderPath + "global-goals-block.png")]
[DefaultDisplayOption(ContentAreaTags.HalfWidth)]
public class BoxBlock : SiteBlockData
{
    [Display(GroupName = TabGroupNames.Content, Order = 100)]
    [ScaffoldColumn(false)]
    public virtual Url Content { get; set; }
    
    [Display(GroupName = TabGroupNames.Content, Order = 100)]
    [CultureSpecific]
    public virtual LinkItem TargetContent { get; set; }
}