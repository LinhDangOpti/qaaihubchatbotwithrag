using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Core;
using EPiServer.Web;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Properties.PropertyLists.CarouselHeroTiles
{
    public class CarouselHeroTile : IHasFallbackImageAltText
    {
        [Required]
        [Display(Name = "/contenttypes/CarouselHeroTile/properties/Heading/caption")]
        public virtual string Heading { get; set; }

        [UIHint(UIHint.Textarea)]
        [Display(Name = "/contenttypes/CarouselHeroTile/properties/Text/caption")]
        public virtual string Text { get; set; }

        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "/contenttypes/CarouselHeroTile/properties/Image/caption", Description = "/contenttypes/CarouselHeroTile/properties/Image/help")]
        public virtual ContentReference Image { get; set; }

        [StringLength(250)]
        [UIHint("LargeTextBox")]
        [Display(Name = "/contenttypes/CarouselHeroTile/properties/ImageAltText/caption", Description = "/contenttypes/CarouselHeroTile/properties/ImageAltText/help")]
        public virtual string ImageAltText { get; set; }

        [JsonConverter(typeof(UrlConverter))]
        [Display(Name = "/contenttypes/CarouselHeroTile/properties/Button/caption")]
        public virtual Url Button { get; set; }

        [StringLength(35)]
        [Display(Name = "/contenttypes/CarouselHeroTile/properties/ButtonText/caption")]
        public virtual string ButtonText { get; set; }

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
