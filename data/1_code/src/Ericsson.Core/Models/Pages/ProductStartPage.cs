using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{

    /// <summary>
    /// TODO: This page will be removed in future
    /// </summary>
    [ContentType(DisplayName = "Product catalog listing", GUID = "ba8350a2-290d-4b7c-ac13-a3e7982337b7", Description = "A Product listing page to show cataloged products",
        Order = 10,
        GroupName = TypeGroupNames.ProductCatalog, AvailableInEditMode = false)]
    [SiteImageUrl(StaticGraphicsFolderPath + "document-icon.png")]
    public class ProductStartPage : PublicContentPage, IHasHeroSection
    {
        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = Global.TabGroupNames.HeroSection, Order = 310)]
        [AllowedTypes(typeof(SmallHeroBlock))]
        public virtual ContentArea HeroSection { get; set; }

        [Display(Name = "Teasers", Description = "The teaser blocks display on top of this Product Catalog page.",
            GroupName = Global.TabGroupNames.Content, Order = 320)]
        [AllowedTypes(typeof(SiteBlockData))]
        [ContentAreaItemsRange(0, 4, "Teasers")]
        public virtual ContentArea Teasers { get; set; }

        [Display(Name = "Product families", Description = "The product families of this catalog.",
            GroupName = Global.TabGroupNames.Content, Order = 330)]
        [AllowedTypes(typeof(ProductPage))]
        public virtual ContentArea ProductFamilies { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area heading", Description = "Heading for the Content area", Order = 340, GroupName = TabGroupNames.Content)]
        public virtual string ContentAreaHeading { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area", Description = "Content area for addition contents", Order = 350, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea { get; set; }

        #region hidden properties

        /// <summary>
        /// Gets the heading. The property is overridden to hide it from editor.
        /// This property is inherited from base to fallback to page name.
        /// </summary>
        /// <value>
        /// The heading.
        /// </value>
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Heading => base.Heading;

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> MarketVisible { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowLeftMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenuChild { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool HideInThisSubMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSubPagesInTopMenu { get; set; }

        #endregion
    }
}