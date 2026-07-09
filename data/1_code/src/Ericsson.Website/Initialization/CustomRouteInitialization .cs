using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;

namespace Ericsson.Website.Initialization
{
    [InitializableModule]
    public class CustomRouteInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            // remove trailing slash for generated URLs
            var routingOptions = ServiceLocator.Current.GetInstance<RoutingOptions>();
            routingOptions.UseTrailingSlash = false;
        }

        public void Uninitialize(InitializationEngine context)
        {
        }
    }
}