using System.Collections.Generic;
using System.Linq;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Dds.SocialMedia;
using Ericsson.Core.Services.Interfaces.Dds;

namespace Ericsson.Core.Models.Properties.SocialMediaSelectors
{
    public class TwitterSelectionFactory : ISelectionFactory
    {
        private readonly IBaseDdsService<TwitterConfig> _twitterConfigService = ServiceLocator.Current.GetInstance<IBaseDdsService<TwitterConfig>>();

        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var twitterAccounts = _twitterConfigService.ListAll();
            return twitterAccounts.Select(account => new SelectItem { Value = account.Id, Text = account.ScreenName }).AddDefaultSelectItem();
        }
    }

    public class YoutubeSelectionFactory : ISelectionFactory
    {
        private readonly IBaseDdsService<YoutubeConfig> _youtubeConfigService = ServiceLocator.Current.GetInstance<IBaseDdsService<YoutubeConfig>>();

        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var accounts = _youtubeConfigService.ListAll();
            return accounts.Select(account => new SelectItem { Value = account.Id, Text = account.DisplayName }).ToList();
        }
    }

    public class TwitterSelectionFactoryNew : ISelectionFactory
    {
        private readonly IBaseDdsService<TwitterConfig> _twitterConfigService = ServiceLocator.Current.GetInstance<IBaseDdsService<TwitterConfig>>();

        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var twitterAccounts = _twitterConfigService.ListAll();
            return twitterAccounts.Select(account => new SelectItem
            {
                Value = string.Concat(account.ScreenName, Global.PipeSeperator,
                account.ConsumerKey, Global.PipeSeperator,
                account.ConsumerSecret, Global.PipeSeperator,
                account.AccessToken, Global.PipeSeperator,
                account.AccessTokenSecret, Global.PipeSeperator,
                account.TwitterCacheTimeOutInSec),
                Text = account.ScreenName
            }).ToList();
        }
    }

}