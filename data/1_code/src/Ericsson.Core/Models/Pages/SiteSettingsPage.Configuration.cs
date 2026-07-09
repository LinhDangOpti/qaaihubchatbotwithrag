using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Properties;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    public partial class SiteSettingsPage
    {
        #region Configuration

        #region Configuration - Default & Fallback value

        [Display(GroupName = TabGroupNames.Configuration, Order = 10)]
        public virtual string SiteName
        {
            get
            {
                string value = this.GetPropertyValue(x => x.SiteName);
                return !string.IsNullOrEmpty(value) ? value : "ericsson.com";
            }
            set
            {
                this.SetPropertyValue(x => x.SiteName, value);
            }
        }

        [Display(GroupName = TabGroupNames.Configuration, Order = 20)]
        public virtual bool UseSiteSwitcher { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 30)]
        public virtual bool ShowMarketSelector { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 40)]
        public virtual bool ShowSignIn { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 50)]
        public virtual bool ShowSiteName { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 55)]
        public virtual bool HideSearchIcon { get; set; }
        
        [GroupingHeader("Default & Fallback value")]
        [Display(Name = "Duo logo", Description = "An image which is used as logo in Ericsson South Korea",
            GroupName = TabGroupNames.Configuration, Order = 60)]
        [UIHint(QbankHint.QBankMedia)]
        public virtual ContentReference DuoLogo { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 70)]
        [UIHint("LargeTextBox")]
        public virtual string DuoLogoAltText { get; set; }

        [Display(Name = "Listing image fallback", Description = "An image which is used as a default one. To be a fallback image shows on listing.",
            GroupName = TabGroupNames.Configuration, Order = 80)]
        [UIHint(QbankHint.QBankMedia)]
        public virtual ContentReference ListingImageFallback { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 90)]
        [UIHint("LargeTextBox")]
        public virtual string ListingImageFallbackAltText { get; set; }
        
        [AllowedTypes(typeof(ImageFile))]
        [Display(GroupName = TabGroupNames.Configuration, Order = 500)]
        public virtual ContentReference QBankWatermarkIcon { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 600)]
        public virtual bool DisableViewerQBankWatermarkIcon { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 700)]
        [UIHint(UIHint.Textarea)]
        public virtual string QBankWatermarkIconStyle { get; set; }

        #endregion

        #region Google Recaptcha settings

        [GroupingHeader("CloudFlare")]
        [Display(Name = "Set HttpCacheability to NoCache",
            Description = "Mark to set HttpCacheability to NoCache for personalized pages",
            GroupName = TabGroupNames.Configuration, Order = 4490)]
        public virtual bool SetCacheabilityNoCache { get; set; }
        
        [Display(Name = "Recaptcha site key",
            Description =
                "The public key value of Google's Recaptcha. Please go to https://www.google.com/recaptcha to register the site with Recaptcha before using this feature.",
            GroupName = TabGroupNames.Configuration,
            Order = 4500)]
        public virtual string ReCaptchaPublicKey { get; set; }

        [Display(Name = "Recaptcha secret key",
            Description =
                "The secret key value of Google's Recaptcha. Please go to https://www.google.com/recaptcha to register the site with Recaptcha before using this feature.",
            GroupName = TabGroupNames.Configuration,
            Order = 4600)]
        public virtual string ReCaptchaSecretKey { get; set; }

        #endregion

        #region Boosting rate

        /// <summary>
        /// Category rate number to filter boosting with category in Find.
        /// </summary>
        [GroupingHeader("Boosting and Boosting rate for EpiFind")]
        [Display(Name = "Site content boosting", ShortName = "Search boosting",
            Description = "Boosting value [2, 10] for site content.",
            GroupName = TabGroupNames.Configuration, Order = 4900)]
        [DefaultValue(2)]
        [Range(2, 10, ErrorMessage = "Site content boosting value must be in range of [2, 10]")]
        public virtual int SiteContentBoosting { get; set; }

        [Display(Name = "News boosting",
            Description = "Boosting value [-10, 10] for news & press release.",
            GroupName = TabGroupNames.Configuration, Order = 5000)]
        [Range(-10, 10, ErrorMessage = "News boosting value must be in range of [-10, 10]")]
        [DefaultValue(1)]// 1 means no effect
        public virtual int NewsBoosting { get; set; }

        [Display(Name = "Category rate", Description = "Category rate number to filter boosting with category in Find.",
            GroupName = TabGroupNames.Configuration, Order = 5010)]
        public virtual double CategoryRate { get; set; }

        /// <summary>
        /// Market dragged rate number to filter boosting with market in Find.
        /// </summary>
        [Display(Name = "Market tag rate", Description = "Market tag rate number to filter boosting with market in Find.",
            GroupName = TabGroupNames.Configuration, Order = 5020)]
        public virtual double MarketRate { get; set; }

        /// <summary>
        /// Market rate number to filter boosting with market in Find.
        /// </summary>
        [Display(Name = "Date rate", Description = "Date rate number to filter boosting with start published in Find.",
            GroupName = TabGroupNames.Configuration, Order = 5030)]
        public virtual double DateRate { get; set; }

        /// <summary>
        /// Market selected rate number to filter boosting with market in Find.
        /// </summary>
        [Display(Name = "Market selected rate", Description = "Market selected rate number to filter boosting with market in Find.",
            GroupName = TabGroupNames.Configuration, Order = 5040)]
        public virtual double MarketRateSelected { get; set; }

        /// <summary>
        /// Prioritized landing page rate number to filter boosting with PLP is selected in Find.
        /// </summary>
        [Display(Name = "Prioritized landing page rate", Description = "Prioritized landing page rate number to filter boosting with PLP is selected in Find.",
            GroupName = TabGroupNames.Configuration, Order = 5050)]
        public virtual double PrioritizedLandingPageRate { get; set; }

        #endregion

        #region Related content

        [GroupingHeader("Related content source")]
        [Display(GroupName = TabGroupNames.Configuration, Order = 5100)]
        [SelectMany(SelectionFactoryType = typeof(RelatedContentAreaSelectionFactory))]
        public virtual string BrightEdgeRelatedContentAreas { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 5200)]
        [SelectMany(SelectionFactoryType = typeof(RelatedContentAreaSelectionFactory))]
        public virtual string WordCloudRelatedContentAreas { get; set; }

        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Exclude content type from Word cloud", Description = "",
            GroupName = TabGroupNames.Configuration, Order = 5210)]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual IList<ContentReference> WordCloudContentTypeExclusionArea { get; set; }
        
        [AllowedTypes(typeof(PageData))]
        [Display(Name = "Exclude specific pages and descendants from Word cloud", Description = "",
            GroupName = TabGroupNames.Configuration, Order = 5220)]
        public virtual IList<ContentReference> WordCloudPageExclusionArea { get; set; }
        
        #endregion

        #region Chatbot

        /// <summary>
        /// Enable chatbot for signed-in users
        /// </summary>
        [GroupingHeader("Chatbot")]
        [Display(GroupName = TabGroupNames.Configuration, Order = 5400)]
        public virtual bool EnableChatbot { get; set; }

        /// <summary>
        /// Url of chatbot for signed in users.
        /// </summary>
        [Display(GroupName = TabGroupNames.Configuration, Order = 5500)]
        [StringLength(250)]
        public virtual string ChatBotUrl { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 5600)]
        public virtual bool EnableChatBotForAnonymousUser { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 5700)]
        [StringLength(250)]
        public virtual string ChatBotForAnonymousUserUrl { get; set; }

        #endregion

        #region Others setting

        [GroupingHeader("Other settings")]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Use published date for content type", Description = "",
            GroupName = TabGroupNames.Configuration, Order = 6005)]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual IList<ContentReference> BrightEdgeContentTypeUsesPublishedDateContainer { get; set; }
        
                
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        [Display(GroupName = TabGroupNames.Configuration, Order = 6010)]
        public virtual IList<ContentReference> HiddenContentTypeTags { get; set; }

        [ShowModifyMetadataForAdmin]
        [Display(GroupName = TabGroupNames.Extranet, Order = 6020)]
        
        [ItemStringLength(255)]
        public virtual IList<string> AutoSignInForReferrers { get; set; }

        [Display(Name = "Old browser warning message",
            Description = "A message to notify visitors that they should update their web browser in order to use the website",
            GroupName = TabGroupNames.Configuration, Order = 6030)]
        public virtual XhtmlString OldBrowserWarning { get; set; }

        [Display(Name = "Facebook App ID", Description = "A Facebook App ID that identifies your website to Facebook.",
                    GroupName = TabGroupNames.Configuration, Order = 6040)]
        public virtual string FacebookAppId { get; set; }

        [AllowedTypes(typeof(ContentFolder))]
        [Display(GroupName = TabGroupNames.Configuration,
            Order = 6045)]
        public virtual ContentReference SitemapsContainer { get; set; }

        [Display(Name = "Sitemap feature",
            Description = "Specify whether the sitemap feature is enabled for the site",
            GroupName = TabGroupNames.Configuration,
            Order = 6050)]
        [SelectOne(SelectionFactoryType = typeof(SitemapFeatureSelectionFactory))]
        public virtual string SitemapFeature { get; set; }

        [Display(GroupName = TabGroupNames.Configuration, Order = 6051)]
        public virtual string EnabledVideoPlayer
        {
            get
            {
                var value = this.GetPropertyValue(x => x.EnabledVideoPlayer);
                // use fallback value if editor input wrongly
                return int.TryParse(value, out var parsedValue) && !string.IsNullOrWhiteSpace(value)
                    ? value
                    : KalturaPlayerIdConstants.UiConfId;
            }
            set
            {
                this.SetPropertyValue(x => x.EnabledVideoPlayer, value);
            }
        }

        [Display(GroupName = TabGroupNames.Configuration,
            Order = 6052)]
        public virtual string EnabledAudioPlayer
        {
            get
            {
                var value = this.GetPropertyValue(x => x.EnabledAudioPlayer);
                // use fallback value if editor input wrongly
                return int.TryParse(value, out var parsedValue) && !string.IsNullOrWhiteSpace(value)
                    ? value
                    : KalturaPlayerIdConstants.AudioUiConfId;
            }
            set
            {
                this.SetPropertyValue(x => x.EnabledAudioPlayer, value);
            }
        }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 6053)]
        public virtual string EnablePodcastPlayer
        {
            get
            {
                var value = this.GetPropertyValue(x => x.EnablePodcastPlayer);
                // use fallback value if editor input wrongly
                return int.TryParse(value, out var parsedValue) && !string.IsNullOrWhiteSpace(value)
                    ? value
                    : KalturaPlayerIdConstants.AudioUiConfId;
            }
            set { this.SetPropertyValue(x => x.EnablePodcastPlayer, value); }
        }

        [Display(Name = "CDN Purge Domains",
            Description =
                "List of domain (host) need to be purged when a change is made to the content on this site. If this setting is not configured, system will fallback to primary host in Site Definition entry of this site.",
            GroupName = TabGroupNames.Configuration, Order = 6055)]
        public virtual IList<string> CdnPurgeDomains { get; set; }
       
        [Display(GroupName = TabGroupNames.Configuration, Order = 6056)]
        public virtual string RestrictedUploadFileTypes { get; set; }

        #endregion

        #region Global Goal settings

        [UIHint("LargeTextBox")]
        [GroupingHeader("Global goals default text")]
        [Display(GroupName = TabGroupNames.Configuration,
            Order = 6060)]
        public virtual string GlobalGoalSubHeading { get; set; }

        [Display(Name = "Following text",
            Description = "",
            GroupName = TabGroupNames.Configuration,
            Order = 6070)]
        public virtual XhtmlString GlobalGoalFollowingText { get; set; }

        #endregion
        
        #region Schema.org
        [GroupingHeader("Schema.org")]
        [Display(GroupName = TabGroupNames.Configuration, Order = 7000)]
        public virtual string SchemaName { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 7050)]
        [UIHint(QbankHint.QBankMedia)]
        public virtual ContentReference SchemaLogo { get; set; }
      
        [Display(GroupName = TabGroupNames.Configuration, Order = 7100)]
        public virtual string SchemaUrl { get; set; }
        
        [Display(GroupName = TabGroupNames.Configuration, Order = 7150)]
        public virtual IList<string> SchemaSameAs { get; set; }
        
        #endregion

        #region Replace references setting

        [GroupingHeader("Replace references setting")]
        [Display(GroupName = TabGroupNames.Configuration, Order = 10000)]
        public virtual int MaxUpdateContents { get; set; }
        

        #endregion
        
        #endregion
        
      
    }
}