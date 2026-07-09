using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.PropertyLists.MarketplaceProductFeatures;
using static Ericsson.Core.Global;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(
        DisplayName = "Marketplace product page",
        GUID = "453FEA8C-4B44-4FDE-9A57-51DFF0093610",
        Description = "Displays partner product info imported from SAP/Hybris.",
        Order = 25,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class MarketplaceProductPage : PublicContentPage, IShareLinksPage
    {
        [Editable(false)]
        [Display(Name = "Heading", Description = "'Product name' value from API", Order = 100, GroupName = TabGroupNames.ImportData)]
        public virtual string ProductName { get; set; }

        [Editable(false)]
        [Display(Name = "Product ID", Order = 200, GroupName = TabGroupNames.ImportData)]
        public virtual string ProductId { get; set; }

        [Editable(false)]
        [Display(Name = "Description", Order = 300, GroupName = TabGroupNames.ImportData)]
        public virtual XhtmlString Description { get; set; }

        [Editable(false)]
        [Display(Name = "Description HTML", Order = 400, GroupName = TabGroupNames.ImportData)]
        public virtual XhtmlString DescriptionHtml { get; set; }

        [Editable(false)]
        [Display(Name = "Additional information", Order = 500, GroupName = TabGroupNames.ImportData)]
        public virtual XhtmlString AdditionalInformation { get; set; }

        [Editable(false)]
        [Display(Name = "Image", Order = 600, GroupName = TabGroupNames.ImportData)]
        public virtual Url Thumbnail { get; set; }

        [Editable(false)]
        [Display(Name = "Badge ID", Order = 700, GroupName = TabGroupNames.ImportData)]
        public virtual IList<string> BadgeIds { get; set; } = new List<string>();

        [Editable(false)]
        [Display(Name = "Weight", Order = 800, GroupName = TabGroupNames.ImportData)]
        public virtual int Weight { get; set; }

        [Editable(false)]
        [Display(Name = "Product information", Order = 1000, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<MarketplaceProductFeature>))]
        public virtual IList<MarketplaceProductFeature> ProductInformation { get; set; }

        [Editable(false)]
        [Display(Name = "Product features", Order = 1100, GroupName = TabGroupNames.ImportData)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<MarketplaceProductFeature>))]
        public virtual IList<MarketplaceProductFeature> ProductFeatures { get; set; }

        [Editable(false)]
        [Display(Name = "Quote email", Order = 1200, GroupName = TabGroupNames.ImportData)]
        public virtual string QuoteEmail { get; set; }

        [Editable(false)]
        [Display(Name = "EAN", Order = 1300, GroupName = TabGroupNames.ImportData)]
        public virtual string Ean { get; set; }

        [Editable(false)]
        [Display(Name = "Company ID", Order = 1400, GroupName = TabGroupNames.ImportData)]
        public virtual string CompanyId { get; set; }

        [Editable(false)]
        [Display(Name = "Company name", Order = 1500, GroupName = TabGroupNames.ImportData)]
        public virtual string CompanyName { get; set; }

        [Editable(false)]
        [Display(Name = "Company logo", Order = 1600, GroupName = TabGroupNames.ImportData)]
        public virtual Url CompanyLogo { get; set; }

        [Editable(false)]
        [Display(Name = "Similar products", Order = 1700, GroupName = TabGroupNames.ImportData)]
        public virtual IList<string> SimilarProducts { get; set; } = new List<string>();

        [Editable(false)]
        [Display(Name = "Purchase page URL", Order = 1800, GroupName = TabGroupNames.ImportData)]
        public virtual string PurchasesPageUrl { get; set; }

        [Editable(false)]
        [Display(Name = "Buy now", Order = 1900, GroupName = TabGroupNames.ImportData)]
        public virtual bool BuyNow { get; set; }

        [Editable(false)]
        [Display(Name = "Datasheet", Order = 2000, GroupName = TabGroupNames.ImportData)]
        public virtual string DataSheet { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Created time", Description = "", Order = 2100, GroupName = TabGroupNames.ImportData)]
        public virtual string CreatedTime { get; set; }

        [Editable(false)]
        [CultureSpecific]
        [Display(Name = "Modified time", Description = "", Order = 2200, GroupName = TabGroupNames.ImportData)]
        public virtual string ModifiedTime { get; set; }


        #region Hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string Checksum { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            AppendBrowserTitleSuffix = false;
        }

        public string GetPurchasePageUrl()
        {
            if (BuyNow && !string.IsNullOrEmpty(PurchasesPageUrl))
                return PurchasesPageUrl;

            return null;
        }
    }
}