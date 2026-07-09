using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "News item", GUID = "3736018d-8d65-4201-b15b-9f9053e99ca1",
        Description = "Used for news items and local press releases.",
        Order = 30,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class NewsItemPage : NewsItemBasePage, IHasMainImage, IHasFallbackImageAltText, IShareLinksPage
    {
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main body", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        [UIHint(CustomTinyMceNoClassEditorDescriptor.CustomTinyNoClassHint)]
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Main image", Order = 301, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference MainImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Alt text", GroupName = TabGroupNames.Content, Order = 302,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Image caption", Order = 303, GroupName = TabGroupNames.Content,
            Description = "Text below image. Captions make your content more engaging, and it's easier for readers and SEO to understand what the image is depicting. If applicable, include target keywords of the page.")]
        public virtual string ImageCaption { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [AllowedTypes(typeof(VideoBlock), typeof(VideoPage))]
        [Display(Name = "Video", Order = 304, GroupName = TabGroupNames.Content,
            Description = "Add video to replace main image. Fetches Video pages and Video blocks.")]
        [GroupingFooter]
        public virtual ContentReference Video { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area heading", Order = 360, GroupName = TabGroupNames.Content,
            Description = "Subheading for the block(s) in the area.")]
        public virtual string ContentAreaHeading { get; set; }

        [CultureSpecific]
        [Display(Name = "Content Area", GroupName = TabGroupNames.Content, Order = 370,
            Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.")]
        public virtual ContentArea ContentArea { get; set; }

        #region hidden Properties

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #endregion

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.MainImage;
        }

        public bool NeedsFallbackAltText()
        {
            return !ContentReference.IsNullOrEmpty(this.GetImageNeedsAltTextReference()) && string.IsNullOrWhiteSpace(this.AltText);
        }

        public void SetFallbackImageAltText(string altText)
        {
            this.AltText = altText;
        }
    }
}