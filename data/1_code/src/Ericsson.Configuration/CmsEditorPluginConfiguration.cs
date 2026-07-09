using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Ericsson.Configuration
{
    public sealed class CmsEditorPluginConfiguration
    {
        private const string _sectionName = "CmsEditorPlugin";

        public CmsEditorPluginConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public Dictionary<string, CmsEditorPluginConfig> PluginConfigs { get; set; } = new Dictionary<string, CmsEditorPluginConfig>();
    }
}