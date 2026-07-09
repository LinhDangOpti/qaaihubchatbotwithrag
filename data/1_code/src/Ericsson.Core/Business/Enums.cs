#nullable disable

namespace Ericsson.Core.Business
{
    public enum ApiServices
    {
        //Ebusiness
        NotificationsFeed,
        CommunitiesFeed,
        FeaturedContentsFeed,
        ApplicationListFeed,
        AllApplicationListFeed,
        AllApplications,
        CustomerServiceRequestFeed,
        UserProfile,
        EcdUserProfile,
        UpdateEcdNopId,
        UpdateEcdCountryCompany,
        ReadNotifications,
        ReadCommunitiesFeed,
        ExtranetSitesDocInfo,
        InsertChatbotLog,
        UserProfileFromIdm,
        
        //portfolio
        PcatStructureApi,
        PcatDetailApi,
        EriDocDocumentDetailApi,
        EriDocDocumentDownloadApi,
        EriDocDocumentDetailByDocNoApi,
        EridocDocumentDownloadByDocNoApi,

        //marketplace
        MarketplacePartnerListApi,
        MarketplaceProductListApi,
        MarketplaceCategoryListApi,
        MarketplaceSendRequestQuoteApi,
        
        //GST
        GstSearchApi,
        GstAutocompleteApi,
        GstClickTrackingApi,
    }

    public enum ImageType
    {
        Png,
        Jpg,
        Bmp,
        Tif,
        Gif,
        Svg,
        Eps
    }

    public enum MarketplaceFeatureDisplayOption
    {
        Block,
        Inline
    }

    public enum CachedContentType
    {
        Tags,
        Hosts,
        Prefixes
    }

    public enum SocialType
    {
        Facebook,
        Twitter,
        LinkedIn
    }

    namespace RecentlyChangedContent
    {
        /// <summary>
        /// Content device type
        /// </summary>
        public enum ContentDeviceType
        {
            /// <summary>
            /// Content Event that be trigger by client side
            /// </summary>
            Client = 10,
            /// <summary>
            /// Content event that be triggered by Server side (usually job)
            /// </summary>
            System = 100,
            /// <summary>
            /// Content event that be triggered by others
            /// </summary>
            Other = 1000
        }

        /// <summary>
        /// Content event type
        /// </summary>
        public enum ContentEventType
        {
            /// <summary>
            /// Cms Saved Content event 
            /// </summary>
            Saved = 10,
            /// <summary>
            /// Cms Published content event
            /// </summary>
            Published = 100
        }

        public enum ContentType
        {
            Block,
            Page
        }
    }

    public enum RelatedContentSource
    {
        BrightEdge,
        WordCloud
    }
    
    public enum SitemapType
    {
        Marketplace,
        External,
        Internal,
        News
    }

    public enum ReplaceLinkType
    {
        Internal = 0,
        External = 1
    }
}
