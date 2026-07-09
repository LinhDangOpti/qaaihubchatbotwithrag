using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Pages;
using Qbank.Connector.Core.Web;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;
using static Ericsson.Core.Models.Blocks.Quote.QuoteSelectionFactory;


namespace Ericsson.Core.Models.Blocks.Quote
{
    [ContentType(GUID = "0F7BED43-3039-45F8-B884-F87523A5FB3B", GroupName = TypeGroupNames.Content, Order = 135)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [AvailableForContentArea(ContentType = typeof(ApplicationPage))]
    [AvailableForContentArea(ContentType = typeof(ArticlePage))]
    [AvailableForContentArea(ContentType = typeof(SectionStartPage))]
    [AvailableForContentArea(ContentType = typeof(OneColumnContainerBlock))]
    [AvailableForContentArea(ContentType = typeof(BlogPostPage))]
    [AvailableForContentArea(ContentType = typeof(EtrReportPage))]
    [AvailableForContentArea(ContentType = typeof(StartPage))]
    [AvailableForContentArea(ContentType = typeof(EventPage))]
    [AvailableForContentArea(ContentType = typeof(EventTopicPage))]
    public class QuoteBlock : StyleBlockData, IFullWidthBlock
    {
        [CultureSpecific]
        [Display(Order = 100)]
        public virtual XhtmlString TextContent { get; set; }

        [CultureSpecific]
        [Display(Name = "Image", Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.", Order = 200)]
        [UIHint(UIHint.QBankMedia)]
        public virtual ContentReference MainImage { get; set; }

        [CultureSpecific]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [Display(Name = "Image alt text", Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.", Order = 250)]
        public virtual string MainImageAltText { get; set; }

        [Display(Name = "Background color", Description = "", Order = 50)]
        [SelectOne(SelectionFactoryType = typeof(QuoteBackgroundFactory))]
        public virtual string BackgroundColor { get; set; }

        [Display(Name = "Media placement", Description = "", Order = 400)]
        [SelectOne(SelectionFactoryType = typeof(QuoteMediaPositionFactory))]
        public virtual string MediaPosition { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            BackgroundColor = BaseQuoteFactory.GetDefault<QuoteBackgroundFactory>().Value?.ToString();
            MediaPosition = BaseQuoteFactory.GetDefault<QuoteMediaPositionFactory>().Value?.ToString();
        }
    }
}