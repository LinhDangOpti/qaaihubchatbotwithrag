using System;
using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models.Entities
{
    /// <summary>
    /// Individual model for item in header mega menu and footer
    /// </summary>
    public class NavigationFeedModel
    {
        public string LinkText { get; set; }

        public string LinkUrl { get; set; }

        public int ColumnNumber { get; set; }

        public bool IsMoreMenu { get; set; }

        public bool IsTabularDesign { get; set; }

        public List<NavigationFeedModel> SubItems { get; set; }
    }
}