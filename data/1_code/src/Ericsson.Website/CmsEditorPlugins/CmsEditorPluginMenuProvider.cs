using EPiServer.Shell.Navigation;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.CmsEditorPlugins
{
    [MenuProvider]
    public class CmsEditorPluginMenuProvider : IMenuProvider
    {
        public IEnumerable<MenuItem> GetMenuItems()
        {
            List<MenuItem> pluginMenuItems = new()
            {
                new UrlMenuItem("Page cache purger", "/global/cms/editor-plugins/cache-management", "/editor-plugins/cache-management/Index")
                {
                    IsAvailable = context =>  {
                        var authorizeService = context.RequestServices.GetRequiredService<CmsEditorPluginAuthorizeService>();
                        return authorizeService.HasAccessToPlugin(CmsEditorPluginCode.CacheManagement);
                    },
                    SortIndex = 10,
                },
            };

            // show root menu only if current user has access to at least one plugin
            UrlMenuItem rootMenuItem = new("Editor Plugins", "/global/cms/editor-plugins", "/editor-plugins/cache-management/Index")
            {
                IsAvailable = context => pluginMenuItems.Any(item => item.IsAvailable.Invoke(context)),
                SortIndex = 900,
            };

            return pluginMenuItems.Prepend(rootMenuItem);
        }
    }
}
