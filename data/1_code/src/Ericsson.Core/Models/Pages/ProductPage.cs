using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Pages.ProductPageComponents;
using Newtonsoft.Json;
using Qbank.Connector.Core.Web;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Product", GUID = "f44774ea-6519-4141-9153-ed0800471950", Description = "Product page from product catalog",
        Order = 30,
        GroupName = TypeGroupNames.Content, AvailableInEditMode = false)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class ProductPage : PublicContentPage, IHasQBankKalturaPicker, IShareLinksPage
    {
        #region Import data tab

        [Editable(false)]
        [Display(Name = "Title", Order = 80, GroupName = TabGroupNames.ImportData)]
        public virtual string Title { get; set; }

        [Editable(false)]
        [Display(Name = "Heading", Order = 85, GroupName = TabGroupNames.ImportData)]
        public override string Heading { get; set; }

        [Editable(false)]
        [Display(Name = "Code", Order = 90, GroupName = TabGroupNames.ImportData)]
        public virtual string Code { get; set; }

        [Editable(false)]
        [Display(Name = "Preamble", Order = 95, GroupName = TabGroupNames.ImportData)]
        public override string Preamble { get; set; }

        [Editable(false)]
        [Display(Name = "Description", Order = 100, GroupName = TabGroupNames.ImportData)]
        public virtual XhtmlString Description { get; set; }

        [Editable(false)]
        [Display(Name = "Benefits", Order = 110, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Benefit>))]
        public virtual IList<Benefit> Benefits { get; set; }

        [Editable(false)]
        [Display(Name = "Custom Tabs", Order = 120, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<CustomTab>))]
        public virtual IList<CustomTab> CustomTabs { get; set; }

        [Editable(false)]
        [Display(Name = "Hightlights", Order = 140, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Highlight>))]
        public virtual IList<Highlight> Highlights { get; set; }

        [Editable(false)]
        [Display(Name = "Links", Order = 150, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Link>))]
        public virtual IList<Link> Links { get; set; }

        [Editable(false)]
        [Display(Name = "Documents", Order = 150, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<EriDoc>))]
        public virtual IList<EriDoc> Documents { get; set; }

        [Editable(false)]
        [UIHint(UIHint.QBankMedia)]
        [Display(Name = "Image", Order = 160, GroupName = TabGroupNames.ImportData)]
        public virtual string Image { get; set; }

        [Editable(false)]
        [Display(Name = "Image alt", Order = 170, GroupName = TabGroupNames.ImportData)]
        public virtual string ImageAlt { get; set; }

        [Editable(false)]
        [UIHint(UIHint.QBankMedia)]
        [Display(Name = "Thumbnail", Order = 180, GroupName = TabGroupNames.ImportData)]
        public virtual string Thumbnail { get; set; }

        [Editable(false)]
        [Display(Name = "Thumbnail alt", Order = 190, GroupName = TabGroupNames.ImportData)]
        public virtual string ThumbnailAlt { get; set; }

        [Editable(false)]
        [Display(Name = "Creation time", Order = 200, GroupName = TabGroupNames.ImportData)]
        public virtual string CreationTime { get; set; }

        [Editable(false)]
        [Display(Name = "Keywords", Order = 210, GroupName = TabGroupNames.ImportData)]
        [BackingType(typeof(PropertyStringList))]
        [UIHint("SeparatedString")]
        public virtual IEnumerable<string> Keywords { get; set; }

        [Editable(false)]
        [Display(Name = "Browser title", Order = 220, GroupName = TabGroupNames.ImportData)]
        public virtual string BrowserTitle { get; set; }

        [GroupingHeader("Erk Play Id")]
        [Editable(false)]
        [Display(Order = 230, GroupName = TabGroupNames.ImportData)]
        public virtual string ErkPlayIdCode { get; set; }

        [Editable(false)]
        [Display(Order = 240, GroupName = TabGroupNames.ImportData)]
        public virtual string KalturaId { get; set; }
        
        [Editable(false)]
        [Display(Order = 250, GroupName = TabGroupNames.ImportData)]
        public virtual string ObjectId { get; set; }

        [Editable(false)]
        [Display(Order = 260, GroupName = TabGroupNames.ImportData)]
        public virtual string ThumbUrl { get; set; }

        #region rApp properties

        [GroupingHeader("rApps")]
        [Editable(false)]
        [Display(Order = 270, GroupName = TabGroupNames.ImportData)]
        public virtual string Classification { get; set; }
        
        [Editable(false)]
        [Display(Order = 280, GroupName = TabGroupNames.ImportData)]
        [CultureSpecific]
        [BackingType(typeof(PropertyStringList))]
        [UIHint("SeparatedString")]
        public virtual IEnumerable<string> RAppFilterCollection { get; set; }
        
        #endregion
        
        #endregion

        #region Tags tab

        [Editable(false)]
        [Display(Name = "Content type tag", GroupName = TabGroupNames.Tags, Order = 300)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public override PageReference ContentTypeTag { get; set; }

        [Editable(false)]
        [Display(Name = "Category tags", GroupName = TabGroupNames.Tags, Order = 400,
            Description = "Add 1-3 tags, to make page display in filtered listings and feeds.")]
        [AllowedTypes(typeof(TagPage))]
        [CategoryContainerReference]
        [TagRestriction(IsCategoryTagAllowed = true)]
        public override IList<ContentReference> ContentTags { get; set; }

        #endregion

        #region Ignored Properties
        [JsonIgnore]
        public Tabs Tabs {
            get
            {
                return new Tabs
                {
                    CustomTabs = CustomTabs,
                    Links = Links
                };
            }
        }
        #endregion

        #region Hidden Properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string Checksum { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override IEnumerable<string> HashTags { get; set; }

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
        public virtual DateTime ApiModifiedTime { get; set; }

        [ScaffoldColumn(false)]
        public virtual ContentReference QBankMediaFile { get; set; }
        
        [ScaffoldColumn(false)]
        public virtual string QBankKalturaId { get; set; }
        
        /// <summary>
        /// Store the Kaltura media information (from Kaltura API) in JSON format.
        /// </summary>
        [ScaffoldColumn(false)]
        [Editable(false)]
        [Display(Order = 241, GroupName = TabGroupNames.ImportData)]
        public virtual string KalturaMediaInformation { get; set; }

        #endregion

        public string GetKalturaId()
        {
            return KalturaId;
        }
    }
}