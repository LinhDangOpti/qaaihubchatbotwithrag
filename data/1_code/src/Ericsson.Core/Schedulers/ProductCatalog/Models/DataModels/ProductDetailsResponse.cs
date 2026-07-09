using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels
{
    /// <summary>
    /// Product catalog details api response
    /// </summary>
    public class ProductDetailsResponse
    {
        [JsonProperty("category")]
        public Product Product { get; set; }
    }
}