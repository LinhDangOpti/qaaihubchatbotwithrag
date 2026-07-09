using EPiServer.Core;

namespace Ericsson.Core.Models.Interfaces
{
    /// <summary>
    /// Interface indicates that any inherited content type has the MainImage property. Validation should be placed on the type to ensure that AltText is mandatory when MainImage has been set.
    /// </summary>
    public interface IHasMainImage
    {
        /// <summary>
        /// Gets or sets the main image.
        /// </summary>
        /// <value>
        /// The main image.
        /// </value>
        ContentReference MainImage { get; set; }

        /// <summary>
        /// Gets or sets the alt text.
        /// </summary>
        /// <value>
        /// The alt text.
        /// </value>
        string AltText { get; set; }

        /// <summary>
        /// Gets or sets the image caption.
        /// </summary>
        /// <value>
        /// The image caption.
        /// </value>
        string ImageCaption { get; set; }
    }
}
