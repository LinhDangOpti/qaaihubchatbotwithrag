using System.ComponentModel.DataAnnotations;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Tools.PortfolioFaker.Models.Blocks;
using Ericsson.Tools.PortfolioFaker.Models.SelectionFactory;

namespace Ericsson.Tools.PortfolioFaker.Models.Pages;

[ContentType(DisplayName = "Product Page Container Faker", GUID = "8AF3F272-DEA7-4EB2-BAE1-DF8C067434B9",
    Description = "A fake product page container for generating test data",
    Order = 30,
    GroupName = Global.TypeGroupNames.ProductCatalog, AvailableInEditMode = true)]
public class ProductPageContainerFaker : SitePageData
{
    [Display(Name = "Product structure API response code",
        Description = "Return selected response code from listing api", Order = 10, GroupName = Global.TabGroupNames.Content)]
    [SelectOne(SelectionFactoryType = typeof(HttpStatusCodeFakerSelectionFactory))]
    public virtual string ProductStructureApiResponseCode { get; set; }
    
    [Display(Name = "rApp filters",
        Description = "Create rApp filter selection in each products", Order = 20, GroupName = Global.TabGroupNames.Content)]
    public virtual IList<RAppFilterDictionaryBlockFaker> RAppFilters { get; set; }
}