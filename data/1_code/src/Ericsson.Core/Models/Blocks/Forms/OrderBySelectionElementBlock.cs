using EPiServer.DataAnnotations;
using EPiServer.Forms.EditView.Models.Internal;
using EPiServer.Forms.Implementation.Elements.BaseClasses;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Properties.OrderBy;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.Forms
{
    [ContentType(
        DisplayName = "Order by selection",
        GUID = "d9f2477f-3d53-441a-b5eb-75eebb7106b7",
        GroupName = "Custom Elements",
        Description = "Used to display sorted values from selection element's value",
        Order = 2301)]
    [SiteImageUrl(StaticGraphicsFolderPath + "itemsection-element-icon.png")]
    public class OrderBySelectionElementBlock : SelectionElementBlockBase<OptionItem>
    {
        [CultureSpecific]
        [Display(Name = "Order by", GroupName = TabGroupNames.Content, Order = 4000)]
        [SelectOne(SelectionFactoryType = typeof(OrderBySelectionFactory))]
        public virtual string OrderBy { get; set; }

        [CultureSpecific]
        [Display(Name = "Order by culture", GroupName = TabGroupNames.Content, Order = 4010)]
        [SelectOne(SelectionFactoryType = typeof(CultureSelectionFactory))]
        public virtual string OrderByCulture { get; set; }
    }
}