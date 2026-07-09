using EPiServer.Data.Dynamic;

namespace Ericsson.Core.Models.Dds.SocialMedia
{
    [EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class TwitterConfig : BaseSocialMediaConfig
    {
        public string ScreenName { get; set; }

        public string ConsumerKey { get; set; }

        public string ConsumerSecret { get; set; }

        public string AccessToken { get; set; }

        public string AccessTokenSecret { get; set; }

        private string _twitterCacheTimeoutInSec;

        public string TwitterCacheTimeOutInSec
        {
            get { return string.IsNullOrWhiteSpace(_twitterCacheTimeoutInSec) ? "600" : _twitterCacheTimeoutInSec; }
            set { _twitterCacheTimeoutInSec = value; }
        }

    }
}
