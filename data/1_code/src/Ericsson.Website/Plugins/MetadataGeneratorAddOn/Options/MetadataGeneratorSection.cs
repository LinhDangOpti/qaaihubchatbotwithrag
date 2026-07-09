using Microsoft.Extensions.Configuration;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Options
{
    public class MetadataGeneratorSection
    {
        private const string SectionName = "MetadataGenerator";

        public MetadataGeneratorSection(IConfiguration configuration)
        {
            configuration.GetSection(SectionName).Bind(this);
        }
        public bool ForceRemoveOldData { get; set; }
    }
}
