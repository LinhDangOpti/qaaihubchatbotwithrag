using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using Qbank.Connector.EpiCore.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles
{
    public class CarouselTile : IHasFallbackImageAltText
    {
        [SelectOne(SelectionFactoryType = typeof(CarouselTileThemeColorSelectionFactory))]
        [Display(Name = "/contenttypes/CarouselTile/properties/Theme/caption")]
        public virtual string Theme { get; set; }

        [Display(Name = "/contenttypes/CarouselTile/properties/Heading/caption")]
        public virtual string Heading { get; set; }

        [UIHint(UIHint.Textarea)]
        [Display(Name = "/contenttypes/CarouselTile/properties/Text/caption")]
        public virtual string Text { get; set; }

        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "/contenttypes/CarouselTile/properties/Image/caption")]
        public virtual ContentReference Image { get; set; }

        [StringLength(250)]
        [Display(Name = "/contenttypes/CarouselTile/properties/ImageAltText/caption")]
        [UIHint("LargeTextBox")]
        public virtual string ImageAltText { get; set; }

        [JsonConverter(typeof(UrlConverter))]
        [Display(Name = "/contenttypes/CarouselTile/properties/Button/caption")]
        [UIHint(CustomUrlPropertyAutoMapExternalContent.UrlPropertyAutoMapExternalContentHint)]
        public virtual Url Button { get; set; }

        [StringLength(35)]
        [Display(Name = "/contenttypes/CarouselTile/properties/ButtonText/caption")]
        public virtual string ButtonText { get; set; }

        [ScaffoldColumn(false)]
        public bool HasImage => !ContentReference.IsNullOrEmpty(Image);

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.Image;
        }

        [ScaffoldColumn(false)]
        public bool ImageCropOneOne => IsImageCropOneOne();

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

        private bool IsImageCropOneOne()
        {
            if (ContentReference.IsNullOrEmpty(Image))
                return false;

            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();

            var iQBankEpiMedia = contentLoader.Get<IQBankEpiMedia>(Image);
            
            if (iQBankEpiMedia is MyQbankMedia myQbankMedia)
                return myQbankMedia.IsCroppedOneOne;
            
            return false;
        }

    }
}