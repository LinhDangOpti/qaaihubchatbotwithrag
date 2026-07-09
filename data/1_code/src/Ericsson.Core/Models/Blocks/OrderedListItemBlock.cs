using System.ComponentModel.DataAnnotations;
using EPiServer.DataAnnotations;
using EPiServer.Web;

namespace Ericsson.Core.Models.Blocks;

[ContentType(
    GUID = "0EADC6FC-6E4C-4C22-9F54-D47BA7428813",
    AvailableInEditMode = false,
    GroupName = Global.TypeGroupNames.Content)]
[SiteImageUrl(Global.StaticGraphicsFolderPath + "search-page.jpg")]
public class OrderedListItemBlock : SiteBlockData
{
    [CultureSpecific]
    [Display(GroupName = Global.TabGroupNames.Content, Order = 100)]
    [Required]
    public virtual string Title { get; set; }

    [CultureSpecific]
    [Display(GroupName = Global.TabGroupNames.Content, Order = 200)]
    [UIHint(UIHint.Textarea)]
    public virtual string Description { get; set; }
}