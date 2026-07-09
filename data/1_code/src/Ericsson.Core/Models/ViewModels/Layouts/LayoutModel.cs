using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Links;
using Microsoft.AspNetCore.Html;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    public class LayoutModel
    {
        public SiteLogotypeBlock Logotype { get; set; }
        public HtmlString LogotypeLinkUrl { get; set; }
        public bool HideHeader { get; set; }
        public bool HideFooter { get; set; }
        public bool LoggedIn { get; set; }
        public HtmlString LoginUrl { get; set; }
        public HtmlString LogOutUrl { get; set; }

        public string SearchPageUrl { get; set; }

        public string BodyClass { get; set; }
        
        public string AiWatermarkUrl { get; set; }

        public bool IsInReadonlyMode {get;set;}

        public string GoogleTagManagerKey { get; set; }

        public bool UseGoogleTagManagerScripts => (!string.IsNullOrEmpty(GoogleTagManagerKey));

        public string GTMContainerID { get; set; }
        
        /// <summary>
        /// True to load & use the temporary static top navigation
        /// </summary>
        public bool UseTemporaryTopNavigation { get; set; }

        public string ContentTypeTag { get; set; }

        public LinkItemsModel ContentTags { get; set; }
        public IEnumerable<string> HashTags { get; set; }
        public IEnumerable<CrumbLinkModel> BreadcrumbLinks { get; set; }

        /// <summary>
        /// Section from if any a <seealso cref="SmallHeroBlock"/> or HeroBlock???
        /// </summary>
        public HeroSectionModel HeroSection { get; set; }

        /// <summary>
        /// Gets or sets the footer section of the layout.
        /// </summary>
        /// <value>
        /// The footer section.
        /// </value>
        public FooterModel FooterSection { get; set; }

        /// <summary>
        /// Get or set the popup of current page
        /// </summary>
        public PopupBlock Popup { get; set; }

        /// <summary>
        /// Gets or sets the left navigation menu.
        /// </summary>
        /// <value>
        /// The left navigation.
        /// </value>
        public LeftMenuModel LeftNavigation { get; set; }

        /// <summary>
        /// Gets or sets the mega menu.
        /// </summary>
        /// <value>
        /// The mega menu model.
        /// </value>
        public TopNavigationModel MegaMenu { get; set; }

        /// <summary>
        /// Enable click through rate for pages using data-enable-ctr-tracking
        /// </summary>
        public bool EnableCTRTracking { get; set; }
        
        /// <summary>
        /// Enable click through rate for pages using  for pages using data-enable-tracking-click
        /// </summary>
        public bool EnableClickTracking { get; set; }

        /// <summary>
        /// Structured data in LD+Json format
        /// </summary>
        public string StructuredData { get; set; }
    }
}
