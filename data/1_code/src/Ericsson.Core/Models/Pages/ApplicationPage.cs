using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Application page", GUID = "4B7FB142-636C-4DC4-838A-816ECCA05F33",
        Description = "Campaign template for Emb appl block. Requires full-width application with separate grid and style sheet.",
        Order = 5,
        GroupName = Global.TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class ApplicationPage : PublicContentPage, ICustomBreadcrumbRendering, IShareLinksPage
    {
        [CultureSpecific]
        [Display(Name = "Content area", Description = "Area for blocks", GroupName = TabGroupNames.Content, Order = 10)]
        [AllowedTypes(AllowedTypes = new[]
            {
                typeof(EmbeddableApplicationBlock), typeof(ImageBlock),
                typeof(KalturaVideoBlock), typeof(TextWithKalturaVideoBlock),
                typeof(TeaserEditorialWithVideoBlock), typeof(HighlightedTextBlock),
                typeof(HeadingBlock), typeof(ContainerBlock),typeof(ExpandableBlock),
                typeof(FreeTextBlock), typeof(QuoteBlock)
            }

        )]
        public virtual ContentArea ContentArea { get; set; }

        [ScaffoldColumn(false)]
        public override string Heading { get; set; }
        [ScaffoldColumn(false)]
        public override string Preamble { get; set; }
        [ScaffoldColumn(false)]
        public override XhtmlString MainBody { get; set; }
    }
}