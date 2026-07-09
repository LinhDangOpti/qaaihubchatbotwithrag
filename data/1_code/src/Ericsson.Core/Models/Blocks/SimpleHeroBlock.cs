using System.ComponentModel.DataAnnotations;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using static Ericsson.Core.Global;
namespace Ericsson.Core.Models.Blocks;

[ContentType(DisplayName = "Simple hero", GUID = "EED39EEE-4BBF-49AD-AB23-2ED6B422E2DC", Description = " ",
    Order = 30,
    GroupName = TypeGroupNames.Heros)]
[SiteImageUrl(StaticGraphicsFolderPath + "simple-hero-block.png")]
public class SimpleHeroBlock : BaseHeroBlock
{
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 110)]
    public virtual bool UseHeroH1 { get; set; }
    
    [CultureSpecific]
    [Display(Order = 170, GroupName = TabGroupNames.Content)]
    public virtual bool EnableQuickLinks { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 180)]
    public virtual LinkItemCollection Links { get; set; }

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        EnableQuickLinks = false;
        UseHeroH1 = true;
    }
}
