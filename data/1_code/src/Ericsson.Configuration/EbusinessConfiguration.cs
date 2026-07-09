using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration
{
    public class EbusinessConfiguration
    {
        private const string _sectionName = "Ebusiness";

        public EbusinessConfiguration(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        /// <summary>
        /// Gets Login link to eBusiness portal.
        /// </summary>
        /// <value>
        /// The visible link to eBusiness portal.
        /// </value>
        public string LoginUrl { get; set; }

        /// <summary>
        /// eBusinessPortal API Settings
        /// </summary>
        public string TokenUrl { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string CSRClientId { get; set; }
        public string CSRClientSecret { get; set; }
        public string NotificationsFeed { get; set; }
        public string CommnunitiesFeed { get; set; }
        public string FeaturedContentsFeed { get; set; }
        public string ApplicationListFeed { get; set; }
        public string AllApplicationListFeed { get; set; }
        public string AllApplications { get; set; }
        public string CustomerServiceRequestFeed { get; set; }
        public string UserProfile { get; set; }
        public string EcdUserProfile { get; set; }
        public string EcdUpdateCountryCompany { get; set; }
        public string EcdUpdateNopId { get; set; }
        public string ReadNotifications { get; set; }
        public string EncryptionKey { get; set; }
        public string ExtranetSitesDocInfo { get; set; }
        public string InsertChatbotLog { get; set; }
        public string GetAccountDetailsForNewIDMUserOnBoardEndpoint { get; set; }
        public string ReadCommunitiesFeed { get; set; }

        public string BuildAccountDetailsEndpoint(string encryptedSignum) => string.Format(UserProfile, encryptedSignum);
        public string BuildGetAccountDetailsForNewIDMUserOnBoardEndpoint(string encrypedSignum) => string.Format(GetAccountDetailsForNewIDMUserOnBoardEndpoint, encrypedSignum);
    }
}