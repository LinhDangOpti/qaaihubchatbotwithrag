using System;
using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.ViewModels.Links;

namespace Ericsson.Core.Models.ViewModels.Blocks.TileTeasers
{
    public class TeaserItemModel
    {
        public ContentReference ContentId { get; set; }

        public string TeaserId { get; set; }

        public string Headline { get; set; }

        public ContentReference ImageLink { get; set; }

        [Obsolete("Use ImageLink instead")]
        public ResponsiveImageData ImageData { get; set; }

        public string Preamble { get; set; }

        public string ContentType { get; set; }

        public LinkItemsModel CategoryTags { get; set; }

        public DateTime PublishDate { get; set; }

        public IEnumerable<string> AuthorNames { get; set; }

        public IEnumerable<string> HashTags { get; set; }

        public string SearchPageUrl { get; set; }
    }
}