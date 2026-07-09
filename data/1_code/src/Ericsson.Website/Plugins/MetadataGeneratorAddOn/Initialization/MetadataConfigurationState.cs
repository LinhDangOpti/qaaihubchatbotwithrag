using EPiServer.Core;
using EPiServer.ServiceLocation;
using System.Collections.Generic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization
{
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Scoped)]
    internal class MetadataConfigurationState
    {
        public MetadataConfigurationState()
        {
            ExposeListItem = new List<ContentReference>();
        }

        public IList<ContentReference> ExposeListItem { get; set; }
        public bool IsOnMetadataMode { get; set; }
    }
}
