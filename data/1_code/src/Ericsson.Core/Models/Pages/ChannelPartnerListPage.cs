using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using EPiServer.DataAbstraction;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Channel partner list", GUID = "7AA1B812-56A0-4BAD-934F-56D25DE643F0",
        Description = "List the channel partners.",
        Order = 10,
        GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "document-icon.png")]
    public class ChannelPartnerListPage : PublicContentPage, IShareLinksPage
    {
        #region Layout

        [Display(Name = "Show left Menu", GroupName = TabGroupNames.Layout, Order = 100)]
        [ScaffoldColumn(true)]
        public override bool ShowLeftMenu
        {
            get
            {
                var showLeftMenu = this.GetPropertyValue(p => p.ShowLeftMenu);
                return showLeftMenu;
            }
            set { this.SetPropertyValue(p => p.ShowLeftMenu, value); }
        }

        #endregion
        
         #region Content
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

         #endregion
        #region hidden properties

        /// <summary>
        /// Gets the heading. The property is overridden to hide it from editor.
        /// This property is inherited from base to fallback to page name.
        /// </summary>
        /// <value>
        /// The heading.
        /// </value>
        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        [ScaffoldColumn(false)]
        public override bool IndexingDisabled { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
            VisibleInMenu = false;
        }
    }
}