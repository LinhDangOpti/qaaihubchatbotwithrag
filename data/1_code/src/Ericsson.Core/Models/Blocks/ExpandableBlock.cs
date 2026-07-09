using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankWeb = Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Expandable", GUID = "01940295-4A2B-4CC4-8F8B-E9FBEC816C8E",
        Order = 70,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class ExpandableBlock : SiteBlockData, IHasMainImage, IAllowedInXhtmlString, 
        IHasFallbackImageAltText
    {
        [UIHint("LargeTextBox")]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
        [CultureSpecific]
        public virtual string Headline { get; set; }

        [Display(Name = "Main content", Order = 200, GroupName = TabGroupNames.Content)]
        [CultureSpecific]
        public virtual XhtmlString MainBody { get; set; }

        [UIHint(QbankWeb.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Image", Order = 300, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [CultureSpecific]
        public virtual ContentReference MainImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [Display(Name = "Image alt text", Order = 400, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        [CultureSpecific]
        public virtual string AltText { get; set; }

        [Ignore]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public string ImageCaption { get; set; }

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.MainImage;
        }

        public void SetFallbackImageAltText(string altText)
        {
            if (this.NeedsFallbackAltText())
            {
                this.AltText = altText;
            }
        }

        public bool NeedsFallbackAltText()
        {
            return string.IsNullOrWhiteSpace(this.AltText);
        }
    }
}