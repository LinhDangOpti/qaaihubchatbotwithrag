using EPiServer.Framework.Web.Resources;
using System.Collections.Generic;

namespace Ericsson.Website.Initialization
{
    /// <summary>This custom client resource provider is used to return an inline string on Episerver Find client script to bypass Find's statistic tracking (we're not using Find statistics).</summary>
    [ClientResourceProvider]
    public class ClientResourceProvider : IClientResourceProvider
    {
        public IEnumerable<ClientResource> GetClientResources()
        {
            return new[]
            {
                new ClientResource
                {
                    Name = "epi.find.trackingScript",
                    InlineContent = "FindApi=false;",
                    ResourceType = ClientResourceType.Script
                }
            };
        }
    }
}