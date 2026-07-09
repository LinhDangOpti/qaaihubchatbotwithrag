using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.Core;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "8BF6F737-5C40-4815-852D-BBC84F428786",
    Order = 87,
    GroupName = TypeGroupNames.Content)]
[SiteImageUrl(StaticGraphicsFolderPath + "highlighted-teaser-block.png")]
[DefaultDisplayOption(ContentAreaTags.HalfWidth)]
public class ExpandingTextBlock : SiteBlockData
{
    [Display(GroupName = TabGroupNames.Content, Order = 100)]
    [CultureSpecific]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 200)]
    public virtual XhtmlString Text { get; set; }
    
    [Display(GroupName = TabGroupNames.Content, Order = 300)]
    [CultureSpecific]
    public virtual bool IsSmallPreview { get; set; }
    
}