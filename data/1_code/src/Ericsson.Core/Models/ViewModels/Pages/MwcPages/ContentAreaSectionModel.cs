using EPiServer.Core;
using Microsoft.AspNetCore.Html;
namespace Ericsson.Core.Models.ViewModels.Pages.MwcPages
{
    public class ContentAreaSectionModel
    {
        
        public ContentArea ContentArea { get; set; }
        public IHtmlContent RenderedContentArea { get; set; }
        public string Width { get; set; }
        public string BackgroundColor { get; set; }
        public bool UseStaggered { get; set; }
        public bool HasNarrowContainer { get; set; }

        // Optional — EventHubPage only
        public string Heading { get; set; }
        public IHtmlContent RenderedHeading { get; set; }
    }
}