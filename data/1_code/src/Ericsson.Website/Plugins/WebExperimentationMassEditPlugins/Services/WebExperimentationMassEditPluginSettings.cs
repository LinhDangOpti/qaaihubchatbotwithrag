#nullable enable
using System;
using System.Collections.Generic;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services
{
    public class WebExperimentationMassEditPluginSettings
    {
        public IEnumerable<string> PageIds { get; set; } = Array.Empty<string>();
        public string NotificationReceiverEmail { get; set; } = string.Empty;
        public bool ShouldEnable { get; set; }
    }
}