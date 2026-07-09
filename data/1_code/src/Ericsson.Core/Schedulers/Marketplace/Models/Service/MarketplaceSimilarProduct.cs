using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class MarketplaceSimilarProduct
    {
        public ICollection<MarketplaceSimilarProductItem> Products { get; set; }
    }
}