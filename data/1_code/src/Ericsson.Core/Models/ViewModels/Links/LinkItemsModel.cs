using System.Collections.Generic;
using System.Linq;
using EPiServer.SpecializedProperties;

namespace Ericsson.Core.Models.ViewModels.Links
{
    public class LinkItemsModel
    {
        public LinkItemsModel()
        {
            Items = Enumerable.Empty<LinkItem>();
        }

        public string Heading { get; set; }
        public IEnumerable<LinkItem> Items { get; set; }
    }
}
