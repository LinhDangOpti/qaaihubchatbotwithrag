using System.Collections.Generic;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(
        GUID = "0EEDC5FA-6E4C-4C22-9F54-D47BA7428813",
        Order = 37,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "search-page.jpg")]
    [AllowedBlocksInTinyMce]
    public class OrderedListBlock : SiteBlockData, IFullWidthBlock
    {
        [CultureSpecific]
        [NullableListItem(2, 8, false, PropertyName = "Ordered List")]
        [Display(GroupName = TabGroupNames.Content, Order = 100)]

        public virtual IList<OrderedListItemBlock> OrderedList { get; set; }
    }
}