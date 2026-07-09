using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels
{
    public class ProductStructureResponse
    {
        [JsonProperty("categories")]
        public List<Product> Products { get; set; }        
    }
}
