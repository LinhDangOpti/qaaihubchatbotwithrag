using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Tools.PortfolioFaker.Models.Blocks;
using Ericsson.Tools.PortfolioFaker.Models.SelectionFactory;

namespace Ericsson.Tools.PortfolioFaker.Models.Pages;

[ContentType(DisplayName = "Product Page Faker", GUID = "4FD5B400-9E2E-4826-8409-68CBFF93FA0A", Description = "A fake product page for generating test data",
    Order = 30,
    GroupName = Global.TypeGroupNames.ProductCatalog, AvailableInEditMode = true)]
public class ProductPageFaker : PublicContentPage
{
    [Display(Order = 10)]
    public virtual string Code { get; set; }
    
    [Display(Order = 20)]
    public virtual string Heading { get; set; }
    
    [Display(Order = 30)]
    [AllowedTypes(typeof(ProductPageFaker))]
    public virtual ContentArea SubProducts { get; set; }
    
    [Display(Order = 40)]
    [Editable(false)]
    [AllowedTypes(typeof(ProductPageFaker))]
    public virtual ContentArea ParentProducts { get; set; }
    
    public virtual XhtmlString Description { get; set; }
    public virtual string Thumbnail { get; set; }
    public virtual string ThumbnailAltText { get; set; }
    public virtual string Image { get; set; }
    public virtual string ImageAltText { get; set; }
    
    public virtual IList<int> CategoryTags { get; set; }
    
    public virtual IList<string> Keywords { get; set; }
    
    public virtual IList<BenefitBlockFaker> Benefits { get; set; }
    
    public virtual IList<CustomTabFaker> CustomTabs { get; set; }
    
    public virtual IList<HighlightBlockFaker> Highlights { get; set; }
    
    public virtual IList<EridocBlockFaker> Eridocs { get; set; }
    
    public virtual IList<LinkBlockFaker> Links { get; set; }
    
    public virtual IList<ErkPlayBlockFaker> ErkPlays { get; set; }

    #region rApp

    public virtual string Classification { get; set; }
    
    public virtual IList<RAppFilterSelectionBlockFaker> RAppFilters { get; set; }
    
    #endregion
    
    [Display(Order = 1000)]
    [SelectOne(SelectionFactoryType = typeof(HttpStatusCodeFakerSelectionFactory))]
    public virtual string ApiResponseCode { get; set; }
    
    #region Hidden properties

    [ScaffoldColumn(false)]
    public override XhtmlString MainBody { get; set; }

    #endregion

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        ContentOwnerEmail = "service_account@ericsson.com";
    }
}