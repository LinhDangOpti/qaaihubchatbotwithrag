using EPiServer.Core;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.ProductPageComponents
{
    public class CustomTab
    {
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "SortOrder")]
        public int SortOrder { get; set; }

        [Display(Name = "Content")]
        public XhtmlString Content { get; set; }
    }
}
