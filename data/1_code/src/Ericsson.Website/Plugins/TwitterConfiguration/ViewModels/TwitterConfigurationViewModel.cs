using System;
using System.Collections.Generic;
using Ericsson.Core.Models.Dds.SocialMedia;

namespace Ericsson.Website.Plugins.TwitterConfiguration.ViewModels
{
    public class TwitterConfigurationViewModel
    {
        public TwitterConfigurationViewModel()
        {
            CacheTimeout = 600;
        }

        /// <summary>
        /// All twitter account configurations.
        /// </summary>
        public List<TwitterConfig> Configs { get; set; }

        public Guid SelectedItemId { get; set; }

        public string ScreenName { get; set; }

        public string ConsumerKey { get; set; }

        public string ConsumerSecret { get; set; }

        public string AccessToken { get; set; }
        
        public string AccessTokenSecret { get; set; }

        public int CacheTimeout { get; set; }
    }
}