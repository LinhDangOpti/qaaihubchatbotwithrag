using Ericsson.Core.Business;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Website.Components
{
    public class ProductCatalogViewComponent : ViewComponent
    {
        private readonly ContentLocator _contentLocator;

        public ProductCatalogViewComponent(ContentLocator contentLocator)
        {
            _contentLocator = contentLocator;
        }

        public async Task<IViewComponentResult> InvokeAsync(IEnumerable<ProductPageModel> productLinks)
        {
            return await Task.FromResult(View(productLinks));
        }
    }
}