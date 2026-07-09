using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Service
{
    /// <summary>
    /// Product list in product catalog structure
    /// </summary>
    [JsonObject("Categories")]
    public class Products
    {
        [JsonProperty("categories")]
        public List<Product> ProductList { get; set; }
    }
}
