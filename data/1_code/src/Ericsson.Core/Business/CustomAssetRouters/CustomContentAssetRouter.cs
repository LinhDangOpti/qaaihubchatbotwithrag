using System.Collections.Generic;
using System.Linq;
using EPiServer.Core.Routing.Pipeline;
using Ericsson.Configuration;

namespace Ericsson.Core.Business.CustomAssetRouters
{
    /// <summary>
    /// Register custom content root to Episerver Routing
    /// </summary>
    public class CustomContentAssetRouter : IContentRouteRegister
    {
        private readonly List<string> _staticSegments;

        public CustomContentAssetRouter(AssetsConfiguration config)
        {
            var segments = config.ContentAssetsPath;
            _staticSegments = segments.Split('/').ToList();
        }
        //Content asset path begin with "assets/content"
        public ContentRouteDefinition ContentRouteDefintion => new()
        {
            Name = "ContentAssetRoute",
            RouteRootResolver = site => site.ContentAssetsRoot,
            StaticSegments = _staticSegments,
            SupportMultiLanguage = false
        };
    }
}
