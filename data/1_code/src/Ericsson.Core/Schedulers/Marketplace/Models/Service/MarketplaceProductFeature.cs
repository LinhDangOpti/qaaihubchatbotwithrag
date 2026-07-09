using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class MarketplaceProductFeature
    {
        public List<OtherFeature> OtherFeatures { get; set; }

        public List<ProductInformation> ProductInformation { get; set; }
    }
}