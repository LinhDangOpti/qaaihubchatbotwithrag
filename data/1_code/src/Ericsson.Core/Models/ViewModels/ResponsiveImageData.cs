using EPiServer.Core;
using Ericsson.Configuration.ResponsiveImages;
using Ericsson.Core.Models.ViewModels.ImageHotspots;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels
{
    /// <summary>
    /// Model class for Responsive Image rendering. This class need to be populated first, then passed to ResponsiveImage html helper to render the html markup.
    /// </summary>
    public class ResponsiveImageData
    {
        public string ImageTypeName { get; set; }
        public ImageTypeElement ImageType { get; set; }

        public bool AlwaysShow { get; set; }
        public string Alt { get; set; }
        public string Title { get; set; }
        public string Path { get; set; }

        public ContentReference Image { get; set; }

        public string CssClass { get; set; }
        public string PropertyName { get; set; }
        public string Itemprop { get; set; }
        public string Copyright { get; set; }

        public int OriginalWidth { get; set; }

        public int OriginalHeight { get; set; }

        /// <summary>Gets or sets the desktop viewport modifier (some image is displaying at 100% in tablet and mobile, but only 50% block width in desktop). In this case, pass 0.5 into this modifier.</summary>
        /// <value>The desktop viewport modifier.</value>
        public double DesktopViewportModifier { get; set; }
        
        public bool IsAnimated { get; set; }

        public ICollection<HotspotInfoViewModel> HotspotInfoViewModels { get; set; } = new HashSet<HotspotInfoViewModel>();

        public ARIA ARIA { get; set; }
        
        public bool IsAiGenerated { get; set; }
    }

    /// <summary>
    /// Store attributes of Accessible Rich Internet Applications (ARIA)
    /// </summary>
    public class ARIA
    {
        public string DescribedBy { get; set; }
    }
}