using System;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class MarketplaceCategory
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedTime { get; set; }

        public List<MarketplaceCategory> ParentCategories { get; set; }

        public List<MarketplaceCategory> SubCategories { get; set; }
    }
}