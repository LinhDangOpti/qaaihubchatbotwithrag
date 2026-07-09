using EPiServer.Shell.Navigation;
using Ericsson.Core.Helpers;
using System.Collections.Generic;

namespace Ericsson.Website.CdnSwitchers
{
    [MenuProvider]
    public class CdnManagerMenuProvider : IMenuProvider
    {
        public IEnumerable<MenuItem> GetMenuItems()
        {
            return new List<MenuItem>()
            {
                new UrlMenuItem("CDN manager", "/global/cms/cdn-manager", "/HostnameMapping/Index")
                {
                    IsAvailable = context => context.User?.IsCmsAdmin() == true,
                    SortIndex = 800,
                },
                new UrlMenuItem("Cloudflare cache purger", "/global/cms/cdn-manager/cloudflare-cache-purger", "/CloudflareCachePurger/Index")
                {
                    IsAvailable = context => context.User?.IsCmsAdmin() == true,
                    SortIndex = 10,
                },
                new UrlMenuItem("Debug routes", "/global/cms/cdn-manager/eri-debug", "/EriDebug/Index")
                {
                    IsAvailable = context => context.User?.IsCmsAdmin() == true,
                    SortIndex = 20,
                },
                new UrlMenuItem("Hostname mapping", "/global/cms/cdn-manager/hostname-mapping", "/HostnameMapping/Index")
                {
                    IsAvailable = context => context.User?.IsCmsAdmin() == true,
                    SortIndex = 30,
                }
            };
        }
    }
}
