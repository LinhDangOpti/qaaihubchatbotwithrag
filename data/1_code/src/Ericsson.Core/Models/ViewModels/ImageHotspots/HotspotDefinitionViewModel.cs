#nullable enable
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.ImageHotspots
{
    public sealed class HotspotDefinitionViewModel
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Link { get; set; }
        public string? Color { get; set; }

        /// <summary>
        /// Responsive <img> tag.
        /// </summary>
        public ICollection<string> MediaHtmlMarkups { get; set; } = new List<string>();

        public ICollection<string> Organization { get; set; } = new HashSet<string>();
        public string? AltText { get; set; }
        public HotspotVideoDataViewModel? VideoData { get; set; }
    }
}