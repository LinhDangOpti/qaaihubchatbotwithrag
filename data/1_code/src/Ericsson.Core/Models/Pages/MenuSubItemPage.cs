using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Menu sub item", GUID = "bb143215-b4db-49b4-cc25-6f92543215e3",
        Description = "Non public page used to create the second level menu item on the mega menu.",
        Order = 30,
        GroupName = TypeGroupNames.Navigation)]
    [SiteImageUrl(StaticGraphicsFolderPath + "placeholder-icon.png")]
    public class MenuSubItemPage : MenuItemPage
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Description = "Heading text of this menu item.",
            GroupName = TabGroupNames.Configuration, Order = 100)]
        public override string Heading
        {
            get;set;
        }

        [Display(Name = "Link column", Description = "The link column under the heading text.",
            GroupName = TabGroupNames.Configuration, Order = 300)]
        [CultureSpecific]
        public virtual LinkItemCollection LinkColumn { get; set; }

        [ScaffoldColumn(true)]
        public override int ColumnNumber { get; set; }

        [ScaffoldColumn(false)]
        public override bool Disregarded { get; set; }

        [ScaffoldColumn(false)]
        public override bool IncludeFeedbackToPage { get; set; }

        #region hidden properties

        [ScaffoldColumn(false)]
        public override bool ExcludeFromSiteMap { get; set; }

        #endregion
    }
}