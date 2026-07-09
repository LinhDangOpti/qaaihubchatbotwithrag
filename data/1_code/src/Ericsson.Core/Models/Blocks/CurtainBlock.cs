using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Curtain block", GUID = "B6555306-DC6E-4348-8E59-79027588A750",
        Description = "",
        Order = 40,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "counter-ticker-block.png")]
    [AvailableForContentArea(ContentType = typeof(StartPage))]
    [AllowedBlocksInTinyMce(typeof(StartPage))]
    public class CurtainBlock : SiteBlockData, IFullWidthBlock
    {
        public const int MaxCurtainItems = 3;

        [CultureSpecific]
        [ListItems(MaxCurtainItems, MaxCurtainItems,
            ErrorMessage = "\"Curtain items detail\" must contain exactly 3 items.")]
        public virtual IList<CurtainItemDetailBlock> CurtainDetailItems { get; set; }

        [SelectOne(SelectionFactoryType = typeof(CurtainIndexSelectFactory))]
        [Range(1, MaxCurtainItems)]
        public virtual int ActiveIndex { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            ActiveIndex = 1;
        }
    }

    public class CurtainIndexSelectFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return Enumerable.Range(1, CurtainBlock.MaxCurtainItems)
                .Select(index => new SelectItem {Text = index.ToString(), Value = index});
        }
    }
}