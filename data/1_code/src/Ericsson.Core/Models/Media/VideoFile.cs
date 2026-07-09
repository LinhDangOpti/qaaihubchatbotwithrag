using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(GUID = "85468104-E06F-47E5-A317-FC9B83D3CBA6", DisplayName = "Video file", 
        Description = "Video media type as flv, mp4, webm", GroupName = TypeGroupNames.Default)]
    [MediaDescriptor(ExtensionString = "flv,mp4,webm,mp3")]
    public class VideoFile : VideoData, IIndexingDisable
    {
        /// <summary>
        /// Gets or sets the copyright.
        /// </summary>
        [Display(Name = "Copyright", Order = 10, GroupName = TabGroupNames.Content)]
        public virtual string Copyright { get; set; }

        /// <summary>
        /// Gets or sets the URL to the preview image.
        /// </summary>
        [Display(Name = "Preview image", Order = 20, GroupName = TabGroupNames.Content)]
        [UIHint(UIHint.Image)]
        public virtual ContentReference PreviewImage { get; set; }

        [Display(Name = "Noindex", Description = "Mark to set X-Robots-Tag header with noindex",
            Order = 60, GroupName = TabGroupNames.Settings)]
        public virtual bool IndexingDisabled { get; set; }
    }
}