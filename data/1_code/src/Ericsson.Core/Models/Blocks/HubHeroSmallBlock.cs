using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.EditorDescriptors;
using Qbank.Connector.EpiCore.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "AFC524E7-6C3C-4943-86ED-FC3229B1080A",
        Order = 10,
        GroupName = TypeGroupNames.MWC)]
    [SiteImageUrl(StaticGraphicsFolderPath + "area-chart-block.png")]
    public class HubHeroSmallBlock : SiteBlockData, IHeroSectionItemSelfRender
    {
        [Display(GroupName = TabGroupNames.Content, Order = 100)]
        [Required]
        [CultureSpecific]
        public virtual string EventName { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 200)]
        [Required]
        [CultureSpecific]
        public virtual XhtmlString HeroHeading { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 300)]
        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        public virtual string Description { get; set; }

        [CultureSpecific]
        [Display(Order = 600, GroupName = TabGroupNames.Content)]
        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference BackgroundImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Order = 700, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }

    }
}