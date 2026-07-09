using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Http;
using System.Security.Principal;

namespace Ericsson.Website.CmsEditorPlugins
{
    public class CmsEditorPluginAuthorizeService
    {
        private readonly HttpContext _httpContext;
        private readonly CmsEditorPluginConfiguration _editorPluginConfig;

        public CmsEditorPluginAuthorizeService(
            IHttpContextAccessor httpContextAccessor,
            CmsEditorPluginConfiguration editorPluginConfig)
        {
            _httpContext = httpContextAccessor.HttpContext;
            this._editorPluginConfig = editorPluginConfig;
        }

        public bool HasAccessToPlugin(CmsEditorPluginCode pluginCode)
        {
            if (_httpContext?.User == null)
            {
                return false;
            }

            IPrincipal principal = _httpContext.User;
            CmsEditorPluginConfig pluginConfig = _editorPluginConfig.PluginConfigs[pluginCode.ToString()];
            return principal.IsCmsAdmin() || principal.IsInAnyRoles(pluginConfig.AllowedRoles);
        }
    }
}
