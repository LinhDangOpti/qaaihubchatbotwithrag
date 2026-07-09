using System;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Website.Reports.LastLoggedInUsers.Models.Apis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Reports.FormLog;

[Authorize(Roles = "Administrators")]
[Route("[controller]/[action]")]
public class FormLogReportController : Controller
{
    private readonly IEricssonLogRepository _ericssonLogRepository;

    public FormLogReportController(IEricssonLogRepository ericssonLogRepository)
    {
        _ericssonLogRepository = ericssonLogRepository;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _ericssonLogRepository.GetAllAsync();
        
        return View("~/Reports/FormLog/Views/Index.cshtml", data);
    }

    [HttpPost]
    public Task<IActionResult> Remove([FromBody] long[] ids)
    {
        if (ids?.Any() != true)
        {
            return Task.FromResult<IActionResult>(Ok(BaseApiResponse<object>.Error("Invalid log ids, can't be empty or null"))); 
        }

        var result = _ericssonLogRepository.DeleteList(ids);

        return Task.FromResult<IActionResult>(Ok(BaseApiResponse<object>.Success(result)));
    }
}