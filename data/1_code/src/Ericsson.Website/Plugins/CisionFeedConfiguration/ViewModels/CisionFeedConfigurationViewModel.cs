using System;
using System.Collections.Generic;
using Ericsson.Core.Models.Dds.Cision;

namespace Ericsson.Website.Plugins.CisionFeedConfiguration.ViewModels
{
    /// <summary>
    /// View model for cision feed config admin plugin
    /// </summary>
    public class CisionFeedConfigurationViewModel
    {
        /// <summary>
        /// All cision feed configurations.
        /// </summary>
        public List<CisionFeedConfig> Configs { get; set; }

        public Guid SelectedItemId { get; set; }

        public string Language { get; set; }

        public string FeedUrl { get; set; }

        public int SiteSettingPageId { get; set; }
    }
}