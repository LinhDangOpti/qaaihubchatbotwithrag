using Ericsson.Core.Models.ViewModels.Links;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    /// <summary>
    /// Model class that contains all item of a navigation element (mega menu, left menu)
    /// </summary>
    public class MenuModel
    {
        public List<MenuItemModel> AllItems { get; set; }
    }
}
