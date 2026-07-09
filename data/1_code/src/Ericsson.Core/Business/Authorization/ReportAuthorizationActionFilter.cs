using System.IO;
using EPiServer.Cms.Shell.UI.Controllers.Internal;
using EPiServer.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using EPiServer.ServiceLocation;
using Ericsson.Core.Injection.Shell;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Business.Authorization;

/// <summary>
/// This action filter will work as authorization filter for Custom Report view 
/// </summary>
public class ReportAuthorizationActionFilter : IActionFilter
{
    private readonly IWebHostEnvironment _environment;

    public ReportAuthorizationActionFilter()
    {
        _environment = ServiceLocator.Current.GetService<IWebHostEnvironment>();
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.Controller is ReportsController)
        {
            if (PrincipalInfo.CurrentPrincipal.IsInRole(Global.CmsRole.Administrators) ||
                PrincipalInfo.CurrentPrincipal.IsInRole(Global.CmsRole.HubWeb)) return;

            context.Result = new PhysicalFileResult(Path.Combine(_environment.WebRootPath, "Static/html/401.html"),
                @"text/html");
            context.HttpContext.Response.StatusCode = (int) HttpStatusCode.Unauthorized;
            return;
        }

        CustomDefaultDataExporter.SetIsSingleCopyMode(context);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}