using EPiServer.Web;
using System;

namespace Ericsson.Core.Services.Interfaces.Configuration
{
    public class StartPageNotFoundException : Exception
    {
        private readonly SiteDefinition site;

        public StartPageNotFoundException(SiteDefinition site)
        {
            this.site = site;
        }

        public override string Message => $"Could not find the StartPage of this site: {site?.Name}.";
    }
}
