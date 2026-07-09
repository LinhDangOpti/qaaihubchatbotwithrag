using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.HeadingPlacement;
using Ericsson.Core.Models.Properties.HighlightedHeadingSize;
using Ericsson.Core.Models.Properties.HighlightedTheme;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Highlighted text", GUID = "F0BEA391-9DCB-4E2D-811E-A46FD1EE596A",
        Description = "Used for adding left aligned text with option to highlight text. Can be used for e.g. quotes.",
        Order = 100,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "highlighted-text-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class HighlightedTextBlock : SiteBlockData, IAllowedInXhtmlString
    {

        [CultureSpecific]
        [UIHint("LargeTextBox")]
        [Display(Name = "Title", GroupName = TabGroupNames.Content, Order = 100)]
        public virtual string Title { get; set; }

        [CultureSpecific]
        [Display(Name = "Heading size", GroupName = TabGroupNames.Content, Order = 200)]
        [SelectOne(SelectionFactoryType = typeof(HighlightedHeadingSize))]
        [NotShowInTranslationView]
        public virtual string HeadingSize { get; set; }

        [CultureSpecific]
        [Display(Name = "Heading placement", GroupName = TabGroupNames.Content, Order = 300)]
        [SelectOne(SelectionFactoryType = typeof(HeadingPlacementSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string HeadingPlacement { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 400)]
        [UIHint(CustomTinyMceNoClassEditorDescriptor.CustomTinyNoClassHint)]
        public virtual XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [Display(Name = "Theme", GroupName = TabGroupNames.Content, Order = 50)]
        [SelectOne(SelectionFactoryType = typeof(HighlightedThemeColorSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string Theme { get; set; }

        [ScaffoldColumn(true)]
        [Ignore]
        public bool IsInXhtmlString { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            Theme = Global.Theme.Blue;
            HeadingSize = Global.HeadingSize.H3;
        }
    }
}