using System;
using System.Collections.Generic;
using Ericsson.Core.Models.ViewModels.Links;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    /// <summary>
    /// Model class that contains all item of the left navigation menu.
    /// </summary>
    public class LeftMenuModel : MenuModel
    {
        /// <summary>
        /// Gets or sets the other languages (link to other language versions of the page).
        /// </summary>
        /// <value>
        /// The other languages.
        /// </value>
        public List<Tuple<string, string, bool>> OtherLanguages { get; set; }
        
        public MenuItemModel StartingPage { get; set; }
        
        public bool CurrentPageIsStartingPage { get; set; }
    }
}
