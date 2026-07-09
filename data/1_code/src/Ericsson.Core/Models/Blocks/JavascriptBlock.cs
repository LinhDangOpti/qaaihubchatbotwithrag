using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using static Ericsson.Core.Global;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Javascript Block",
        GUID = "02807feb-ff10-4cef-99f4-fef82d51ebae",
        Description = "A block is needed for adding custom javascript modules to a page",
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    public class JavascriptBlock : SiteBlockData, IAllowedInXhtmlString
    {
        [CultureSpecific]
        [Display(
            Name = "Javascript code",
            Description = "Javascript include in page",
            GroupName = TabGroupNames.Content,
            Order = 50)]
        [UIHint(UIHint.Textarea)]
        [NotShowInTranslationView]
        public virtual string ScriptCode { get; set; }
    }
}