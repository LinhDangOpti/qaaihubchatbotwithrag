using EPiBootstrapArea;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "List editorial", GUID = "EF233657-9854-BF42-5847-524861A98541", 
        Description = "Used for manually adding a list of selected links.",
        Order = 30,
        GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "list-editorial-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class ListEditorialBlock : SiteBlockData
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        [Display(GroupName = TabGroupNames.Content, Order = 200)]
        public virtual string Preamble { get; set; }

        [CultureSpecific]
        [Display(Name = "Root page", Description = "All first level pages under the chosen root page will be displayed as links.", GroupName = TabGroupNames.Content, Order = 300)]
        public virtual PageReference RootPage { get; set; }

        [CultureSpecific]
        [Display(Name = "Links", GroupName = TabGroupNames.Content, Order = 400,
            Description = "Add links manually.")]
        public virtual LinkItemCollection Links { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Button link", Order = 600, Description = "Fetch internal page/media or add email address/URL for a link", GroupName = TabGroupNames.Content)]
        public virtual Url ButtonLink { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Order = 800, GroupName = TabGroupNames.Content)]
        [StringLength(35)]
        public virtual string ButtonText { get; set; }
    }
}