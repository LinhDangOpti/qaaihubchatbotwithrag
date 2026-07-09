using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Website.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace Ericsson.Website.Controllers.Pages
{
    public class MarketplaceGenericListPageController : PublicPageControllerBase<MarketplaceGenericListPage>
    {
        private readonly IMarketplaceService _marketplaceService;
        private readonly IFindHelper _findHelper;

        public MarketplaceGenericListPageController(IMarketplaceService marketplaceService,
            IFindHelper findHelper)
        {
            _marketplaceService = marketplaceService;
            _findHelper = findHelper;
        }

        [CacheControlFilter]
        public ActionResult Index(MarketplaceGenericListPage currentPage)
        {
            var model = new MarketplaceGenericListPageModel(currentPage);

            // Render all result on to the page during first load to support search engine indexing
            // Get the parameters for listing filter.
            var query = Request.Query[Global.ListingQueryStrings.Query].ToString();
            var pageNumString = Request.Query[Global.ListingQueryStrings.PageNum].ToString();
            var features = Request.Query[Global.ListingQueryStrings.FeatureFilters].ToString();
            var sorting = Request.Query[Global.ListingQueryStrings.Sorting].ToString();
            var match = Request.Query[Global.ListingQueryStrings.Match].ToString();

            // Parse the parameters to the required types
            var pageNum = 1;
            if (!string.IsNullOrWhiteSpace(pageNumString))
                int.TryParse(pageNumString, out pageNum);

            if (!string.IsNullOrEmpty(features))
            {
                features = HttpUtility.UrlDecode(features);

                features = features.Replace("_", " ");
            }


            var filters = StringHelpers.ConvertQueryStringToProductFeatures(features);

            model.MarketplaceFeatures = _marketplaceService.GetMarketplaceFeaturesForFilter(filters).Order();

            // Execute Find Query to get the result set.
            var findResult = _findHelper.GetMarketplaceProduct(query, filters, sorting, match, Global.PageSizes.GenericMarketplaceProductPageSize, pageNum);

            model.InitialList = findResult.ToApiModel(ModelConversionHelper.ConvertMarketplaceProductPageForWebApi);

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}