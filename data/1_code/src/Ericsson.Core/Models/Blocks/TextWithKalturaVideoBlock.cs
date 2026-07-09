using EPiBootstrapArea;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Factories.Styles;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Text with media block", GUID = "F8E486ED-AC98-4BC1-A11F-1690E4CBDC49", 
        Description = "Used for adding text with option to add video. Can be used for e.g. on an article page.",
        Order = 150,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class TextWithKalturaVideoBlock : BasePlacementVideoBlock, IAllowedInXhtmlString
    {
        [JsonIgnore]
        [CultureSpecific]
        [UIHint("KalturaIdPicker")]
        [Display(Name = "Kaltura video id", Order = 120, GroupName = TabGroupNames.Content)]
        public override string VideoEntry { get; set; }
        
        [GroupingHeader("Animation effects")]
        [SelectOne(SelectionFactoryType = typeof(AnimationSelectionFactory))]
        [Display(Order = 60, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(true)]
        [NotShowInTranslationView]
        public override string StyleAnimation { get; set; }

        [Range(0, 100)]
        [Display(Order = 70, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(true)]
        public override int? StyleSpeed { get; set; }

        [SelectOne(SelectionFactoryType = typeof(OrientationSelectionFactory))]
        [Display(Order = 78, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(true)]
        [NotShowInTranslationView]
        public override string StyleOrientation { get; set; }
    }
}