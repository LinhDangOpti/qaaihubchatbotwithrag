namespace Ericsson.Core.Models.ViewModels
{
    public class ResponsiveCarouselHeroImage
    {
        public ResponsiveImageData ResponsiveImageData { get; set; }

        public ResponsiveCarouselHeroImage()
        {
        }

        public ResponsiveCarouselHeroImage(ResponsiveImageData responsiveImageData)
        {
            ResponsiveImageData = responsiveImageData;
        }
    }
}