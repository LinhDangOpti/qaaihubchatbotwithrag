using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Components;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Website.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Components;

public class RAppFiltersViewComponent : ViewComponent 
{
    private readonly IRAppService _rAppService;
    private readonly IFindHelper  _findHelper;

    public RAppFiltersViewComponent(IRAppService rAppService, IFindHelper findHelper)
    {
        _rAppService = rAppService;
        _findHelper = findHelper;
    }
    
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var filters = await _rAppService.GetAllRAppFiltersAsync();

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
        
        var selectedFilters = StringHelpers.ConvertQueryStringToProductFeatures(features);

        var findResult = await _findHelper.GetRAppProduct(query, selectedFilters, sorting, match,
            Global.PageSizes.GeneralPageSize, pageNum);
        
        var apiModelResult = findResult.ToApiModel(ModelConversionHelper.ConvertProductPageForWebApi);
        
        var viewModel = new RAppFiltersComponentViewModel
        {
            Filters = filters.Items.Select(f => new RAppFilter
            {
                Name = f.Name,
                DisplayName = f.DisplayName,
                RAppFilterValues = f.Values.Select(v => new RAppFilterValue
                {
                    Value = v.Key,
                    TotalProduct = v.Value
                }).ToList()
            }).ToList(),
            ProductList = apiModelResult
        };

        return View(viewModel);
    }
}