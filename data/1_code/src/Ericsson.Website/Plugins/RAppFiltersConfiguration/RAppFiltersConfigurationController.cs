using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Application.Contracts.rApp.Dto;
using Ericsson.Core.Models.Entities;
using Ericsson.Website.Plugins.RAppFiltersConfiguration.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.RAppFiltersConfiguration;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
[Route("[controller]")]
public class RAppFiltersConfigurationController : Controller
{
    private readonly IRAppService _rAppService;

    public RAppFiltersConfigurationController(IRAppService rAppService)
    {
        _rAppService = rAppService;
    }

    [Route("[action]")]
    public async Task<ActionResult> Index()
    {
        var filters = await _rAppService.GetAllRAppFiltersAsync();
        
        var model = new RAppFiltersConfigurationViewModel
        {
            Filters = new List<RAppFilter>()
        };
        
        if(filters != null && filters.Items != null)
        {
            foreach (var item in filters.Items)
            {
                model.Filters.Add(new RAppFilter
                {
                    Id = item.Id,
                    Name = item.Name,
                    DisplayName = item.DisplayName,
                    Order = item.Order
                });
            }
        }

        return View("~/Plugins/RAppFiltersConfiguration/Views/Index.cshtml", model);
    }
    
    [HttpPost]
    [Route("[action]")]
    public async Task<JsonResult> UpdateFilter(RAppFilter rAppFilter)
    {
        var requestDto = new UpdateRAppFilterDto
        {
            Id = rAppFilter.Id,
            DisplayName = rAppFilter.DisplayName,
            Order = rAppFilter.Order
        };
        
        var updatedItem = await _rAppService.UpdateRAppFilterAsync(requestDto);

        return Json(updatedItem);
    }
}