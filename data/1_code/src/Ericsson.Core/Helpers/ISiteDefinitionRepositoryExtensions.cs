#nullable enable
using EPiServer.Web;
using Ericsson.Core.Exceptions;
using System;
using System.Linq;

namespace Ericsson.Core.Helpers
{
    public static class ISiteDefinitionRepositoryExtensions
    {
        public const string GLOBAL_SITE_NAME = "Global";

        public static SiteDefinition GetGlobalSiteDefinition(this ISiteDefinitionRepository siteDefinitionRepository)
        {
            SiteDefinition? globalSiteDefinition = siteDefinitionRepository.List().FirstOrDefault(x => x.Name.Equals(GLOBAL_SITE_NAME, StringComparison.OrdinalIgnoreCase));
            return globalSiteDefinition ?? throw new NotFoundException($"Unable to find '{GLOBAL_SITE_NAME}' site.");
        }
    }
}
