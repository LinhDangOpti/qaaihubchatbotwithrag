using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankWeb = Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Image", GUID = "70CD5C04-3E3E-4C1E-2345-962548A87162", Description = "",
        Order = 110,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "image-icon.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class ImageBlock : StyleBlockData, IHasMainImage, IAllowedInXhtmlString, IHasFallbackImageAltText, IWebAccessibility
    {
        [CultureSpecific]
        [UIHint(QbankWeb.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Image", Order = 300, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        public virtual ContentReference MainImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 400, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Image caption", Order = 500, GroupName = TabGroupNames.Content,
            Description = "Text below image. Captions make your content more engaging, and it's easier for readers and SEO to understand what the image is depicting. If applicable, include target keywords of the page.")]
        public virtual string ImageCaption { get; set; }
        
        [UIHint(UIHint.Textarea)]
        [CultureSpecific]
        [Display(Order = 550, GroupName = TabGroupNames.Content)]
        public virtual string AriaDescribedby { get; set; }

        [Display(Name = "Enable lightbox effect", GroupName = TabGroupNames.Content, Order = 600)]
        [CultureSpecific]
        public virtual bool LightBoxEffectEnabled { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 700)]
        [CultureSpecific]
        public virtual bool ShowHotspots { get; set; }
        
        #region Styles

        [GroupingHeader("Size group")]
        [Display(Name = "Width", Description = "Width in pixel", Order = 3, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(true)]
        public override int? StyleWidth { get; set; }

        [GroupingHeader("Position group")]
        [Searchable(false)]
        [Display(Name = "Top", Description = "", Order = 10, GroupName = Global.TabGroupNames.StyleSetting)]
        [ScaffoldColumn(true)]
        public override int? StyleTop { get; set; }

        [Display(Name = "Left",
            Description = "Left postion, always override Right if value existed",
            Order = 20, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(true)]
        public override int? StyleLeft { get; set; }

        [Display(Name = "Right",
            Description = "Right, is used when Left is empty",
            Order = 20, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(true)]
        public override int? StyleRight { get; set; }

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