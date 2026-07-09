using System.Linq;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Components;

public class MarketoHiddenFormViewComponent : ViewComponent
{
    private readonly ISettingRepository _settingRepository;
    
    public MarketoHiddenFormViewComponent(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }
    
    public IViewComponentResult Invoke()
    {
        var settingPage = _settingRepository.SiteSettings;

        var hasAccess = HttpContext.User.Identity.HasEBizAccess();
        var hasMarketoForm = settingPage.MarketoSettings?.Any() == true;
        var hasHiddenMarketoForm = !string.IsNullOrEmpty(settingPage.HiddenMarketoFormId);
        var hasSubmittedForm = HttpContext.Session.GetHasSubmittedHiddenEmailForm();
        
        if(hasAccess && hasMarketoForm && hasHiddenMarketoForm && !hasSubmittedForm)
        {
            return View();
        }
        
        return Content(string.Empty);
    }
}