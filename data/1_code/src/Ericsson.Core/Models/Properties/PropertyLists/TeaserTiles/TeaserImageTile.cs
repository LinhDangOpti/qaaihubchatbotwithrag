using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Core;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;

namespace Ericsson.Core.Models.Properties.PropertyLists.TeaserTiles
{
    public class TeaserImageTile : IHasFallbackImageAltText
    {
        [Display(Name = "/contenttypes/TeaserImageTile/properties/Heading/caption")]
        [UIHint("LargeTextBox")]
        public virtual string Heading { get; set; }

        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "/contenttypes/TeaserImageTile/properties/Image/caption",
            Description = "/contenttypes/TeaserImageTile/properties/Image/help")]
        public virtual ContentReference Image { get; set; }

        [UIHint("LargeTextBox")]
        [Display(Name = "/contenttypes/TeaserImageTile/properties/ImageAltText/caption",
            Description = "/contenttypes/TeaserImageTile/properties/ImageAltText/help")]
        public virtual string ImageAltText { get; set; }

        [Display(Name = "/contenttypes/TeaserImageTile/properties/Link/caption")]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [JsonConverter(typeof(UrlConverter))]
        public virtual Url Link { get; set; }

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.Image;
        }

        public bool NeedsFallbackAltText()
        {
            return string.IsNullOrWhiteSpace(this.ImageAltText);
        }

        public void SetFallbackImageAltText(string altText)
        {
            if (this.NeedsFallbackAltText())
            {
                this.ImageAltText = altText;
            }
        }
    }
}
