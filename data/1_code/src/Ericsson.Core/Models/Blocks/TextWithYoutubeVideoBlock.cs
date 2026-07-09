using EPiBootstrapArea;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Text with YouTube video", GUID = "D2AEF9F0-2400-463D-A5B2-2A013F6CCE46", 
        Description = "Used for adding text with option to add video. Can be used for e.g. on an article page.",
        Order = 70,
        GroupName = TypeGroupNames.Content, AvailableInEditMode = false)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    [Access(Roles = AuthorizationRoleGroup.AdminGroup)]
    public class TextWithYoutubeVideoBlock : BasePlacementVideoBlock, IAllowedInXhtmlString
    {
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [JsonIgnore]
        [CultureSpecific]
        [Display(Name = "YouTube video ID/URL", Description = "The YouTube video's ID or URL", GroupName = TabGroupNames.Content, Order = 120)]
        [NotShowInTranslationView]
        public override string VideoEntry { get; set; }

        #region Hidden properties

        [ScaffoldColumn(false)]
        [CultureSpecific]
        public override ContentReference QBankMediaFile { get; set; }

        #endregion
    }
}