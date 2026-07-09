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
    [ContentType(DisplayName = "Media", GUID = "75e6fd8f-b7a6-4adb-83ba-60ae816cc847", Description = "Contain the Kaltura video information",
        Order = 130,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "video-icon.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class KalturaVideoBlock : VideoBlock, IAllowedInXhtmlString
    {
        #region Content Tab

        [JsonIgnore]
        [CultureSpecific]
        [UIHint("KalturaIdPicker")]
        [Display(Name = "Kaltura video id", Description = "Youtube URL can also be used, but Youtube videos may not display for all markets. Note! It's not possible to use links for audio.", GroupName = TabGroupNames.Content, Order = 10)]
        [NotShowInTranslationView]
        public override string VideoEntry { get; set; }

		#endregion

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