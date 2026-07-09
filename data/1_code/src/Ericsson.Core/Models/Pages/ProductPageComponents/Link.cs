using EPiServer;
using EPiServer.SpecializedProperties;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.ProductPageComponents
{
    public class Link
    {
        [Display(Name = "Url")]
        public string UrlLink { get; set; }

        [Display(Name = "Text")]
        public string UrlText { get; set; }
    }
}
