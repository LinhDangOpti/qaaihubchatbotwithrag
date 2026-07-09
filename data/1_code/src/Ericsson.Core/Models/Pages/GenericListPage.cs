using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using EPiServer.DataAbstraction;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Generic list", GUID = "27598426-6842-8ed5-ab7c-0a59135c8453",
        Description = "Provides listing for generic contents",
        Order = 20,
        GroupName = Global.TypeGroupNames.Listing)]
    [SiteImageUrl(Global.StaticGraphicsFolderPath + "document-icon.png")]
    public class GenericListPage : PublicContentPage, IHasHeroSection, IListingPage, IShareLinksPage
    {
        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = Global.TabGroupNames.HeroSection, Order = 300)]
        [AllowedTypes(typeof(SimpleHeroBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        [Display(Name = "Feed parameter - Content type", GroupName = Global.TabGroupNames.Content, Order = 400,
            Description = "Displays a feed according to selection. Use one or several parameters or mix parameters, e.g. all Conference papers and White papers, all Reports tagged BDGS.")]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual IList<ContentReference> ContentTypeTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Feed parameter - Internal tag", GroupName = Global.TabGroupNames.Content, Order = 450,
            Description = "Displays a feed according to selection. Use one or several parameters or mix parameters, e.g. all items tagged GFMC, all Reports tagged BDGS.")]
        [AllowedTypes(typeof(TagPage))]
        [InternalTagContainerReference]
        [TagRestriction(IsInternalTagAllowed = true)]
        public virtual IList<ContentReference> ContentInternalTags { get; set; }

        [Display(Name = "Display 'Subscribe to filtered results' link", GroupName = Global.TabGroupNames.Content, Order = 480, Description = "Displays a RSS feed link. Please note that the visitor need a RSS reader to be able to see the information properly.")]
        public virtual bool HideRssLink { get; set; }

        [Display(GroupName = Global.TabGroupNames.Content, Order = 490)]
        public virtual bool EnablePodcastRss { get; set; }
        
        [Display(GroupName = Global.TabGroupNames.Content, Order = 495)]
        public virtual bool CanShowPreambleListedItems { get; set; }

        [Display(Name = "Featured items", GroupName = Global.TabGroupNames.Content, Order = 500, Description = "The first item displays with image, the others only as links.")]
        [AllowedTypes(typeof(PublicContentPage))]
        [MaxItems(5)]
        public virtual ContentArea FeaturedBlogs { get; set; }

        [Display(
            Name = "Display category filter",
            GroupName = Global.TabGroupNames.FilterSection,
            Order = 10,
            Description = "Select to display a Category filter on the page. Visitors can use it to filter listed items according to their choice of category.")]
        public virtual bool DisplayCategoryFilter { get; set; }

        [Display(
            Name = "Display publish date filter",
            GroupName = Global.TabGroupNames.FilterSection,
            Order = 20,
            Description = "Select to display time range filters (From/To) on the page. Visitors can use them to filter listed items according to their choice of publication time.")]
        public virtual bool DisplayPublishDateFilter { get; set; }

        [Display(
            Name = "Display location filter",
            GroupName = Global.TabGroupNames.FilterSection,
            Order = 30,
            Description = "Select to display a Location filter on the page. Visitors can use it to filter listed items according to their choice of location.")]
        public virtual bool DisplayLocationFilter { get; set; }

        #region hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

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

        public IList<string> ParametersToKeep => new List<string>() { "PageNum" };
        public IList<string> FollowParameters => new List<string>() { "PageNum" };

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            DisplayCategoryFilter = true;
            DisplayPublishDateFilter = true;
            DisplayLocationFilter = true;
        }
    }
}