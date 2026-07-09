using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Highlighted teaser", GUID = "AD6053B3-562C-43E6-9BF8-CB178DD48D67", 
        Description = "Used for adding centered text with option to add button. Can be used for e.g. a call to action.",
        Order = 10,
        GroupName = TypeGroupNames.Teasers)]
    [SiteImageUrl(StaticGraphicsFolderPath + "highlighted-teaser-block.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.FullWidth)]
    public class HighlightedTeaserBlock : SiteBlockData, IFullWidthBlock
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 100)]
        public virtual string Headline { get; set; }

        [CultureSpecific]
        [Display(Name = "Main content", GroupName = TabGroupNames.Content, Order = 200)]
        [UIHint(UIHint.Textarea)]
        public virtual string Text { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Button link", GroupName = TabGroupNames.Content, Order = 300)]
        public virtual Url Link { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 400)]
        [StringLength(35)]
        public virtual string LinkText { get; set; }
    }
}