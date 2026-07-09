using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Models.Blocks;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Menu item", GUID = "aa149542-b4db-49b4-cc32-6f92541652e3",
        Description = "Non public page used to create the first level menu item on the mega menu.",
        Order = 10,
        GroupName = TypeGroupNames.Navigation)]
    [SiteImageUrl(StaticGraphicsFolderPath + "placeholder-icon.png")]
    [AvailableContentTypes(Include = new Type[] { typeof(MenuSubItemPage) })]
    public class MenuItemPage : SitePageData
    {
        [ScaffoldColumn(false)]
        public override bool IndexingDisabled { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Description = "Heading text of this menu item.",
            GroupName = TabGroupNames.Configuration, Order = 100)]
        public virtual string Heading
        {
            get
            {
                var headline = this.GetPropertyValue(p => p.Heading);

                // Use explicitly set Heading, otherwise fall back to page name
                return string.IsNullOrWhiteSpace(headline) ? Name : headline;
            }
            set { this.SetPropertyValue(p => p.Heading, value); }
        }

        [Display(Name = "Target link", Description = "Target link of this menu item.",
            GroupName = TabGroupNames.Configuration, Order = 200)]
        public virtual Url TargetLink { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 300)]
        public virtual bool IsTabularDesign { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 400)]
        public virtual bool IsMoreMenu { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 500)]
        [CultureSpecific]
        public virtual bool HideChildren { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 600)]
        public virtual bool Disregarded { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 700)]
        [AllowedTypes(AllowedTypes = [typeof(PublicContentPage), typeof(MenuFeaturedItemBlock)])]
        public virtual ContentArea FeaturedItems { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 900)]
        [ScaffoldColumn(false)]
        public virtual int ColumnNumber { get; set; }
        
        [ScaffoldColumn(false)]
        public override bool IncludeFeedbackToPage { get; set; }

        #region hidden properties

        [ScaffoldColumn(false)]
        public override bool ExcludeFromSiteMap { get; set; }

        #endregion
    }
}