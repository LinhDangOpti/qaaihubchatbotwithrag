namespace Ericsson.Core.Services.Interfaces.FacebookFeedServices
{
    public class FacebookGetPostsInput
    {
        public string AccountName { get; set; }
        public string PageId { get; set; }
        public string AccessToken { get; set; }
        public double CacheTimeOutInSec { get; set; }
    }
}