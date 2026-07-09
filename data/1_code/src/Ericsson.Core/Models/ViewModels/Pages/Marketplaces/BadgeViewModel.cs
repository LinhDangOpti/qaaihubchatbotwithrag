using System;

namespace Ericsson.Core.Models.ViewModels.Pages.Marketplaces
{
    public class BadgeViewModel
    {
        public string Name { get; set; }

        public string Id { get; set; }

        public Uri Icon { get; set; }

        public Uri Image { get; set; }

        public string AltText { get; set; }

        public string Tooltip { get; set; }

        public int ContentLinkId { get; set; }

        public DateTime LastUpdatedDate { get; set; }

        public int Weight { get; set; }
    }
}