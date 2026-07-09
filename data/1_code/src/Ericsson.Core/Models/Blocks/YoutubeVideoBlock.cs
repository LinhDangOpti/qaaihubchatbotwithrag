using EPiBootstrapArea;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using System;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "YouTube video", GUID = "71a15418-02d6-465d-961d-78811d56aa69", Description = "Contain the YouTube video information",
        Order = 45,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "video-icon.png")]
    [Access(Roles = AuthorizationRoleGroup.AdminGroup)]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class YoutubeVideoBlock : VideoBlock, IAllowedInXhtmlString
    {
        #region Content Tab

        [JsonIgnore]
        [CultureSpecific]
        [Display(Name = "YouTube video id or URL", Description = "The Youtube video's ID or URL", GroupName = TabGroupNames.Content, Order = 10)]
        public override string VideoEntry { get; set; }

        #endregion

        #region Hidden properties

        [ScaffoldColumn(false)]
        [CultureSpecific]
        public override ContentReference QBankMediaFile { get; set; }

        #endregion

    }
}