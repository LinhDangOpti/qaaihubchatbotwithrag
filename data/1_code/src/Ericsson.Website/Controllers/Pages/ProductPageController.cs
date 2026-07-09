using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Controllers.Pages
{
    public class ProductPageController : PublicPageControllerBase<ProductPage>
    {
        [CacheControlFilter]
        public ActionResult Index(ProductPage currentPage)
        {
            var model = new ProductPageModel(currentPage);

            //Get first level child pages
            var children = contentRepository.GetChildren<ProductPage>(currentPage.ContentLink).ToList();

            //get all descendents of first level child pages above
            if (children.Any())
            {
                model.SubProducts = new List<ProductPageModel>();
                model.SubProducts.AddRange(children.Select(c => new ProductPageModel(c)
                {
                    SubProducts = ViewModelHelpers.GetAllProductDescendents(c)
                }));
            }

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}