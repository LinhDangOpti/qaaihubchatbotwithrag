using System;
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages.Abstractions
{
    /// <summary>
    /// Used for pages that have html view which will be shown for readers.
    /// </summary>
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [EricssonAvailableContent(Excludes = new[] { typeof(GenericSearchBlock) })]
    public abstract class PublicContentPage : SitePageData, IEriChangeTrackable
    {
        #region Market



        #endregion

        #region Content tab

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Display(Name = "Preamble", Order = 200, GroupName = TabGroupNames.Content)]
        [UIHint(UIHint.Textarea)]
        public virtual string Preamble { get; set; }

        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString MainBody { get; set; }

        #endregion

        #region Metadata tab

        [JsonIgnore]
        [Searchable(false)]
        [CultureSpecific]
        [EriEmailAddress(ErrorMessage = ValidationMessagePath.MustBeEricssonEmail)]
        [NotShowInTranslationView]
        [Display(Name = "Content Owner Email ", GroupName = TabGroupNames.Metadata, Order = 5)]
        public virtual string ContentOwnerEmail { get; set; }

        [Display(Name = "Browser title", GroupName = TabGroupNames.Metadata, Order = 100,
            Description = "Displays in the search results of search engines. Critical SEO element. Max 55 characters.")]
        [CultureSpecific]
        [UIHint("TextBoxWithStatistics")]
        public virtual string MetaTitle { get; set; }

        [Display(Name = "Adds '- Ericsson' at the end of the browser title", GroupName = TabGroupNames.Metadata, Order = 120,
            Description = "If Ericsson is present in the actual title, deselect this option to remove '- Ericsson' at the end of it.")]
        [CultureSpecific]
        public virtual bool AppendBrowserTitleSuffix { get; set; }

        [Display(Name = "Meta keywords", GroupName = TabGroupNames.Metadata, Order = 200,
            Description = "Limited SEO impact. Meta keywords are still valued by the Russian search engine Yandex. Add max. 3 keywords. Avoid keyword stuffing and irrelevant keywords. Use close variants of the main target keyword of your page.")]
        [CultureSpecific]
        [BackingType(typeof(PropertyStringList))]
        [UIHint("SeparatedString")]
        public virtual IEnumerable<string> MetaKeywords { get; set; }

        [Display(Name = "Meta description", GroupName = TabGroupNames.Metadata, Order = 300,
            Description = "High SEO impact. Character length: between 150-160, including spaces. Incorporate target keyword. Summarize a page’s content. Purpose: to get someone to click your link in the search results.")]
        //[StringLength(155, MinimumLength = 0, ErrorMessage = "Meta description must be a string type with a maximum length of '155'.")]
        [CultureSpecific]
        [UIHint("TextAreaWithStatistics")]
        public virtual string MetaDescription { get; set; }

        [JsonIgnore]
        [Searchable(false)]
        [Display(Name = "Share description", GroupName = TabGroupNames.Metadata, Order = 400,
            Description = "Displays (together with Share image) when sharing the page on social media. Max 110 characters.")]
        //[StringLength(110, MinimumLength = 0, ErrorMessage = "Share description must be a string type with a maximum length of '110'.")]
        [CultureSpecific]
        [UIHint("TextAreaWithStatistics")]
        public virtual string ShareDescription { get; set; }

        [JsonIgnore]
        [Display(Name = "Share image", GroupName = TabGroupNames.Metadata, Order = 500,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [CultureSpecific]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference ShareImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [Display(Name = "Share image alt", GroupName = TabGroupNames.Metadata, Order = 600,
            Description = "Description of what the share image is depicting. Important for screen readers on shared social media.")]
        [CultureSpecific]
        public virtual string ShareImageAlt { get; set; }

        [Searchable(false)] // not search on this property (this property is not present in SearchText)
        [Display(Name = "Search engine visibility", GroupName = TabGroupNames.Metadata, Order = 700,
            Description = "Specify the search engine combination you want for this page, \"NOINDEX, NOFOLLOW\", \"INDEX, NOFOLLOW\", \"NOINDEX, FOLLOW\" or \"INDEX, FOLLOW\". This choice will be added as meta tag in the head of the page and will be reflected in robots.txt file.")]
        [CultureSpecific]
        [SelectOne(SelectionFactoryType = typeof(SearchEngineVisibilitySelectionFactory))]
        public virtual string SearchEngineVisibility { get; set; }

        [Display(Name = "Canonical Link", GroupName = TabGroupNames.Settings, Order = 900)]
        [CultureSpecific]
        public virtual ContentReference CanonicalLink { get; set; }

        [ReadOnly(true)]
        [Display(GroupName = TabGroupNames.Metadata, Order = 1300)]
        public virtual bool IsPrioritizedLandingPage { get; set; }
        
        [Display(Name = "MetaKeyword from Word Cloud (GST collector)", Order = 4500, GroupName = TabGroupNames.Metadata)]
        [ReadOnly(true)]
        [CultureSpecific]
        [UIHint("textarea")]
        [NotShowInTranslationView]
        public virtual string MetaKeywordWordCloud { get; set; }
        
        public string WordCloudFlatten
        {
            get
            {
                return string.Join(" - ", WordCloudsData.Select(_ => $",{_.GetFlattenData()},"));
            }
        }

        [Display(Order = 5000, GroupName = TabGroupNames.Metadata)]
        [ReadOnly(true)]
        [CultureSpecific]
        [Searchable(false)]
        [NotShowInTranslationView]
        public virtual string WordCloudsDataStr {
            get
            {
                return this.GetPropertyValue(_ => _.WordCloudsDataStr);
            }
            set
            {
                this.SetPropertyValue(page => page.WordCloudsDataStr, value);
                var wordCloud = string.Join(",", WordCloudsData.Select(_ => _.Word));
                this.SetPropertyValue(page => page.MetaKeywordWordCloud, wordCloud);
            } 
        }
        
        [JsonIgnore]
        [Ignore]
        [Searchable(false)]
        public IList<WordCloudModel> WordCloudsData
        {
            get
            {
                if (string.IsNullOrWhiteSpace(WordCloudsDataStr))
                {
                    return new List<WordCloudModel>();
                }
                try
                {
                    return JsonConvert.DeserializeObject<IList<WordCloudModel>>(WordCloudsDataStr);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return new List<WordCloudModel>();
                }

              
            }
        }
        
        #endregion

        #region Tags

        [CultureSpecific]
        [Display(Name = "Visible For Market Page", Order = 100, GroupName = TabGroupNames.Tags)]
        [AllowedTypes(typeof(MarketTagPage))]
        [MarketContainerReference]
        public virtual IList<ContentReference> MarketVisible
        {
            get
            {
                var marketVisible = this.GetPropertyValue(p => p.MarketVisible);

                // If the property is null, we need to set it explicitly to an empty list
                // due to an EPiServer Find issue which doesn't update index for empty IEnumerable property.
                return marketVisible != null && marketVisible.Any()
                    ? marketVisible
                    : new List<ContentReference>();
            }
            set { this.SetPropertyValue(p => p.MarketVisible, value); }
        }


        [CultureSpecific]
        [Display(Name = "Restricted For Market Page", Order = 200, GroupName = TabGroupNames.Tags)]
        [AllowedTypes(typeof(MarketTagPage))]
        [MarketContainerReference]
        [ScaffoldColumn(false)]
        public virtual IList<ContentReference> MarketRestricted { get; set; }

        [Display(Name = "Content type tag", GroupName = TabGroupNames.Tags, Order = 300)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual PageReference ContentTypeTag { get; set; }

        [Display(Name = "Category tags", GroupName = TabGroupNames.Tags, Order = 400,
            Description = "Add 1-3 tags, to make page display in filtered listings and feeds.")]
        [AllowedTypes(typeof(TagPage))]
        [EnumerableRange(0, 3, "Category tags")]
        [CategoryContainerReference]
        [TagRestriction(IsCategoryTagAllowed = true)]
        public virtual IList<ContentReference> ContentTags { get; set; }
        public bool HasContentTags { get => ContentTags != null && ContentTags.Count > 0; }

        [CultureSpecific]
        [Display(Name = "Hashtags", GroupName = TabGroupNames.Tags, Order = 500,
            Description = "Add 1-3 topics in free text, to highlight time limited topics. ")]
        [BackingType(typeof(PropertyStringList))]
        [UIHint("SeparatedString")]
        public virtual IEnumerable<string> HashTags { get; set; }
        public bool HasHashTags { get => HashTags != null && HashTags.Any(); }

        [CultureSpecific]
        [Display(Name = "Internal tags", GroupName = TabGroupNames.Tags, Order = 600,
            Description = "Invisible tag for analytical purposes, e.g. page ownership for follow-ups.")]
        [AllowedTypes(typeof(TagPage))]
        [InternalTagContainerReference]
        [TagRestriction(IsInternalTagAllowed = true)]
        public virtual IList<ContentReference> InternalTags { get; set; }

        #endregion

        #region Layout
        
        [Display(Name = "Hide Breadcrumbs", GroupName = TabGroupNames.Layout, Order = 20)]
        [ScaffoldColumn(false)]
        public virtual bool HideBreadcrumbs { get; set; }

        [Display(Name = "Show left Menu", GroupName = TabGroupNames.Layout, Order = 100)]
        [ScaffoldColumn(false)]
        public virtual bool ShowLeftMenu { get; set; }

        [Display(Name = "Select to display only this page's sub pages in the left-side menu.", GroupName = TabGroupNames.Layout, Order = 120)]
        [ScaffoldColumn(false)]
        public virtual bool ShowLeftMenuOnlyOneParentPage { get; set; }

        [Display(Name = "Show Sub-pages in Section Menu", GroupName = TabGroupNames.Layout, Order = 200)]
        [ScaffoldColumn(false)]
        public virtual bool ShowSectionTopMenuChild { get; set; }

        [Display(Name = "Show Siblings in Section Menu", GroupName = TabGroupNames.Layout, Order = 300)]
        [ScaffoldColumn(false)]
        public virtual bool ShowSectionTopMenu { get; set; }

        [Display(Name = "Hide this page in Sub Menu", GroupName = TabGroupNames.Layout, Order = 400)]
        [ScaffoldColumn(false)]
        public virtual bool HideInThisSubMenu { get; set; }

        [Display(Name = "Show sub-pages in Sub Menu", GroupName = TabGroupNames.Layout, Order = 500)]
        [ScaffoldColumn(false)]
        public virtual bool ShowSubPagesInTopMenu { get; set; }

        [Display(Name = "Hide header", GroupName = TabGroupNames.Layout, Order = 600)]
        [ScaffoldColumn(false)]
        public virtual bool HideHeader { get; set; }

        #endregion

        #region Settings tab
        
        [Display(GroupName = SystemTabNames.Settings, Order = 3650)]
        public virtual bool EnableWebExperimentation { get; set; }

        

        
        
        #endregion

        [ScaffoldColumn(false)]
        [Editable(false)]
        public virtual bool HasForm { get; set; }

        /// <summary>
        /// Contains groups of Id of added VGs
        /// </summary>
        [ScaffoldColumn(false)]
        [Editable(false)]
        public virtual IEnumerable<string> AddedVisitorGroups { get; set; }
        
        #region Eri ChangeTrackable

        [ScaffoldColumn(false)]
        public virtual DateTime ActualSavedTime { get; set; }

        #endregion

        [Display(Name = "Prevent word cloud job re-generating word cloud", Order = 100000,
            GroupName = SystemTabNames.Settings)]
        [ShowModifyMetadataForAdmin]
        public virtual bool PreventJobRegenerateWordCloud { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            AppendBrowserTitleSuffix = true;
            SearchEngineVisibility = RobotConfiguration.IndexFollow;
        }
    }
}