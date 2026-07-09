using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Blog start", GUID = "3a52f970-cf34-4ae4-ab7c-0a97695c6cca", Description = "Blog start page used to group child blog post pages.",
        Order = 5,
        GroupName = Global.TypeGroupNames.Listing)]
    [SiteImageUrl(Global.StaticGraphicsFolderPath + "document-icon.png")]
    [AvailableContentTypes(Include = new Type[] { typeof(BlogPostPage), typeof(PlaceholderPage) })]
    public class BlogStartPage : PublicContentPage, IHasHeroSection, IListingPage, IShareLinksPage
    {
        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = Global.TabGroupNames.HeroSection, Order = 310)]
        [AllowedTypes(typeof(SmallHeroBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        [GroupingHeader("Featured blog posts")]
        [Display(Name = "Featured blogs", Description = "Add the featured blog posts here to display on top of blog start page.",
            GroupName = Global.TabGroupNames.Content, Order = 320)]
        [AllowedTypes(new Type[] { typeof(BlogPostPage) })]
        public virtual ContentArea FeaturedBlogs { get; set; }

        #region Blog footer

        [GroupingHeader("Blog footer left")]
        [CultureSpecific]
        [Display(Name = "Divider title", GroupName = Global.TabGroupNames.Footer, Order = 100,
            Description = "Footer heading - will display in caps on the left side of the footer on all blog posts.")]
        public virtual string FooterLeftHeading { get; set; }

        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        [Display(Name = "Text", GroupName = Global.TabGroupNames.Footer, Order = 200,
            Description = "Short introduction of the content - will display on the left side of the footer on all blog posts.")]
        public virtual string FooterLeftText { get; set; }

        [CultureSpecific]
        [Display(Name = "Button link", GroupName = Global.TabGroupNames.Footer, Order = 300)]
        public virtual Url FooterLeftButtonLink { get; set; }

        [GroupingFooter]
        [CultureSpecific]
        [Display(Name = "Button text", GroupName = Global.TabGroupNames.Footer, Order = 400)]
        public virtual string FooterLeftButtonText { get; set; }

        [GroupingHeader("Blog footer right")]
        [CultureSpecific]
        [Display(Name = "Divider title", GroupName = Global.TabGroupNames.Footer, Order = 500,
            Description = "Footer heading - will display in caps on the right side of the footer on all blog posts.")]
        public virtual string FooterRightHeading { get; set; }

        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        [Display(Name = "Text", GroupName = Global.TabGroupNames.Footer, Order = 600,
            Description = "Short introduction of the content - will display on the right side of the footer on all blog posts.")]
        public virtual string FooterRightText { get; set; }

        [CultureSpecific]
        [Display(Name = "Button link", GroupName = Global.TabGroupNames.Footer, Order = 700)]
        public virtual Url FooterRightButtonLink { get; set; }

        [GroupingFooter]
        [CultureSpecific]
        [Display(Name = "Button text", GroupName = Global.TabGroupNames.Footer, Order = 800)]
        public virtual string FooterRightButtonText { get; set; }

        [GroupingHeader("Subscription popup")]
        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        [Display(Name = "Subscription popup text", GroupName = Global.TabGroupNames.Footer, Order = 900,
            Description = "")]
        public virtual string SubscriptionText { get; set; }

        [CultureSpecific]
        [Range(0, 1000)]
        [Display(Name = "Time to display popup", GroupName = Global.TabGroupNames.Footer, Order = 1000,
            Description = "")]
        public virtual int TimeToDisplayPopup { get; set; }

        [CultureSpecific]
        [Display(Name = "CTA button text", GroupName = Global.TabGroupNames.Footer, Order = 1100,
            Description = "")]
        public virtual string CTAButtonText { get; set; }

        [CultureSpecific]
        [Display(Name = "CTA button link", GroupName = Global.TabGroupNames.Footer, Order = 1100,
            Description = "")]
        public virtual Url CTAButtonLink { get; set; }

        #endregion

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

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #endregion

        public IList<string> ParametersToKeep => new List<string>() { "Page" };
        public IList<string> FollowParameters => new List<string>() { "Page" };
    }
}