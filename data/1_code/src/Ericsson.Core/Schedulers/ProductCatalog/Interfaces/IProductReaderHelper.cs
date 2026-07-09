using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;
using System.Threading.Tasks;
using Ericsson.Core.Business;
using Ericsson.Core.WebApi.Models;

namespace Ericsson.Core.Schedulers.ProductCatalog.Interfaces
{
    /// <summary>
    /// Helper for reading product catalog structure and detail api and convert it into model
    /// </summary>
    public interface IProductReaderHelper
    {
        /// <summary>
        /// read product catalog structure api and convert it into model
        /// </summary>
        /// <returns></returns>
        Task<ProductStructureResponse> ReadProductStructure();
        /// <summary>
        /// read product catalog detail api and convert it into model
        /// </summary>
        /// <returns></returns>
        Task<ProductDetailsResponse> ReadProductDetails(string productCode);

        /// <summary>
        /// Get the API configuration for a specific service type.
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        ApiConfiguration GetApiConfiguration(ApiServices serviceType);
    }
}
