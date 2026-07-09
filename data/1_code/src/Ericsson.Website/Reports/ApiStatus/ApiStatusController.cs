using System.Threading.Tasks;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Website.Reports.ApiStatus.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Reports.ApiStatus;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
[Route("[controller]/[action]")]
public class ApiStatusController : Controller
{
    private readonly IEricssonApiStatusLogRepository _apiStatusLogRepository;

    public ApiStatusController(
        IEricssonApiStatusLogRepository apiStatusLogRepository)
    {
        _apiStatusLogRepository = apiStatusLogRepository;
    }

    public async Task<IActionResult> Index()
    {
        var logs = await _apiStatusLogRepository.GetAllAsync();
        
        var viewModel = new ApiStatusIndexViewModel
        {
            Logs = logs,
        };
        
        return View("~/Reports/ApiStatus/Views/Index.cshtml", viewModel);
    }
}