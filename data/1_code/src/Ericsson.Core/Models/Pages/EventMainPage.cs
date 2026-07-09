using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Event main", GUID = "a38f52fa-8206-4f6b-9458-d4eb63e320ff",
        Description = "Listing of Event pages.",
        Order = 15,
        GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "document-icon.png")]
    public class EventMainPage : PublicContentPage, IHasHeroSection, IShareLinksPage
    {
        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = TabGroupNames.HeroSection, Order = 10)]
        [AllowedTypes(typeof(SmallHeroBlock), RestrictedTypes = new[] { typeof(BigHeroBlock) })]
        public virtual ContentArea HeroSection { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Featured divider title", Order = 150, GroupName = TabGroupNames.Content,
            Description = "Compiled title and divider for the featured area. If left blank, 'Featured event' will display on frontend.")]
        public virtual string FeaturedEventTitle { get; set; }

        [CultureSpecific]
        [Display(Name = "Large teaser", Description = "Event to highlight in the top of the page.", Order = 200, GroupName = TabGroupNames.Content)]
        public virtual ContentReference LargeTeaser { get; set; }
        
        [GroupingHeader("1st listing area")]
        [CultureSpecific]
        [Display(Name = "Divider title", Order = 300, GroupName = TabGroupNames.Content, Description = "Divider with optional text for the 1st area.")]
        public virtual string LatestEventsDividerTitle { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area 1 - heading", Order = 310, GroupName = TabGroupNames.Content)]
        public virtual string LatestEventsHeading { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Preamble", Order = 320, GroupName = TabGroupNames.Content, Description = "Short introduction of the content.")]
        public virtual string LatestEventsPreamble { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area", Order = 330, GroupName = TabGroupNames.Content, Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.")]
        public virtual ContentArea UpcomingEventsArea { get; set; }
        
        [GroupingHeader("2nd listing area")]
        [CultureSpecific]
        [Display(Name = "Divider title", Order = 400, GroupName = TabGroupNames.Content, Description = "Divider with optional text for the 2nd area.")]
        public virtual string SmallTeaserDividerTitle { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area 2 - heading", Order = 410, GroupName = TabGroupNames.Content)]
        public virtual string SmallTeaserHeading { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Preamble", Order = 420, GroupName = TabGroupNames.Content, Description = "Short introduction of the content.")]
        public virtual string SmallTeaserPreamble { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area", Order = 430, GroupName = TabGroupNames.Content, Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.")]
        public virtual ContentArea SmallTeaserEventsArea { get; set; }

        #region hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> ContentTags { get; set; }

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

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }


        #endregion
    }
}