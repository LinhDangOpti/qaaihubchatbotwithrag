using EPiServer;
using EPiServer.Core;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Links
{
    /// <summary>
    /// This class provide a basic model for menu item on left & mega menu.
    /// </summary>
    public class MenuItemModel
    {
        /// <summary>
        /// Gets or sets the sub items.
        /// </summary>
        /// <value>
        /// The sub items.
        /// </value>
        public List<MenuItemModel> SubItems { get; set; }

        /// <summary>
        /// Gets or sets the mobile visible items (only visible in mobile view).
        /// This column contains links from sibling MenuItemModel which doesn't have heading property.
        /// </summary>
        /// <value>
        /// The mobile visible items.
        /// </value>
        public List<MenuItemModel> MobileVisibleItems { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the target content (in CMS) if this menu item point to an internal CMS content.
        /// </summary>
        /// <value>
        /// The menu item's target content.
        /// </value>
        public ContentReference TargetContent { get; set; }

        /// <summary>
        /// Gets or sets the target url link.
        /// </summary>
        /// <value>
        /// The target link.
        /// </value>
        public Url TargetLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this menu item is expanded in the view.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this menu item is expanded; otherwise, <c>false</c>.
        /// </value>
        public bool IsExpanded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this menu item is active 
        /// (meaning the current page is the same as the target link of this menu item).
        /// </summary>
        /// <value>
        ///   <c>true</c> if this menu item is active; otherwise, <c>false</c>.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is an external link (link to external site or to an EPiServer page in different EPiServer site definition).
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is an external link; otherwise, <c>false</c>.
        /// </value>
        public bool IsExternalLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this item is dropdown design or tabular design.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is tabular design; otherwise, <c>false</c>.
        /// </value>
        public bool IsTabularDesign { get; set; }

        /// <summary>
        /// True to disregard this as "menuItem" when tracking its decendant items
        /// </summary>
        public bool IsDisregarded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this item is more menu or other.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is more menu; otherwise, <c>false</c>.
        /// </value>
        public bool IsMoreMenu { get; set; }

        /// <summary>
        /// Gets or sets the Remaining Url.
        /// </summary>
        /// <value>
        ///   The Remaining Url.
        /// </value>
        public string RemainingUrl { get; set; }

        /// <summary>
        /// HTML <a> target Attribute: _blank|_self|_parent|_top
        /// </summary>
        public string TargetAttribute { get; set; }
        
        public List<ContentReference> FeaturedItems { get; set; }

        /// <summary>
        /// Menu items which have same column number will be displayed in same column
        /// </summary>
        public int ColumnNumber { get; set; }
    }
}
