using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    public class GraphConfiguration
    {
        private const string _sectionName = "Graph";

        public GraphConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        /// <summary>
        /// Azure Graph API settings
        /// </summary>
        public string ClientId
        {
            get; set;
        }
        public string ClientSecret
        {
            get; set;
        }
        public string TenantId
        {
            get; set;
        }
        public string Scope
        {
            get; set;
        }
        public string AvaamoScope
        {
            get; set;
        }
        public string MicrosoftDefaultScope
        {
            get; set;
        }
    }
}
