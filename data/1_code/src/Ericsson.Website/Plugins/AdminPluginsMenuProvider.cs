using EPiServer.Shell.Navigation;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Plugins
{
    [MenuProvider]
    public class AdminPluginsMenuProvider : IMenuProvider
    {
        public IEnumerable<MenuItem> GetMenuItems()
        {
            var menuList = new List<MenuItem>
            {
                new UrlMenuItem("Plugins", "/global/cms/adminplugins", "/FileIndexSettingManager/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 100
                },
                new UrlMenuItem("Bulk change of index value", "/global/cms/adminplugins/fileindexsettingmanager",
                    "/FileIndexSettingManager/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 200
                },
                new UrlMenuItem("Bulk tagging content",
                    "/global/cms/adminplugins/bulktagging",
                    "/BulkTagging/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 205
                },
                new UrlMenuItem("Change index value", "/global/cms/adminplugins/changingindexvalue",
                    "/ChangingIndexValue/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 210
                },
                new UrlMenuItem("Cision feed",
                    "/global/cms/adminplugins/cisionfeedconfiguration",
                    "/CisionFeedConfiguration/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 220
                },
                new UrlMenuItem("Cleanup form files", 
                    "/global/cms/adminplugins/cleanfilesuploadedviaforms", 
                    "/CleanFilesUploadedViaForms/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 230
                },
                new UrlMenuItem("Cleanup non compliant media",
                    "/global/cms/adminplugins/cleanupnoncompliantmedia",
                    "/CleanUpNonCompliantMedia/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 240
                },
                new UrlMenuItem("Cleanup Qbank media", 
                    "/global/cms/adminplugins/cleanupqbankmedia", 
                    "/CleanupQbankMedia/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 250
                },
                new UrlMenuItem("Content analysis",
                "/global/cms/adminplugins/contentAnalysisConfiguration",
                "/metadataConfiguration/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 260
                },
                new UrlMenuItem("Content owner email",
                    "/global/cms/adminplugins/scheduleJobSettings",
                    "/schedule-job-setting")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 270
                },
                new UrlMenuItem("EpiForm element sorting",
                    "/global/cms/adminplugins/selectionelementblocksorting",
                    "/SelectionElementBlockSorting/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 275
                },
                new UrlMenuItem("Eridoc download",
                "/global/cms/adminplugins/eridocdownloadmanager",
                "/EridocDownloadManager/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 280
                },
                new UrlMenuItem("Exclude page from sitemap",
                "/global/cms/adminplugins/excludepagefromsitemap",
                "/ExcludePageFromSitemap/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 290
                },
                new UrlMenuItem("Include Feedback to page",
                "/global/cms/adminplugins/includefeedbacktopage",
                "/IncludeFeedbackToPage/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 300
                },
                new UrlMenuItem("Marketplace products",
                "/global/cms/adminplugins/marketplaceconfiguration",
                "/MarketplaceConfiguration/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 310
                },
                new UrlMenuItem("rApp products",
                    "/global/cms/adminplugins/rappfilterconfiguration",
                    "/RAppFiltersConfiguration/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 310
                },
                new UrlMenuItem("PLP boost", "/global/cms/adminplugins/plpsearchbooster", "/plpsearchbooster/index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 320,
                },
                new UrlMenuItem("Recently changed content", "/global/cms/adminplugins/recentlyChangedContents",
                    "/recently-changed-contents")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 340
                },
                new UrlMenuItem("Search Asset pane", "/global/cms/adminplugins/searchassetpane",
                "/SearchAssetPane/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 350
                },
                new UrlMenuItem("Server cache control", "/global/cms/adminplugins/ServerCacheControl",
                    "/server-cache-control")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 360
                },
                new UrlMenuItem("Site settings page ID",
                    "/global/cms/adminplugins/productcatalogconfiguration",
                    "/ProductCatalogConfiguration/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 370
                },
                new UrlMenuItem("X accounts",
                "/global/cms/adminplugins/twitterconfiguration",
                "/TwitterConfiguration/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(), 
                    SortIndex = 380
                },
                new UrlMenuItem("Web experimentation mass edit",
                    "/global/cms/adminplugins/webexperimentationmassedit", 
                    "/webexperimentationmasseditplugin/index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 390,
                },
                new UrlMenuItem("Custom Content Type Convert",
                    "/global/cms/adminplugins/contenttypeconvert", 
                    "/plugins/convert-content-type/index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 400,
                },
                new UrlMenuItem("Content references management",
                    "/global/cms/adminplugins/related-contents-management", 
                    "/addons/related-contents")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 500,
                }
            };

            menuList.ForEach(m => m.Url = m.Url.ToLowerInvariant());
            return menuList;
        }
    }
}