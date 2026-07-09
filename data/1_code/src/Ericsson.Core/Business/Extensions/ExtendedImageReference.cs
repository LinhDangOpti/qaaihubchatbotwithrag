using EPiServer.Core;

namespace Ericsson.Core.Business.Extensions
{
    /// <summary>
    /// Extension of image reference. It contains some required attributes for an image like alt text, tile, listing heading.
    /// </summary>
    public class ExtendedImageReference
    {
        public ContentReference ContentLink { get; set; }
        public string AltText { get; set; }
        public string ListingHeading { get; set; }
        public string Title { get; set; }

        public ExtendedImageReference(ContentReference contentLink, string altText, string listingHeading = null, string title = null)
        {
            ContentLink = contentLink;
            AltText = altText;
            ListingHeading = listingHeading;
            Title = title;
        }
    }
}