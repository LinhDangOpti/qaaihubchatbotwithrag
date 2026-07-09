using System;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace Ericsson.Core
{
    public partial class Global
    {
        public const string CompanyName = "Ericsson";
        public const string RequestDevice = "request-device";
        public const string RequestHeaderCallerKey = "request-header-caller-key";
        public const string EricssonDefaultAgent = "Ericsson-ServerSide-Request";
        public static readonly string LoginPath = "/util/login.aspx";
        public static readonly string AppRelativeLoginPath = $"~{LoginPath}";

        /// <summary>
        /// Virtual path to folder with static graphics, such as "~/Static/gfx/"
        /// </summary>
        public const string StaticGraphicsFolderPath = "~/static/gfx/";
        public const string TextWithImagePath = StaticGraphicsFolderPath + "text-with-image.png";
        public const string PodcastHeaderBackgroundImagePath = "/Static/img/podcast-header-desktop.jpg";

        /// <summary>
        /// The blank image MOST used in ResponsiveImage markup rendering
        /// </summary>
        public const string BlankImagePath = "/static/gfx/blank.png";

        public const string OpenGraphImagePath = "/static/gfx/eric_logo.jpg";

        /// <summary>
        /// The author fallback image path if author image is not specified
        /// </summary>
        public const string AuthorFallbackImagePath = "/static/gfx/avatar.svg";

        /// <summary>
        /// Default role for external reviewers
        /// </summary>
        public const string ExternalReviewsRole = "ExternalReviewers";
        private const string WebEditorsRole = "WebEditors";

        /// <summary>
        /// Default roles for CMS admins
        /// </summary>
        public static string[] CmsAdmins = CmsRole.AuthorizedAdmin.Split(',');

        /// <summary>
        /// Default roles for CMS users
        /// </summary>
        public static string[] CmsUsers = CmsAdmins
            .Concat(new[]
            {
                CmsRole.WebEditors,
                CmsRole.CmsEditors,
            })
            .ToArray();

        /// <summary>
        /// Default roles for Hub_web
        /// </summary>
        public static string[] CmsHubWeb = {
            CmsRole.HubWeb
        };

        /// <summary>
        /// https://mediabank.ericsson.net/portfolio/main/131183_e8bdb80240479a8ff6aae1947502b726.jpg change "source_asset" to "main"
        /// </summary>
        public const string Main = "/main/";

        /// <summary>
        /// https://mediabank.ericsson.net/portfolio/source_asset/131183_e8bdb80240479a8ff6aae1947502b726.jpg determined "source_asset" and change to "main"
        /// </summary>
        public const string SourceAsset = "/source_asset/";

        /// <summary>
        /// Bright Edge data key in ViewData
        /// </summary>
        public const string BrightEdgeViewData = "ixf_sdk_client";

        public const string CaptchaVerifyEndpoint = "https://challenges.cloudflare.com/turnstile/v0/siteverify";
        public const string CaptchaEndpoint = "https://challenges.cloudflare.com/turnstile/v0/api.js";

        public const string ProductCatalogImportJobName = "Product catalog import - customized";
        public const string RemoveBlockJobName = "Remove old blocks without references - customized";
        public const string ProdSitemapLink = "https://www.ericsson.com/sitemap.xml";
        public const string ProdNewsSitemapLink = "https://www.ericsson.com/news-sitemap.xml";
        public const string EwstestSitemapLink = "https://ewstest.ericsson.com/sitemap.xml";
        public const string DownloadEventCalendarUrl = "/event/download-to-calendar";
        public const string EwstestNewsSitemapLink = "https://ewstest.ericsson.com/news-sitemap.xml";

        /// <summary>
        /// HorizontalJustifyContentSelectionFactory
        /// </summary>
        public const string JustifyLeft = "justify-content-start";
        public const string JustifyCenter = "justify-content-center";
        public const string JustifyRight = "justify-content-end";

        public const string GlobalHttpClientName = "EricssonGlobalHttpClient";
        
        public const string EpiFormSelectElementChoicePlaceholderSuffix = " || Choice";
        
        public const string AnniversaryFallbackLogotypePath = "/Static/img/a150-logotype.gif";
        public const string AnniversaryFallbackBackgroundPath = "/Static/img/a150-logotype.png";
        
        /// <summary>
        /// Group names for properties and tabs
        /// </summary>
        [GroupDefinitions]
        public static class TabGroupNames
        {
            [Display(Name = "Content", Order = 1)]
            public const string Content = SystemTabNames.Content;

            [Display(Name = "Analytics", Order = 2)]
            public const string Analytics = "Analytics";

            [Display(Name = "Hero section", Order = 3)]
            public const string HeroSection = "Hero section";

            [Display(Name = "Configuration", Order = 3)]
            public const string Configuration = "Configuration";

            [Display(Name = "Cross-site content copy", Order = 4)]
            public const string GlobalCopyContentSetting = "Cross-site content copy";

            // NOTE: Tags tab should always before Metadata
            [Display(Name = "Tags", Order = 4)]
            public const string Tags = "Tags";

            [Display(Name = "Metadata", Order = 5)]
            public const string Metadata = "Metadata";

            [Display(Name = "Layout", Order = 6)]
            public const string Layout = "Layout";

            [Display(Order = 7)]
            public const string ImportData = "Import data";

            [Display(Order = 8)]
            public const string Extranet = "Extranet";

            [Display(Order = 9)]
            public const string Footer = "Footer";

            [Display(Name = "Marketplace", Order = 11)]
            [RequiredAccess(EPiServer.Security.AccessLevel.Administer)]
            public const string Marketplace = "Marketplace";

            [Display(Name = "Filter section", Order = 20)]
            public const string FilterSection = "Filter section";

            [Display(Name = "Reports and root folders", Order = 22)]
            public const string RootFolders = "Reports and root folders";

            [Display(Name = "Settings", Order = 100)]
            public const string Settings = SystemTabNames.Settings;

            [Display(Name = "Styles", Order = 25)]
            public const string StyleSetting = "Styles";
            
            [Display(Name = "Schedule jobs settings", Order = 26)]
            public const string ScheduleJobsSettings = "Schedule Jobs Settings";
            
            [Display(Name = "Translation Settings", Order = 27)]
            public const string TranslationSettings = "Translation Settings";
            
            [Display(Name = "Page recommendation settings", Order = 30)]
            public const string PageRecommendationSettings = "Page Recommendation Settings";
        }

        /// <summary>
        /// Group names for content types
        /// </summary>
        [GroupDefinitions]
        public static class TypeGroupNames
        {

            [Display(Name = "Default", Order = 1)]
            public const string Default = "Default";

            [Display(Name = "Content", Order = 2)]
            public const string Content = "Content";

            [Display(Name = "Events", Order = 3)]
            public const string Events = "Events";

            [Display(Name = "Teasers", Order = 4)]
            public const string Teasers = "Teasers";

            [Display(Name = "Listing", Order = 5)]
            public const string Listing = "Lists and feeds";

            [Display(Name = "Heros", Order = 6)]
            public const string Heros = "Heros";

            [Display(Name = "News & PressReleases", Order = 7)]
            public const string News = "News & Press Releases";

            [Display(Name = "Product Catalog", Order = 8)]
            public const string ProductCatalog = "Product Catalog";

            [Display(Name = "System", Order = 9)]
            public const string System = "System";

            [Display(Name = "Specialized", Order = 10)]
            public const string Specialized = "Specialized";

            [Display(Name = "Blog", Order = 11)]
            public const string Blog = "Blog";

            [Display(Name = "Navigation", Order = 12)]
            public const string Navigation = "Navigation";

            [Display(Name = "eBusiness Portal", Order = 13)]
            public const string BusinessPortal = "eBusiness Portal";
            
            [Display(Name = "MWC", Order = 14)]
            public const string MWC = "MWC";
        }

        /// <summary>
        /// The ImageType names corresponding to the <responsiveImages></responsiveImages> node in the web.config
        /// </summary>
        public static class ResponsiveImageTypes
        {
            public const string Wide25 = "image-wide-25";
            public const string Wide33 = "image-wide-33";
            public const string Wide50 = "image-wide-50";
            public const string Wide66 = "image-wide-66";
            public const string Wide100 = "image-wide-100";

            public const string ListPage = "image-list-page";
            public const string AutomatedHighlightBlock = "automated-highlight-block";
            public const string HeroLarge = "hero-large";
            public const string Contributor = "contributor-image";
            public const string BigHero = "big-hero";
            public const string Fixed88 = "fixed-88";
            public const string TileTeaser = "tile-teaser-image";
            public const string Badge = "badge-image";
            public const string CompanyLogoListPage = "company-logo-list-page";
        }

        public static class HttpContextKey
        {
            public const string ImageType = "ImageType";
        }

        public static class ResponsiveImage
        {
            public static readonly string[] ResizableImageExtensions = { "jpg", "jpe", "jpeg", "bmp", "ico", "png", "webp" };
            public static readonly string SvgPlaceHolder = "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {0} {1}'%3E%3C/svg%3E";
        }

        public static class RobotConfiguration
        {
            public const string IndexFollow = "index,follow";
            public const string NoindexNofollow = "noindex,nofollow";
            public const string IndexNofollow = "index,nofollow";
            public const string NoindexFollow = "noindex,follow";
        }

        public static class ShowOnSitemap
        {
            public const string Show = "Show";
            public const string Hide = "Hide";
        }

        public class WebApiConstants
        {
            public static char IdSeparator = ',';
            public static string TagJoin = ", ";
            public static string BlogRssCopyRight = "Ericsson";
            public static string PodcastRssCopyRight = "Copyright Telefonaktiebolaget LM Ericsson";
            public static string PodcastRssCategory = "Technology";
            public static string PodcastRssExplicitNo = "false";
            public static string PodcastTypeVideo = "video/mp4";
            public static string PodcastTypeAudio = "audio/mpeg";
            public static string PodcastVideoUrl = "https://cdnapisec.kaltura.com/p/{0}/sp/{0}00/playManifest/entryId/{1}/format/url/protocol/https/name/video.mp4";
            public static string PodcastRssAuthor = "Telefonaktiebolaget LM Ericsson";
            public static string UpdateNopIdCookieName = "UpdatedNopId";
        }

        /// <summary>
        /// Html heading size constant (h1 -> h6)
        /// </summary>
        public static class HeadingSize
        {
            public const string H1 = "h1";
            public const string H2 = "h2";
            public const string H3 = "h3";
            public const string H4 = "h4";
        }

        public static class FontSizeByClass
        {
            public static Tuple<string, string> Font40Px = new ("40px", "ft-fz-4");
            public static Tuple<string, string> Font52Px = new ("52px", "ft-fz-3");
            public static Tuple<string, string> Font88Px = new ("88px", "ft-fz-1");
        }

        public static class Columns
        {
            public static string ThreeColumns = "";
            public static string TwoColumns = "has-two-columns";
        }

        /// <summary>
        /// Collection of various date time format strings used in the site.
        /// </summary>
        public static class DateTimeFormats
        {
            public const string DateFilterFormat = "yyyy-MM-dd";
            public const string DateOnlyFormat = "MMM dd, yyyy";
            public const string DateTimeFormat = "MMM dd, yyyy HH:mm";
            public const string TimeOnlyFormat = "HH:mm";
            public const string DateTimeWithGMT = "MMM dd, yyyy HH:mm ('GMT' zzz)";
            public const string EventEditModeDateTimeFormat = "MM/dd/yyyy hh:mm tt";
            public const string MetaDataDateTimeFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'sszzz";
            public const string RssFeed = "R";
            public const string Iso8601DateTimeFormat = "yyyy-MM-ddTHH:mm:ssZ";
        }

        /// <summary>
        /// Collection of various page size settings for listing pages.
        /// </summary>
        public static class PageSizes
        {
            public const int GeneralPageSize = 12;
            public const int NewsListingPageSize = 9;
            public const int BlogListingPageSize = 12;
            public const int TagPageSize = 12;
            public const int GenericListingPageSize = 12;
            public const int GenericMarketplaceProductPageSize = 12;
        }

        public static class Sitemaps
        {
            public const string Show = "Show";
            public const string Hide = "Hide";
            public const string Enable = "Enable";
            public const string Disable = "Disable";
        }

        public static class PressReleaseTypes
        {
            public const string RegulatoryRelease = "Regulatory release";
            public const string GeneralPressRelease = "General press release";
        }

        /// <summary>
        /// The menu maximum level (on both side menu & mega menu)
        /// </summary>
        public const int MenuMaxLevel = 2;

        // RSS feed keys
        public const string PipeSeperator = "|";
        public const string CommaSeperator = ",";
        public const string UrlRegexPattern = @"((www\.|(http|https|ftp|news|file)+\:\/\/)([a-zA-Z0-9\~\!\@\#\$\%\^\&amp;\*\(\)_\-\=\+\\\/\?\.\:\;\'\,]*)?)";
        public const string ImageRegExPattern = @"([^\s]+(\.(?i)(jpg|png|gif|bmp))$)";
        public const string EmailRegexPattern = @"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";
        public const int TwitterMaxRangeItems = 10;
        public const int FacebookMaxRangeItems = 10;
        public const int LinkedinMaxRangeItems = 10;
        public const string Ellipsis = "...";

        /// <summary>
        /// The market cookie name used in globalization feature
        /// </summary>
        public const string MarketCookieName = "UserMarket";

        /// <summary>
        /// The site master language (used to determine which language version should be used as default)
        /// </summary>
        public const string SiteMasterLanguage = "en";


        public const int DefaultLocationId = -1;
        /// <summary>
        /// List of query string parameters allowed on listing pages. This struct is important to ensure canonical url doesn't contain query strings that are not allowed.
        /// </summary>
        public struct ListingQueryStrings
        {
            public const string DisableLocationDetect = "disableLocationDetect";

            public const string Locations = "locations";

            public const string Types = "types";

            public const string Page = "page";

            public const string Query = "query";

            public const string Cats = "cats";

            public const string Topics = "topics";

            public const string Authors = "authors";

            public const string Locs = "locs";

            public const string FromDate = "fromDate";

            public const string ToDate = "toDate";

            public const string PageNum = "pageNum";

            public const string TypeFilters = "typeFilters";

            public const string Channel = "channel";

            public const string FeatureFilters = "features";

            public const string Match = "match";

            public const string Sorting = "sorting";

            public const string ReturnUrl = "returnUrl";

            public const string Category = "category";
        }

        public static class FileIndexSetting
        {
            public static readonly string[] IndexableExtensions = new[] { ".pdf", ".gif", ".png", ".svg", ".doc", ".docx" };
            public const int MaxSearchFileCount = 200;
        }
        public static class ExcelFileExtension
        {
            public static readonly string[] ExcelExtensions = { ".xls", ".xlsx" };
        }


        public static class HttpClientNames
        {
            public static string EBiz = "eBusinessPortal_HttpClientHelper";
            public static string EriDoc = "EriDoc_HttpClientHelper";
            public static string Pcat = "IAM_HttpClientHelper";
            public static string Csr = "CSR_HttpClientHelper";
            public static string Marketplace = "Marketplace_HttpClientHelper";
        }

        public class EdgeCacheTags
        {
            public const string MarketsApi = "Dotcom-MarketsApi";
            public const string HeaderApi = "Dotcom-HeaderApi";
            public const string FooterApi = "Dotcom-FooterApi";
            public const string GenericContentsApi = "Dotcom-GenericContentsApi";
            public const string RelatedContentsApi = "Dotcom-RelatedContentsApi";
            public const string BlogPostsApi = "Dotcom-BlogPostsApi";
            public const string GenericSearchBlocksApi = "Dotcom-GenericSearchBlocksApi";
            public const string RelatedBlogPostsApi = "Dotcom-RelatedBlogPostsApi";
            public const string AuthorRelatedContentsApi = "Dotcom-AuthorRelatedContentsApi";
            public const string ListablePagesApi = "Dotcom-ListablePagesApi";
            public const string NewsPagesApi = "Dotcom-NewsPagesApi";
            public const string RelatedTagContentsApi = "Dotcom-RelatedTagContentsApi";
            public const string LatestEventsApi = "Dotcom-LatestEventsApi";
            public const string RelatedPodcastApi = "Dotcom-RelatedPodcastApi";
            public const string CategoriesApi = "Dotcom-CategoriesApi";
        }

        public class Principals
        {
            /// <summary>
            /// The service account (Some schedule jobs will run under this principal).
            /// </summary>
            public const string ServiceAccount = "Service Account";
        }

        /// <summary>
        /// Theme constant
        /// </summary>
        public static class Theme
        {
            public const string Blue = "blue-bg";
            public const string Grey = "gray-bg";
            public const string Yellow = "yellow-bg";
            public const string Purple = "purple-bg";
            public const string White = "white-bg";
            public const string DarkGray = "bg-black";
            public const string LightGrey = "light-grey";
            public const string DarkGrey = "dark-grey";
            public const string BgWhite = "bg-white";

        }

        /// <summary>Strategy names in Polly registry (retry library).</summary>
        public static class PollyStrategies
        {
            public const string ApiGatewayResilienceStrategy = "ApiGatewayResilienceStrategy";
            public const string ApiGatewayTokenStrategy = "ApiGatewayTokenStrategy";
        }

        public static class ContentTypeName
        {
            public const string Podcast = "Podcast";
            public const string Video = "Video";
            public const string WhitePaper = "White paper";
            public const string News = "News";
            public const string PressRelease = "Press release";
        }

        public static class Goal
        {
            public static Dictionary<string, string> Dictionary = new Dictionary<string, string>
            {
                {"/Static/img/E-WEB-Goal-01.svg", "1 - No Poverty"},
                {"/Static/img/E-WEB-Goal-02.svg", "2 - Zero Hunger"},
                {"/Static/img/E-WEB-Goal-03.svg", "3 - Good Health and Well-Being"},
                {"/Static/img/E-WEB-Goal-04.svg", "4 - Quality Education"},
                {"/Static/img/E-WEB-Goal-05.svg", "5 - Gender Equality"},
                {"/Static/img/E-WEB-Goal-06.svg", "6 - Clean Water and Sanitation"},
                {"/Static/img/E-WEB-Goal-07.svg", "7 - Affordable and Clean Energy"},
                {"/Static/img/E-WEB-Goal-08.svg", "8 - Decent Work and Economic Growth"},
                {"/Static/img/E-WEB-Goal-09.svg", "9 - Industry, Innovation and Infrastructure"},
                {"/Static/img/E-WEB-Goal-10.svg", "10 - Reduce Inequalities"},
                {"/Static/img/E-WEB-Goal-11.svg", "11 - Sustainable Cities and Communities"},
                {"/Static/img/E-WEB-Goal-12.svg", "12 - Responsible Consumption and Production"},
                {"/Static/img/E-WEB-Goal-13.svg", "13 - Climate Action"},
                {"/Static/img/E-WEB-Goal-14.svg", "14 - Life Below Water"},
                {"/Static/img/E-WEB-Goal-15.svg", "15 - Life On Land"},
                {"/Static/img/E-WEB-Goal-16.svg", "16 - Peace and Justice Strong Institutions"},
                {"/Static/img/E-WEB-Goal-17.svg", "17 - Partnerships for The Goals"}
            };
        }
        public static class VideoDialogConstants
        {
            public const string QueryParamName = "video-dialog";
            public const string ViewData_ThumbnailUrl = "VIEWDATA_THUMBNAILURL";
        }

        public static class StructuredDataConstants
        {
            public const string Organization = "Organization";
            public const string Ericsson = "Ericsson";
            public const string Person = "Person";
            public const string SchemaOrg = "https://schema.org";
            public const string ImageObject = "ImageObject";
            public const string PrimaryUrl = "https://www.ericsson.com/";
            public const string BreadcrumbList = "BreadcrumbList";
            public const string BreadcrumbHome = "HOME";
            public const string PodcastEpisode = "PodcastEpisode";
            public const string MediaObject = "MediaObject";
            public const string PodcastSeries = "PodcastSeries";
            public const string FAQPage = "FAQPage";
            public const string Question = "Question";
            public const string Answer = "Answer";
            public const string Event = "Event";
            public const string Place = "Place";
            public const string PostalAddress = "PostalAddress";
            public const string Video = "VideoObject";
        }
        
        public static class LinkValidatorConstants
        {
            public const int ExternalLinkErrorThreshold = 7000;
        }

        /// <summary>
        /// Default values used as fallback of Kaltura Player Id.
        /// </summary>
        public static class KalturaPlayerIdConstants
        {
            public const string UiConfId = "52585222";
            public const string AudioUiConfId = "52891962";
        }
        public static class HeroStyleConstants
        {
            public const string Normal = "Left-aligned";
            public const string Centered = "Centered";
        }

        /// <summary>
        /// Constant to use in marketo block redirect options
        /// </summary>
        public static class MarketoRedirect
        {
            public const string Message = "message";
            public const string Url = "url";
            public const string Popup = "popup";
        }
        
         public static class CarouselTileConstants
        {
            public const int MinNum = 3;
            public const int MaxNum = 7;
            public const int MinNumForSmallCarousel = 4;
        }
         
        public static class HeroTheme
        {
            public const string Light = "theme-light";
            public const string Dark = "";
        }
        
        public static class StoryTheme
        {
            public const string Light = "theme-light";
            public const string Dark = "";
        }
        
        public static class CacheKeys
        {
            public const string GetKalturaMediaEntry = "Get_Kaltura_Entry_{0}_Version_{1}";
        }
        
        /// <summary>
        /// Defines timeout values in second for various operations
        /// </summary>
        public static class Timeout
        {
            public const int TwoMinutes = 120;
            public const int TenMinutes = 600;
            public const int OneHour = 3600;
        }
        
        public static class TokenCacheKeys
        {
            public const string Marketplace = "Marketplace_AccessToken";
            public const string ProductCatalog = "Pcat_AccessToken";
            public const string EBusiness = "EBusinessPortal_AccessToken";
            public const string Eridoc = "EriDoc_AccessToken";
            public const string CSR = "CSR_AccessToken";
            public const string CookieManager = "CookieManager_AccessToken";
        }

        public static class ResponseHeaders
        {
            public const string CacheControl = "Cache-Control";
            public const string CdnCacheControl = "CDN-Cache-Control";
            public const string UserAgent = "User-Agent";
            public const string XRequestedWith = "X-Requested-With";
            public const string Pragma = "Pragma";
            public const string CfAccessClientId = "CF-Access-Client-Id";
            public const string CfAccessClientSecret = "CF-Access-Client-Secret";
            public const string XRobotsTag = "X-Robots-Tag";
        }

        public static class StoreProcedureNames
        {
            public const string GetQbankContentWithReference = "Ericsson_GetQbankContentWithReference";
        }
        
        public static class ImageGalleryTypes
        {
            public const string Small = "Small";
            public const string Large = "Large";
        }
        
        public struct RenderTags
        {
            public const string Cards = "Cards";
        }
        public const int ExpandingTextBlockHeight = 400;
        
        public struct QBank
        {
            public const string AiGeneratedTag = "ai_generated";
            
            public const string AiModifiedTag = "ai_modified";

            public const string YesValue = "yes";
            
            public const string NoValue = "no";

            public static ImmutableArray<string> AiTags = [AiGeneratedTag];
            
            public static bool IsAiTag(string tag) => AiTags.Contains(tag,  StringComparer.OrdinalIgnoreCase);
            
        }

        public static class SearchMatch
        {
            public const string All = "all";
            public const string Any = "any";
            public const string Exact = "exact";
        }
    }
}