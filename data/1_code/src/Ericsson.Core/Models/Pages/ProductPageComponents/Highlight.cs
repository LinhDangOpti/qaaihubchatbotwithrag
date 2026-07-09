using EPiServer;
using EPiServer.Core;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.ProductPageComponents
{
    public class Highlight
    {
        [Display(Name = "Header")]
        public string Header { get; set; }

        [Display(Name = "Type")]
        public List<HighlightType> HighlightType { get; set; }

        [Display(Name = "Image")]
        public string Image { get; set; }

        [Display(Name = "Preamble Text")]
        public XhtmlString PreambleText { get; set; }

        [Display(Name = "Url")]
        public string Url { get; set; }

        [Display(Name = "Url Text")]
        public string UrlText { get; set; }
    }
}
