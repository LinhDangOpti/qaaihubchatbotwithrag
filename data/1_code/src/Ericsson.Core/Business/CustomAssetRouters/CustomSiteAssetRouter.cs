using System.Collections.Generic;
using System.Linq;
using EPiServer.Core.Routing.Pipeline;
using Ericsson.Configuration;

namespace Ericsson.Core.Business.CustomAssetRouters
{
    /// <summary>
    /// Register custom site asset root to Episerver Routing
    /// </summary>
    public class CustomSiteAssetRouter : IContentRouteRegister
    {
        private readonly List<string> _staticSegments;

        public CustomSiteAssetRouter(AssetsConfiguration config)
        {
            var segments = config.SiteAssetsPath;
            _staticSegments = segments.Split('/').ToList();
        }
        //Site asset path begin with "assets/local"
        public ContentRouteDefinition ContentRouteDefintion => new()
        {
            Name = "SiteAssetRoute",
            RouteRootResolver = site => site.SiteAssetsRoot,
            StaticSegments = _staticSegments,
            SupportMultiLanguage = false
        };
    }
}
