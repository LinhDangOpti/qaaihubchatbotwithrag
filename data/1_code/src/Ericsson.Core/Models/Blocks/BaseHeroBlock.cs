using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Models.Interfaces;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Factories;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks
{
    /// <summary>
    /// Base class for all hero blocks
    /// </summary>
    public class BaseHeroBlock : SiteBlockData, IHeroSectionItem, IHasFallbackImageAltText
    {
        [Required]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content,
            Description = "Short capturing heading - mandatory to add. Recommended length, max 40 characters.")]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Display(Name = "Background image", Order = 160, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference BackgroundImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 165, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 200)]
        [SelectOne(SelectionFactoryType = typeof(HeroThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string Theme { get; set; }

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.BackgroundImage;
        }

        public bool NeedsFallbackAltText()
        {
            return string.IsNullOrWhiteSpace(this.AltText);
        }

        public void SetFallbackImageAltText(string altText)
        {
            if (this.NeedsFallbackAltText())
            {
                this.AltText = altText;
            }
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            Theme = HeroTheme.Dark;
            base.SetDefaultValues(contentType);
        }
    }
}