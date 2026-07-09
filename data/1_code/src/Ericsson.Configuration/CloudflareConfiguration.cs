using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Ericsson.Configuration
{
    public sealed class CloudflareConfiguration
    {
        private const string _sectionName = "Cloudflare";

        public CloudflareConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public bool PurgeEnabled { get; set; }

        /// <summary>
        /// { hostname, zone_id }
        /// </summary>
        public Dictionary<string, string> Zones { get; set; }
        public string Token { get; set; }
    }
}