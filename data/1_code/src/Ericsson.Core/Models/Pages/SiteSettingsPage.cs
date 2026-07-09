using EPiServer;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.ContentProviders.EditorDescription;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.PageRecommendation;
using Newtonsoft.Json;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Site settings", GUID = "d560fe69-8b48-488e-8d39-87e4598bb06f",
        Description = "The site settings page.",
        Order = 40,
        GroupName = TypeGroupNames.Specialized)]
    [AvailableContentTypes(Availability.Specific, IncludeOn = new[] { typeof(StartPage) })]
    [SiteImageUrl(StaticGraphicsFolderPath + "info-icon.png")]
    public partial class SiteSettingsPage : SitePageData, INewsProviderSetting
    {
        #region Analytics

        [GroupingHeader("Consent Manager")]
        [Display(GroupName = TabGroupNames.Analytics,
            Order = 20)]
        public virtual string ConsentManagerId { get; set; }
        
        /// <summary>
        /// Some information is not included in Consent Manager API. We need to store these information
        /// as a fallback data in this property to display on cookie list page
        /// </summary>
        [Display(GroupName = TabGroupNames.Analytics, Order = 26)]
        public virtual IList<CookiePurposeBlock> CookiePurposes { get; set; }
        
        [Display(Name = "Marketo code",
            Description = "The Marketo code to use with Marketo block.",
            GroupName = TabGroupNames.Analytics,
            Order = 30)]
        [ScaffoldColumn(false)]
        public virtual string MarketoCode { get; set; }
        
        [GroupingHeader("Marketo")]
        [Display(Name = "Marketo settings",
            Description = "Add values for each Marketo instance where Marketo blocks should apply.",
            GroupName = TabGroupNames.Analytics,
            Order = 30)]
        public virtual IList<MarketoSettingsBlock> MarketoSettings { get; set; }

        [Display(GroupName = TabGroupNames.Analytics, Order = 40)]
        public virtual string HiddenMarketoFormId { get; set; }

        [GroupingHeader("GTM")]
        [Display(Name = "Google Tag Manager key", Description = "Enter the unique tracking key from GTM to render GTM script",
            GroupName = TabGroupNames.Analytics, Order = 100)]
        public virtual string GoogleTagManagerKey { get; set; }

        [Display(Name = "GTM Container ID", Description = "Enter GTM's unique container key to render Anti-Flicker script",
            GroupName = TabGroupNames.Analytics, Order = 200)]
        [ScaffoldColumn(false)]
        public virtual string GTMContainerID { get; set; }

        /// <summary>
        /// Pages enable click tracking using data-enable-ctr-tracking attribute
        /// </summary>
        [AllowedTypes(typeof(PublicContentPage))]
        [Display(GroupName = TabGroupNames.Analytics, Order = 250)]
        public virtual ContentArea ClickThroughRateContainer { get; set; }

        /// <summary>
        /// Pages enable click tracking using data-enable-tracking-click attribute
        /// </summary>
        [AllowedTypes(typeof(PublicContentPage))]
        [Display(GroupName = TabGroupNames.Analytics, Order = 300)]
        public virtual ContentArea ClickTrackingContainer { get; set; }
        
        #endregion

        #region Root Folder

        [GroupingHeader("Content type containers")]
        [AllowedTypes(typeof(MarketTagPage))]
        [Display(Name = "Current market tag page", Description = "The market tag page for current site (if the site is for a specified market eg:Canada).",
                 GroupName = TabGroupNames.RootFolders, Order = 100)]
        public virtual PageReference CurrentMarketTag { get; set; }

        [Required]
        [AllowedTypes(typeof(MarketTagPage))]
        [Display(Name = "Sweden market tag page", Description = "Reference to Sweden Market tag page as a fallback for untagged content.",
            GroupName = TabGroupNames.RootFolders, Order = 110)]
        public virtual PageReference SwedenMarketTagPage { get; set; }

        [Required]
        [AllowedTypes(typeof(MarketTagPage))]
        [Display(Name = "Global market tag page", Description = "Reference to Global Market tag page as a fallback for untagged content.",
            GroupName = TabGroupNames.RootFolders, Order = 120)]
        public virtual PageReference GlobalMarketTagPage { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Blog tag page", Description = "The default tag page set for each Blog post page.",
            GroupName = TabGroupNames.RootFolders, Order = 130)]
        public virtual PageReference BlogTag { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Contributor tag page", Description = "The default tag page set for each Contributor page.",
            GroupName = TabGroupNames.RootFolders, Order = 140)]
        public virtual PageReference ContributorTag { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Event tag page", Description = "The default tag page set for each Event page.",
            GroupName = TabGroupNames.RootFolders, Order = 150)]
        public virtual PageReference EventTag { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Magazine tag page", Description = "The default tag page set for each Magazine page.",
            GroupName = TabGroupNames.RootFolders, Order = 155)]
        public virtual PageReference MagazineTag { get; set; }

        /// <summary>
        ///     Page reference to the category tag page that should be used for news items.
        /// </summary>
        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "News item tag page", Description = "The default tag page set for Newsitem.",
            GroupName = TabGroupNames.RootFolders, Order = 160)]
        public virtual PageReference NewsItemTag { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Podcast tag page", Description = "The default tag page set for each podcast page.",
            GroupName = TabGroupNames.RootFolders, Order = 170)]
        public virtual PageReference PodcastTag { get; set; }

        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Portfolio tag page", Description = "The default tag page set for each portfolio page.",
            GroupName = TabGroupNames.RootFolders, Order = 180)]
        public virtual PageReference PortfolioTag { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Press release tag page", Description = "The default tag set for each Press release page",
            GroupName = TabGroupNames.RootFolders, Order = 190)]
        public virtual PageReference PressReleaseTag { get; set; }

        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(Name = "Video tag page", Description = "The default tag page set for each Video page.",
            GroupName = TabGroupNames.RootFolders, Order = 200)]
        public virtual PageReference VideoTag { get; set; }
        [Required]
        [AllowedTypes(typeof(TagPage))]
        [Display(GroupName = TabGroupNames.RootFolders, Order = 210)]
        public virtual ContentArea TagPageContentTypeContainer { get; set; }

        [GroupingHeader("Reports")]
        [Display(Name = "Disable 'Send failing job' notification",
            Description =
                "Check to disable notification job fail send mail to emails config bellow",
            GroupName = TabGroupNames.RootFolders, Order = 20)]
        public virtual bool DisableJobFailNotification { get; set; }
        
        [Display(Name = "Job Notification Emails",
            Description =
                "List of email address that will receive notification when any job fail",
            GroupName = TabGroupNames.RootFolders, Order = 25)]
        public virtual IList<string> JobNotificationEmails { get; set; }
        
        [Display(GroupName = TabGroupNames.RootFolders,Order = 30)]
        public virtual IList<string> SkipDomain { get; set; }
        
        [GroupingHeader("Report folders")]
        [AllowedTypes(typeof(ContentFolder))]
        [Display(Name = "Tag tab information report container",
            Description = "Container to store the generated Excel files (for Tag tab information report)",
            GroupName = TabGroupNames.RootFolders,
            Order = 40)]
        public virtual ContentReference TagPagesReportContainer { get; set; }

        [AllowedTypes(typeof(ContentFolder))]
        [Display(Name = "Change index value report container",
            Description = "Change index value report container to create the text files under this folder",
            GroupName = TabGroupNames.RootFolders,
            Order = 50)]
        public virtual ContentReference ChangeIndexValueContainer { get; set; }

        [AllowedTypes(typeof(ContentFolder))]
        [Display(GroupName = TabGroupNames.RootFolders,
            Order = 60)]
        public virtual ContentReference FeedbacksReportContainer { get; set; }

        [AllowedTypes(typeof(CsvFile))]
        [Display(Name = "Pdf ids",
            Description = "Must references to CSV file that contain list Ids of Pdf should be removed",
            GroupName = TabGroupNames.RootFolders,
            Order = 70)]
        public virtual ContentReference PdfIds { get; set; }

        [AllowedTypes(typeof(OfficeFile))]
        [Display(GroupName = TabGroupNames.RootFolders, Order = 75)]
        public virtual ContentReference OriginQbankMediaIds { get; set; }
        
  
        #region Root Folder - Container

        /// <summary>
        /// Reference to a container page which group all Category TagPage.
        /// </summary>
        [GroupingHeader("Containers and root folders")]
        [Required]
        [AllowedTypes(typeof(PlaceholderPage))]
        [Display(Name = "Category tag container", Description = "Container page where Category tag pages are stored.",
            GroupName = TabGroupNames.RootFolders, Order = 1010)]
        public virtual PageReference CategoryTagContainer { get; set; }

        ///<summary>
        /// Page reference to the News page that should be used for the site.
        /// </summary>
        [Required]
        [AllowedTypes(typeof(PlaceholderPage))]
        [Display(Name = "ContentType tag container", Description = "Container page where Content type tag pages are stored.",
            GroupName = TabGroupNames.RootFolders, Order = 1020)]
        public virtual PageReference ContentTypeContainer { get; set; }

        /// <summary>
        /// Reference to a container page which group all Author TagPage.
        /// </summary>
        [Required]
        [AllowedTypes(typeof(PlaceholderPage))]
        [Display(Name = "Contributor tag container", Description = "Container page where Contributor tag pages are stored.",
            GroupName = TabGroupNames.RootFolders, Order = 1030)]
        public virtual PageReference ContributorTagContainer { get; set; }

        /// <summary>
        ///     Page reference to the internal tag container.
        /// </summary>
        [Display(Name = "Internal tag container", Description = "Reference to where the internal tag container is located.",
            GroupName = TabGroupNames.RootFolders, Order = 1040)]
        [AllowedTypes(typeof(PlaceholderPage))]
        public virtual PageReference InternalTagContainer { get; set; }

        [Required]
        [AllowedTypes(typeof(PlaceholderPage))]
        [Display(Name = "Market tag container", Description = "Container page where Market tag pages are stored.",
            GroupName = TabGroupNames.RootFolders, Order = 1050)]
        public virtual PageReference MarketTagContainer { get; set; }

        /// <summary>
        ///     Page reference to the Podcast Series container.
        /// </summary>
        [Display(Name = "Podcast Series container", Description = "Reference to where the Podcast Series container is located.",
            GroupName = TabGroupNames.RootFolders, Order = 1060)]
        public virtual PageReference PodcastSeriesContainer { get; set; }

        /// <summary>
        ///     Page reference to the tag page that should be used for the site.
        /// </summary>
        [Required]
        [AllowedTypes(typeof(PlaceholderPage))]
        [Display(Name = "Product area tag container", Description = "Reference to the product area tag root where product area tags are stored.",
            GroupName = TabGroupNames.RootFolders, Order = 1070)]
        public virtual PageReference ProductAreaTagContainer { get; set; }

        /// <summary>
        ///     Page reference to the blog start pages.
        /// </summary>
        [AllowedTypes(typeof(BlogStartPage))]
        [Display(Name = "Blog start page", Description = "Reference to a root page for blog post Pages.",
            GroupName = TabGroupNames.RootFolders, Order = 1080)]
        public virtual PageReference BlogPostPageContainer { get; set; }

        /// <summary>
        ///     Page reference to the mega menu container.
        /// </summary>
        [Display(Name = "Mega menu container page", Description = "Reference to mega menu root page.",
            GroupName = TabGroupNames.RootFolders, Order = 1090)]
        [AllowedTypes(typeof(MenuPlaceholderPage))]
        public virtual PageReference MegaMenuContainer { get; set; }

        /// <summary>
        ///     Page reference to the Product pages.
        /// </summary>
        [AllowedTypes(typeof(ProductStartPage), typeof(SectionStartPage))]
        [Display(Name = "Product start page", Description = "Reference to a root page for Product Pages.",
            GroupName = TabGroupNames.RootFolders, Order = 2000)]
        public virtual PageReference ProductPagesContainer { get; set; }

        /// <summary>
        ///     Page reference to the Press Release container.
        /// </summary>
        [Display(Name = "Press Release container", Description = "Reference to where the Press Release container is located.",
            GroupName = TabGroupNames.RootFolders, Order = 2010)]
        //before add culture specific attribute change PressReleaseImportHelper.Import implementation
        public virtual PageReference PressReleaseContainer { get; set; }

        [Display(Name = "Search page", Description = "Reference to a search page.",
            GroupName = TabGroupNames.RootFolders, Order = 2020)]
        [AllowedTypes(typeof(SearchPageBase))]
        public virtual ContentReference SearchPage { get; set; }

        /// <summary>
        /// Page reference to the tag page that should be used for the site.
        /// </summary>
        [Required]
        [AllowedTypes(typeof(PlaceholderPage))]
        [Display(Name = "Tag root", Description = "Reference to the tag root.",
            GroupName = TabGroupNames.RootFolders, Order = 2030)]
        public virtual PageReference TagContainer { get; set; }

        /// <summary>
        /// ContentFolder reference to the Qbank container.
        /// </summary>
        [AllowedTypes(typeof(ContentFolder))]
        [Display(GroupName = TabGroupNames.RootFolders, Order = 2040)]
        public virtual ContentReference QbankContainer { get; set; }
        
        [Display(GroupName = TabGroupNames.RootFolders, Order = 2050)]
        [AllowedTypes(typeof(ProductPage))]
        public virtual ContentReference RAppProductListPage { get; set; }

        #endregion

        #endregion

        #region Extranet

        [Display(Name = "Manage application link",
            Description = "Link to user's manage application list (external). This link is customizable by an account ID. Ex: http://azweumw0025.ericsson.se/myericsson/admin/my-ericsson?AccId={0}&Path=tool",
            GroupName = TabGroupNames.Extranet,
            Order = 400)]
        public virtual string ManageApplicationLink { get; set; }

        /// <summary>
        ///     Page reference to the dashboard page.
        /// </summary>
        [Display(Name = "Dashboard page", Description = "Reference to the dashboard page.",
            GroupName = TabGroupNames.Extranet, Order = 800)]
        public virtual PageReference DashboardPage { get; set; }

        [GroupingFooter]
        [Display(Name = "Notification Url", Description = "Notification link on profile menu (external). This link is customizable by an account ID. Ex: http://azweumw0025.ericsson.se/myericsson/admin/my-ericsson?AccId={0}&Path=notification",
            GroupName = TabGroupNames.Extranet, Order = 810)]
        public virtual string NotificationUrl { get; set; }

        [Display(Name = "Account reports link text", Description = "Text on account reports link of profile menu.",
            GroupName = TabGroupNames.Extranet, Order = 880)]
        public virtual string AccountReportLinkText { get; set; }

        [Display(Name = "Account report url", Description = "Account reports link on profile menu",
            GroupName = TabGroupNames.Extranet, Order = 900)]
        public virtual Url AccountReportLink { get; set; }

        [Display(Name = "Open in new tab", Description = "",
            GroupName = TabGroupNames.Extranet, Order = 950)]
        public virtual bool IsOpenAccountReportLinkInNewTab { get; set; }

        [GroupingFooter]
        [Display(Name = "Profile Menu Links", GroupName = TabGroupNames.Extranet, Order = 960, Description = "")]
        public virtual LinkItemCollection ProfileMenuLinks { get; set; }

        [Display(GroupName = TabGroupNames.Extranet, Order = 1000)]
        public virtual string SpoHelpUrl { get; set; }

        [Display(Name = "See All Communities Url", Description = "See All link on My Communities block. This link is customizable by an account ID. Ex: https://useradmin.ebusiness.ericsson.net/myericsson/admin/my-ericsson?AccId={0}&Path=com",
            GroupName = TabGroupNames.Extranet, Order = 1050)]
        public virtual string SeeAllCommunitiesLink { get; set; }

        [Display(Name = "See All CSRs Url", Description = "See All link on My CSRs block.",
            GroupName = TabGroupNames.Extranet, Order = 1100)]
        public virtual Url SeeAllCsrLink { get; set; }

        [Display(Name = "Redirect Url", Description = "Redirect url when API gateway is down.",
            GroupName = TabGroupNames.Extranet, Order = 1300)]
        public virtual Url ApiGatewayDownRedirectUrl { get; set; }

        #endregion

        #region Footer
        
        [Display(Name = "1st column heading",
            Description = "Heading text for the first column",
            GroupName = TabGroupNames.Footer,
            Order = 100)]
        [StringLength(25)]
        [CultureSpecific]
        public virtual string FooterColumn1Heading { get; set; }

        [Display(Name = "1st column links",
            Description = "The link collection for the first column",
            GroupName = TabGroupNames.Footer,
            Order = 200)]
        [CultureSpecific]
        public virtual LinkItemCollection FooterColumn1Links { get; set; }
        
        [Display(Name = "2nd column heading",
            GroupName = TabGroupNames.Footer,
            Order = 300)]
        [StringLength(25)]
        [CultureSpecific]
        public virtual string FooterColumn2Heading { get; set; }

        [Display(GroupName = TabGroupNames.Footer,
            Order = 400)]
        [CultureSpecific]
        public virtual LinkItemCollection FooterColumn2Links { get; set; }
        
        [Display(Name = "3rd column heading",
            GroupName = TabGroupNames.Footer,
            Order = 500)]
        [StringLength(25)]
        [CultureSpecific]
        public virtual string FooterColumn3Heading { get; set; }

        [Display(GroupName = TabGroupNames.Footer,
            Order = 600)]
        [CultureSpecific]
        public virtual LinkItemCollection FooterColumn3Links { get; set; }
        
        [Display(Name = "4th column heading",
            GroupName = TabGroupNames.Footer,
            Order = 700)]
        [StringLength(25)]
        [CultureSpecific]
        public virtual string FooterColumn4Heading { get; set; }

        [Display(GroupName = TabGroupNames.Footer,
            Order = 800)]
        [CultureSpecific]
        public virtual ContentArea FooterColumn4Links { get; set; }

        [Display(Name = "X link",
            Description = "Here you select which Twitter account will be linked in the footer.",
            GroupName = TabGroupNames.Footer,
            Order = 900)]
        [CultureSpecific]
        public virtual string TwitterFooterLink { get; set; }

        [Display(Name = "Facebook link",
            Description = "Here you select which Facebook account will be linked in the footer.",
            GroupName = TabGroupNames.Footer,
            Order = 1000)]
        [CultureSpecific]
        public virtual string FacebookFooterLink { get; set; }

        [Display(Name = "LinkedIn link",
            Description = "Here you select which LinkedIn account will be linked in the footer.",
            GroupName = TabGroupNames.Footer,
            Order = 1100)]
        [CultureSpecific]
        public virtual string LinkedinFooterLink { get; set; }

        [Display(Name = "Bottom text",
            Description = "The bottom text of the footer",
            GroupName = TabGroupNames.Footer,
            Order = 1700)]
        [CultureSpecific]
        public virtual XhtmlString FooterBottomText { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Footer, Order = 1750)]
        [UIHint(UIHint.Textarea)]
        public virtual string ChinaIcpFooterText { get; set; }

        #endregion

        #region Marketplace

        /// <summary>
        ///     Page reference to the Marketplace pages.
        /// </summary>

        [AllowedTypes(typeof(SectionStartPage))]
        [Display(Name = "Marketplace start page", Description = "Reference to a root page for Marketplace pages.",
            GroupName = TabGroupNames.Marketplace, Order = 100)]
        public virtual PageReference MarketplacePagesContainer { get; set; }

        [Display(Name = "Force update marketplace data", Description = "Update existing data even it doesn't change",
            GroupName = TabGroupNames.Marketplace, Order = 90)]
        public virtual bool ForceUpdateMarketplaceImportJob { get; set; }

        [AllowedTypes(typeof(MarketplaceGenericListPage))]
        [Display(Name = "Marketplace listing page", Description = "",
            GroupName = TabGroupNames.Marketplace, Order = 300)]
        public virtual PageReference MarketplaceListingPage { get; set; }

        [Display(Name = "Marketplace badge information link", Description = "Reference to badge information page.",
            GroupName = TabGroupNames.Marketplace, Order = 400)]
        public virtual Url MarketplaceBadgeInformationLink { get; set; }

        [Display(Name = "Marketplace visitor group", Description = "Id of additional information visitor group", GroupName = TabGroupNames.Marketplace, Order = 500)]
        public virtual string MarketplaceAdditionalInformationVisitorGroupId { get; set; }

        [Display(Name = "Marketplace product image fallback", Description = "An image which is used as a default one. To be a fallback image shows on marketplace product listing and details.",
            GroupName = TabGroupNames.Marketplace, Order = 600)]
        [UIHint(QbankHint.QBankMedia)]
        public virtual ContentReference MarketplaceProductImageFallback { get; set; }

        [Display(Name = "Marketplace company image fallback", Description = "An image which is used as a default one. To be a fallback image shows on marketplace company listing and details.",
            GroupName = TabGroupNames.Marketplace, Order = 700)]
        [UIHint(QbankHint.QBankMedia)]
        public virtual ContentReference MarketplaceCompanyImageFallback { get; set; }

        [Display(Name = "Overwrite modified from", Description = "Get data from a specific date instead of the last execution job", Order = 800, GroupName = TabGroupNames.Marketplace)]
        [UIHint("DateTimePicker")]
        public virtual string MarketplaceModifiedFrom { get; set; }

        [Display(Name = "Purchase button text", Description = "", GroupName = TabGroupNames.Marketplace, Order = 900)]
        public virtual string MarketplacePurchaseButtonText { get; set; }

        #endregion

        #region Setting

        [Display(GroupName = TabGroupNames.Settings, Order = 20)]
        [ScaffoldColumn(false)]
        public virtual bool UseTemporaryTopNavigation { get; set; }

        [Display(Name = "Indexing disabled", Description = "Marked to not index this page.",
                    GroupName = TabGroupNames.Settings)]
        [ScaffoldColumn(false)]
        public override bool IndexingDisabled
        {
            get => true;
            set { }
        }

        [Display(GroupName = TabGroupNames.Settings, Order = 10000)]
        [ScaffoldColumn(false)]
        public virtual string NotificationUsersEmail { get; set; }

        [Display(GroupName = TabGroupNames.Settings, Order = 11000)]
        [ScaffoldColumn(false)]
        public virtual bool EnableTraceEvent { get; set; }

        [Display(GroupName = TabGroupNames.Settings, Order = 18000)]
        public virtual string LightGalleryLicenseKey { get; set; }
        
        [GroupingHeader("150th anniversary settings")]
        [Display(GroupName = SystemTabNames.Settings, Order = 12000)]
        public virtual bool ShowPromotionLinkInMenu { get; set; }
        
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Settings, Order = 13000)]
        public virtual ContentReference AnniversaryLogotype { get; set; }
        
        [Display(GroupName = TabGroupNames.Settings, Order = 14000)]
        public virtual string AnniversaryLogotypeAltText { get; set; }
        
        [Display(GroupName = TabGroupNames.Settings, Order = 15000)]
        public virtual string AnniversaryLogotypeTitle { get; set; }
        
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Settings, Order = 16000)]
        public virtual ContentReference PromotionBackground { get; set; }
        
        [Display(GroupName = TabGroupNames.Settings, Order = 17000)]
        public virtual ContentReference AnniversaryLink { get; set; }
        
        #endregion

        #region ContentProvider

        [Display(Name = "Remove Old index on init Provider",
            GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 0)]
        [ScaffoldColumn(false)]
        public virtual bool RemoveOnInit { get; set; }

        [Display(Name = "Disable Provider",
            GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 5)]
        [ScaffoldColumn(false)]
        public virtual bool DisableProvider { get; set; }

        [Display(Name = "Enable index on starting site",
            GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 10)]
        [ScaffoldColumn(false)]
        public virtual bool EnableIndexOnStartSite { get; set; }

        [Display(Name = "Remove all news index provider ignore provider version",
            GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 50)]
        [ScaffoldColumn(false)]
        public virtual bool RemoveNewsProviderIndexIgnoreVersion { get; set; }

        [Display(Name = "Folder mapper",
            GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 100)]
        [EditorDescriptor(EditorDescriptorType = typeof(CustomCollectionEditorDialogDragDropDescriptor<MappingProviderProperty>))]
        public virtual IList<MappingProviderProperty> ProvidersMapped { get; set; }

        [Display(GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 1000)]
        [SelectMany(SelectionFactoryType = typeof(ProviderLanguageSlectionFactory))]
        public virtual string ProviderLanguageList { get; set; }

        [Display(GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 2000)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual IList<ContentReference> AvailableTypesReferences { get; set; }

        [Display(GroupName = TabGroupNames.GlobalCopyContentSetting, Order = 3000)]
        [AllowedTypes(typeof(MarketTagPage))]
        [MarketContainerReference("5")]
        public virtual IList<ContentReference> AvailableMarketsReferences { get; set; }

        public int SettingId => ContentLink.ID;

        #endregion
        
        #region Schedule job settings

        [GroupingHeader("Import portfolio jobs setting")]
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 100)]
        [Range(1, int.MaxValue)]
        public virtual int? RetryPortfolioJobDelayInSeconds { get; set; }
        
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 200)]
        [Range(1, 10)]
        public virtual int? RetryPortfolioJobMaxAttempts { get; set; }
        
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 250)]
        public virtual bool ForceReImportRAppProducts { get; set; }
        
        [GroupingHeader("API status check job setting")]
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 300)]
        public virtual ContentReference ApiStatusCheckInput { get; set; }
        
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 3000)]
        public virtual int? MaxQBankAiMigrationJobThread { get; set; }
        #endregion
        
        #region Page recommendation settings

        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 10)]
        [Range(1, int.MaxValue)]
        public virtual int NumberOfVisit { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 20)]
        [Range(0, 100)]
        public virtual int NumberOfVisitWeightage { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 30)]
        [Range(1, int.MaxValue)]
        public virtual int TimeSpent { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 40)]
        [Range(0, 100)]
        public virtual int TimeSpentWeightage { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 50)]
        [Range(1, 100)]
        public virtual int ScrollPercentage { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 60)]
        [Range(0, 100)]
        public virtual int ScrollPercentageWeightage { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 70)]
        public virtual int ShowPopupInSeconds { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 80)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<EricssonContentType>))]
        public virtual IList<EricssonContentType> RecommendContentTypes { get; set; }
        
        [Display(GroupName = TabGroupNames.PageRecommendationSettings, Order = 80)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<EricssonContentType>))]
        public virtual IList<EricssonContentType> ShowRecommendPopupContentTypes { get; set; }
        
        [GroupingHeader("Custom index job setting")]
        
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 300)]
        [Range(0, 8)]
        public virtual int? MaxThread { get; set; }
        
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 400)]
        public virtual bool ClearOldData { get; set; }
        
        [Display(GroupName = TabGroupNames.ScheduleJobsSettings, Order = 500)]
        public virtual IList<CustomIndexSettingsBlock> IndexSettingsBlocks { get; set; }
        
        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            IndexingDisabled = true;
            VisibleInMenu = false;// uncheck the "Display in navigation"
            ShowMarketSelector = true;
            SiteName = "ericsson.com";
            UseSiteSwitcher = true;
            ShowSignIn = true;
            EnabledVideoPlayer = KalturaPlayerIdConstants.UiConfId;
            EnabledAudioPlayer = KalturaPlayerIdConstants.AudioUiConfId;
        }

        [ScaffoldColumn(false)]
        public override bool ExcludeFromSiteMap { get; set; }


        [ScaffoldColumn(false)]
        public override bool IncludeFeedbackToPage { get; set; }
    }
}