using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(
        GUID = "0AADB5AF-7E4C-4C22-9F54-D47BA7428813",
        Order = 20,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "search-page.jpg")]
    [AvailableForContentArea(ContentType = typeof(StartPage))]
    [AllowedBlocksInTinyMce(typeof(StartPage))]
    public class FadingTextBlock : SiteBlockData
    {
        [CultureSpecific]
        [Display(Name = "TextContent", GroupName = TabGroupNames.Content, Order = 100)]
        [Required]
        public virtual XhtmlString TextContent { get; set; }
    }
}