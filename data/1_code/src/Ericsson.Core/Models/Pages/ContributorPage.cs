using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Contributor", GUID = "a03d7b28-f3f9-4bf5-9b96-2db46d580da2",
        Description = "Used for adding a biography for an author.",
        Order = 15,
        GroupName = TypeGroupNames.Content)]
    [AvailableContentTypes(IncludeOn = new[] { typeof(PlaceholderPage) }, ExcludeOn = new[] { typeof(ContributorPage) })]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class ContributorPage : ListablePage, IHasMainImage, IHasFallbackImageAltText, IShareLinksPage
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Title", Order = 200, GroupName = TabGroupNames.Content)]
        public virtual string Title { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Company", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual string Company { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Location", Order = 301, GroupName = TabGroupNames.Content)]
        public virtual string Location { get; set; }

        [CultureSpecific]
        [Display(Name = "Preamble", Order = 302, GroupName = TabGroupNames.Content)]
        [UIHint(UIHint.Textarea)]
        public override string Preamble { get; set; }

        [CultureSpecific]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        [Display(Name = "Biography", Order = 303, GroupName = TabGroupNames.Content)]
        
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Image", Order = 304, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference MainImage { get; set; }

        [ScaffoldColumn(false)]
        public virtual string ImageCaption { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Alt text", Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.", Order = 305, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area heading", Order = 330, GroupName = TabGroupNames.Content, Description = "Subheading for the block(s) in the area.")]
        public virtual string ContentAreaHeading { get; set; }

        [Display(Name = "Content area", Order = 340, GroupName = TabGroupNames.Content, Description = "Area for blocks. The amount is unlimited, but the block types are limited.")]

        public virtual ContentArea BottomArea { get; set; }

        #region Social media
        
        [GroupingHeader("Social media", "Icons are not displayed, if no link or text is added.")]
        [Display(Name = "Twitter", GroupName = TabGroupNames.Content, Order = 700)]
        [UrlString(false)]
        public virtual string TwitterUrl { get; set; }
        
        [Display(Name = "Twitter username", GroupName = TabGroupNames.Content, Order = 800)]
        public virtual string TwitterUsername { get; set; }
        
        [Display(Name = "Facebook", GroupName = TabGroupNames.Content, Order = 900)]
        [UrlString(false)]
        public virtual string FacebookUrl { get; set; }
        
        [Display(Name = "Facebook username", GroupName = TabGroupNames.Content, Order = 1000)]
        public virtual string FacebookUsername { get; set; }
        
        [Display(Name = "LinkedIn", GroupName = TabGroupNames.Content, Order = 1100)]
        [UrlString(false)]
        public virtual string LinkedInUrl { get; set; }
        
        [Display(Name = "LinkedIn username", GroupName = TabGroupNames.Content, Order = 1200)]
        public virtual string LinkedInUsername { get; set; }
        
        [Display(Name = "Youtube", GroupName = TabGroupNames.Content, Order = 1300)]
        [UrlString(false)]
        public virtual string YoutubeUrl { get; set; }
        
        [Display(Name = "Youtube username", GroupName = TabGroupNames.Content, Order = 1400)]
        public virtual string YoutubeUsername { get; set; }
        
        [Display(Name = "Flickr", GroupName = TabGroupNames.Content, Order = 1500)]
        [UrlString(false)]
        public virtual string FlickrUrl { get; set; }
        
        [Display(Name = "Flickr username", GroupName = TabGroupNames.Content, Order = 1600)]
        public virtual string FlickrUsername { get; set; }
        
        [Display(Name = "Instagram", GroupName = TabGroupNames.Content, Order = 1700)]
        [UrlString(false)]
        public virtual string InstagramUrl { get; set; }
        
        [Display(Name = "Instagram username", GroupName = TabGroupNames.Content, Order = 1800)]
        public virtual string InstagramUsername { get; set; }
        
        [Display(Name = "WeChat", GroupName = TabGroupNames.Content, Order = 1900)]
        [UrlString(false)]
        public virtual string WeChat { get; set; }
        
        [Display(Name = "WeChat username", GroupName = TabGroupNames.Content, Order = 2000)]
        public virtual string WeChatUsername { get; set; }
        
        [Display(Name = "Weibo", GroupName = TabGroupNames.Content, Order = 2100)]
        [UrlString(false)]
        public virtual string Weibo { get; set; }
        
        [Display(Name = "Weibo username", GroupName = TabGroupNames.Content, Order = 2200)]
        public virtual string WeiboUsername { get; set; }
        
        [Display(Name = "Email", GroupName = TabGroupNames.Content, Order = 2300)]
        [EmailAddress(ErrorMessage = "/validations/invalidemailaddress")]
        public virtual string Email { get; set; }
        
        [Display(Name = "Email username", GroupName = TabGroupNames.Content, Order = 2400)]
        [GroupingFooter]
        public virtual string EmailUsername { get; set; }

        #endregion  

        #region hiddden properties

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

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
        }

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.MainImage;
        }

        public bool NeedsFallbackAltText()
        {
            return !ContentReference.IsNullOrEmpty(this.GetImageNeedsAltTextReference()) && string.IsNullOrWhiteSpace(this.AltText);
        }

        public void SetFallbackImageAltText(string altText)
        {
            this.AltText = altText;
        }
    }
}