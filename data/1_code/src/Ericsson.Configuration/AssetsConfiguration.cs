using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    /// <summary>
    /// Assets Settings
    /// </summary>
    public class AssetsConfiguration
    {
        private const string SectionName = "Assets";

        public AssetsConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(SectionName).Bind(this);
        }

        public string GlobalAssetsPath
        {
            get; set;
        }
        public string SiteAssetsPath
        {
            get; set;
        }
        public string ContentAssetsPath
        {
            get; set;
        }
     
    }
}
