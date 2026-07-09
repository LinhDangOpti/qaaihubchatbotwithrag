    using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Article", GUID = "372d8e8d-4c52-3580-f34e-9fc23de99ca1",
        Description = "Used as a sub page to a section start page or top navigation page.",
        Order = 5,
        GroupName = TypeGroupNames.Content)]
    [EricssonAvailableContent(Excludes = new[] { typeof(IHeroSectionItem) })]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class ArticlePage : ListablePage, IHasMainImage, IHasFallbackImageAltText, IShareLinksPage
    {
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Main image", Order = 301, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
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
        [Display(Name = "Main media", Description = "Add video to replace main image. Fetches Video pages and Video blocks.",
            GroupName = TabGroupNames.Content, Order = 304)]
        [AllowedTypes(typeof(VideoPage), typeof(VideoBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        [ContentAreaItemsRange(1, 1, "Main media")]
        [GroupingFooter]
        public virtual ContentArea MainMedia { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area - narrow", GroupName = TabGroupNames.Content, Order = 354, Description = "Area for blocks (narrow width). Allows unlimited number of blocks, but only certain block types.")]
        public virtual ContentArea ContentAreaMainBodyWidth { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area - wide", Description = "Area for blocks (wide width).", GroupName = TabGroupNames.Content, Order = 370)]
        public virtual ContentArea ContentArea { get; set; }

        #region hidden properties

        [CultureSpecific]
        [JsonIgnore]
        [Searchable(false)]
        [Editable(false)]
        [ScaffoldColumn(false)]
        [Display(Description = "The old reference to Video page.", GroupName = TabGroupNames.ImportData)]
        public virtual ContentReference OldVideo { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #endregion

        #region Layout

        [Display(Name = "Show left Menu", GroupName = TabGroupNames.Layout, Order = 100)]
        [ScaffoldColumn(true)]
        public override bool ShowLeftMenu
        {
            get
            {
                var showLeftMenu = this.GetPropertyValue(p => p.ShowLeftMenu);
                return showLeftMenu;
            }
            set { this.SetPropertyValue(p => p.ShowLeftMenu, value); }
        }

        [Display(GroupName = TabGroupNames.Layout, Order = 120)]
        [ScaffoldColumn(true)]
        public override bool ShowLeftMenuOnlyOneParentPage { get; set; }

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