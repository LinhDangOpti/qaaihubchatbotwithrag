using EPiServer.Core;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.ProductPageComponents
{
    public class Benefit
    {
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Display(Name = "Description")]
        public XhtmlString Description { get; set; }

        [Display(Name = "SortOrder")]
        public int SortOrder { get; set; }
    }
}
