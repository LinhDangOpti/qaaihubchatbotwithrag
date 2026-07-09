using EPiServer.Shell.Navigation;
using System.Collections.Generic;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Reports
{
    [MenuProvider]
    public class AdminReportsMenuProvider : IMenuProvider
    {
        public IEnumerable<MenuItem> GetMenuItems()
        {
            return new List<MenuItem>
            {
                new UrlMenuItem("Reports - custom", "/global/cms/adminreports", "/Pages/PublishedPageReport")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 700
                },
                new UrlMenuItem("Asset publish",
                    "/global/cms/adminreports/assetpublish",
                    "/AssetPublish/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 90
                },
                new UrlMenuItem("Changed pages",
                    "/global/cms/adminreports/changedpages",
                    "/Pages/ChangedPageReport")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 100
                },
                new UrlMenuItem("Feedback", "/global/cms/adminreports/feedbackreport",
                    "/FeedbackReport/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 110
                },
                new UrlMenuItem("Last logged-in users",
                    "/global/cms/adminreports/lastloggedinusers",
                    "/last-login-user/index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 120
                },
                new UrlMenuItem("Link status", "/global/cms/adminreports/linkstatus",
                    "/LinkStatusReport/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 130
                },
                new UrlMenuItem("Content owner email", "/global/cms/adminreports/mailOwnerReport",
                    "/content-mail-owner-report")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 140
                },
                new UrlMenuItem("Published pages", "/global/cms/adminreports/publishedpages",
                    "/Pages/PublishedPageReport")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 150
                },
                new UrlMenuItem("Tag tab information", "/global/cms/adminreports/tagtabinformation",
                    "/TagPagesReport/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin() || context.User.IsCmsHubWeb(),
                    SortIndex = 160
                },
                new UrlMenuItem("User groups", "/global/cms/adminreports/userGroupReport",
                    "/reports/user-groups")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 170
                },
                new UrlMenuItem("Form error log", "/global/cms/adminreports/formLog",
                    "/FormLogReport/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 180
                },
                new UrlMenuItem("Video with Kaltura Id", "/global/cms/adminreports/videowithkalturaid",
                    "/VideoWithKalturaIdReport/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 190
                },
                new UrlMenuItem("Marketo block usage", "/global/cms/adminreports/marketo",
                    "/MarketoReport/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 200
                },
                new UrlMenuItem("3rd API status", "/global/cms/adminreports/apistatus",
                    "/ApiStatus/Index")
                {
                    IsAvailable = context => context.User.IsCmsAdmin(),
                    SortIndex = 210
                }
            };
        }
    }
}