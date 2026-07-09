using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.MiniContentJourneyPageComponents
{
    /// <summary>
    /// Component for Mini content journey page.
    /// </summary>
    public class MiniContentCard
    {
        [Required]
        [Display(Name = "Heading", Description = "Link title of added content.", Order = 200)]
        public string Heading { get; set; }

        [Display(Name = "Page", Description = "Add the content to display, e.g. web page or pdf.", Order = 500)]
        [AllowedTypes(typeof(ArticlePage), typeof(BlogPostPage), typeof(ProductPage), typeof(EventPage), typeof(GenericListPage),
            typeof(SectionStartPage), typeof(VideoPage), typeof(KalturaVideoBlock), typeof(YoutubeVideoBlock),
            typeof(ImageBlock), typeof(PdfFile), typeof(PodcastPage), typeof(MarketingLandingPage), typeof(NewsItemBasePage))]
        [Required]
        public ContentReference Content { get; set; }

        [Display(Name = "Anchor link", Description = "Anchor link of selected page", Order = 700)]
        public virtual string AnchorLink { get; set; }

        [Display(Name = "Display PDF page", Description = "Select page number, if a specific PDF page should display in a PDF file (applicable on PDF file only).", Order = 900)]
        [DefaultValue(0)]
        public virtual int? Page { get; set; }


    }
}
