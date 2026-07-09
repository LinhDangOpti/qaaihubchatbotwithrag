using System.Collections.Generic;

namespace Ericsson.Configuration.ResponsiveImages
{
    /// <inheritdoc />
    /// <summary>
    /// An image type which specifies image width, height, hdpi quality and desktop quality.
    /// This parameter will be used to scale images accordingly.
    /// </summary>
    public class ImageTypeElement
    {
        public string Name { get; set; }

        public int AspectWidth { get; set; }

        public int AspectHeight { get; set; }

        public int FixedHeight { get; set; }

        public ICollection<ViewportElement> Viewports { get; set; }

        public ImageTypeElement()
        {
            Viewports = new HashSet<ViewportElement>();
        }
    }
}