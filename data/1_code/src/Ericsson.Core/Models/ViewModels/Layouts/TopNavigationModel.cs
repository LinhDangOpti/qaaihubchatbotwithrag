using EPiServer.Core;
using Ericsson.Core.Models.ViewModels.Links;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    /// <summary>
    /// Model class that contains all item of the mega menu.
    /// </summary>
    public class TopNavigationModel : MenuModel
    {
        /// <summary>
        /// Gets or sets the reference to search page.
        /// </summary>
        /// <value>
        /// The search page reference.
        /// </value>
        public ContentReference SearchPageReference { get; set; }

        /// <summary>
        /// Gets or sets the name of the current market.
        /// </summary>
        /// <value>
        /// The name of the current market.
        /// </value>
        public string CurrentMarketName { get; set; }

        /// <summary>
        /// Gets or sets the current market short code.
        /// </summary>
        /// <value>
        /// The current market short code.
        /// </value>
        public string CurrentMarketShortCode { get; set; }

        /// <summary>
        /// Gets or sets the current market identifier.
        /// </summary>
        /// <value>
        /// The current market identifier.
        /// </value>
        public int CurrentMarketId { get; set; }

        /// <summary>
        ///  Gets Login link to eBusiness portal.
        /// </summary>
        /// <value>
        /// The visible link to eBusiness portal.
        /// </value>
        public string EBusinessLoginUrl { get; set; }

        /// <summary>
        /// Gets or sets the market selector text.
        /// </summary>
        /// <value>
        /// The market selector text.
        /// </value>
        public string MarketSelectorText { get; set; }

        /// <summary>
        ///  Account report link text on the Profile menu.
        /// </summary>
        public string EBusinessAccountReportLinkText { get; set; }

        /// <summary>
        ///  Account report link on the profile menu
        /// </summary>
        public string EBusinessAccountReportUrl { get; set; }

        /// <summary>
        ///  target option of account report link on the profile menu
        /// </summary>
        public string EBusinessAccountReportUrlTarget { get; set; }

        /// <summary>
        /// Profile menu links
        /// </summary>
        public List<MenuItemModel> ProfileMenuLinks { get; set; }

        /// <summary>
        /// Gets or sets the reference to the location page.
        /// </summary>
        /// <value>
        /// The search page reference.
        /// </value>
        public ContentReference LocationPageReference { get; set; }

        /// <summary>
        /// Gets or sets the dashboard page reference.
        /// </summary>
        /// <value>
        /// The dashboard page reference.
        /// </value>
        public ContentReference DashboardPageReference { get; set; }

        /// <summary>
        /// The current page at the moment.
        /// </summary>
        public ContentReference CurrentPageReference { get; set; }

        /// <summary>
        /// The menu items under the application toggle icon (before the app launcher)
        /// </summary>
        /// <value>
        /// The application toggle menu items.
        /// </value>
        public List<MenuItemModel> ApplicationToggleItems { get; set; }

        public bool SearchIsGst { get; set; }
    }
}
