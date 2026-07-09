using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Ericsson.Website.CmsEditorPlugins.CacheManagements
{
    /// <summary>
    /// Attribute use to authorize CMS users before using custom plugins
    /// </summary>
    internal class CmsEditorPluginAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public CmsEditorPluginCode PluginCode { get; set; }

        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            CmsEditorPluginAuthorizeService authorizeService = filterContext.HttpContext.RequestServices.GetRequiredService<CmsEditorPluginAuthorizeService>();
            if (!authorizeService.HasAccessToPlugin(PluginCode))
            {
                if (filterContext.HttpContext.User?.Identity?.IsAuthenticated != true && !filterContext.HttpContext.Request.IsXhrRequest())
                {
                    filterContext.Result = new ChallengeResult();
                }
                else
                {
                    filterContext.Result = new UnauthorizedResult();
                }
            }
        }
    }
}