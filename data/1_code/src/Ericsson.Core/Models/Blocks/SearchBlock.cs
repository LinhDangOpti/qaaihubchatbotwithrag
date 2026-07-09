using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(
        GUID = "0FFDB5FA-6E4C-4C22-9F54-D47BA7428813",
        Order = 20,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "search-page.jpg")]
    public class SearchBlock : SiteBlockData
    {
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 100)]
        public virtual string Heading { get; set; }
    }
}