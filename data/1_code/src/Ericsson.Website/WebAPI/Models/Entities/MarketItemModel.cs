using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models.Entities
{
    public class MarketItemModel
    {
        public string MarketName { get; set; }

        public string MarketIdentifier { get; set; }

        public string Id { get; set; }

        public bool IsGlobalMarket { get; set; }

        public List<LinkItemModel> SiteLinks { get; set; }

        public LinkItemModel LocationLink { get; set; }
    }
}