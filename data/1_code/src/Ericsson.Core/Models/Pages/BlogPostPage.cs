using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.Core.Web;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Blog post", GUID = "163aec42-7bc8-4643-9fa3-b141c8cf3658", Description = "A blog post page.",
        Order = 10,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    [AvailableContentTypes(IncludeOn = new[] { typeof(BlogStartPage), typeof(PlaceholderPage) })]
    public class BlogPostPage : AuthorRelatedPage, IHasMainImage, IHasFallbackImageAltText, IHasAutomatedReadingTime, IShareLinksPage
    {
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main body", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Main image", Order = 301, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(UIHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference MainImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Alt text", Description = "	Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.", Order = 302, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Image caption", Description = "Text below image. Captions make your content more engaging, and it's easier for readers and SEO to understand what the image is depicting. If applicable, include target keywords of the page.", Order = 305, GroupName = TabGroupNames.Content)]
        public virtual string ImageCaption { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area heading", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual string ContentAreaHeading { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area", Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.", Order = 600, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea { get; set; }

        [Display(Name = "Estimated reading time", Description = "Estimated reading time for the blog post (automatically calculated)", Order = 1000, GroupName = TabGroupNames.Content)]
        [ReadOnly(true)]
        public virtual int AutomaticReadTimeEstimate { get; set; }

        [CultureSpecific]
        [Display(Name = "Preamble", Order = 280, GroupName = TabGroupNames.Content)]
        [UIHint(CustomTinyMceNoClassEditorDescriptor.CustomTinyNoClassHint)]
        public virtual XhtmlString PreambleHtml { get; set; }

        #region hidden properties

        [ScaffoldColumn(false)]
        public override bool ShowLeftMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenuChild { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool HideInThisSubMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSubPagesInTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        [ScaffoldColumn(false)]
        public override string Preamble => PreambleHtml?.ToString() ?? "";

        #endregion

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