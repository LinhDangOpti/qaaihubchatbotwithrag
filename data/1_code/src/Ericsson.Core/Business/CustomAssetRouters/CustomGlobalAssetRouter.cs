using System.Collections.Generic;
using System.Linq;
using EPiServer.Core.Routing.Pipeline;
using Ericsson.Configuration;

namespace Ericsson.Core.Business.CustomAssetRouters
{
    /// <summary>
    /// Register global asset root to Episerver Routing
    /// </summary>
    public class CustomGlobalAssetRouter : IContentRouteRegister
    {
        private readonly List<string> _staticSegments;

        public CustomGlobalAssetRouter(AssetsConfiguration config)
        {
            var segments = config.GlobalAssetsPath;
            _staticSegments = segments.Split('/').ToList();
        }
        //Global asset path begin with "assets/global"
        public ContentRouteDefinition ContentRouteDefintion => new()
        {
            Name = "GlobalAssetRoute",
            RouteRootResolver = site => site.GlobalAssetsRoot,
            StaticSegments = _staticSegments,
            SupportMultiLanguage = false
        };


    }
}
