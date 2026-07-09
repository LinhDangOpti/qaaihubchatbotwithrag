using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Divider line", GUID = "70BA3D32-5C4F-4C0C-CB43-542361A95847",
        Description = "Create a divider line on the page",
        Order = 50,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.FullWidth)]
    public class DividerBlock : StyleBlockData
    {
        [UIHint("LargeTextBox")]
        [Display(GroupName = TabGroupNames.Content, Order = 10)]
        [CultureSpecific]
        public virtual string Heading { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 20)]
        [CultureSpecific]
        public virtual bool HideDivider { get; set; }
    }
}