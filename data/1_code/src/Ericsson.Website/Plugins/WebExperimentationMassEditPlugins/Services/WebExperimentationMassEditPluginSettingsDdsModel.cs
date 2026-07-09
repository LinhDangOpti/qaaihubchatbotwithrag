#nullable enable
using EPiServer.Data.Dynamic;
using Ericsson.Core.Models.Dds;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services
{
    /// <summary>
    /// Stores settings of WebExperimentationMassEditPlugin.
    /// </summary>
    [EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class WebExperimentationMassEditPluginSettingsDdsModel : BaseDynamicDataModel
    {
        /// <summary>
        /// A string contains page ids that are separated by '|'. E.g: "5|10|15".
        /// </summary>
        public string PageIds { get; set; } = string.Empty;

        /// <summary>
        /// The job related notifications will be sent to this email.
        /// </summary>
        public string NotificationReceiverEmail { get; set; } = string.Empty;
        public bool ShouldEnable { get; set; }
    }
}
