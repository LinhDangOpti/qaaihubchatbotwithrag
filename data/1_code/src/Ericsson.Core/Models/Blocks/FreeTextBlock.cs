#nullable enable
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(
        GUID = "B0D29187-B772-46F3-9B12-D1341E035321",
        Order = 15,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-block-icon.png")]
    [Access(Roles = AuthorizationRoleGroup.AdminGroup)]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [AvailableForContentArea(ContentType = typeof(ApplicationPage))]
    [AvailableForContentArea(ContentType = typeof(OneColumnContainerBlock))]
    [AvailableForContentArea(ContentType = typeof(StartPage))]
    public class FreeTextBlock : StyleBlockData
    {
        [Required]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 100)]
        public virtual XhtmlString? MainBody { get; set; }
    }
}