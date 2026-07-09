using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.ProductCatalog.Interfaces
{
    /// <summary>
    /// Search helpers to search product pages
    /// </summary>
    public interface IProductSearchHelper
    {
        /// <summary>
        /// Get all product pages under specific container
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        List<ProductPage> GetAllProductPages(ContentReference container);
        /// <summary>
        /// get specific product page under container by product code
        /// </summary>
        /// <param name="container"></param>
        /// <param name="productCode"></param>
        /// <returns></returns>
        ProductPage GetProductPageByCode(ContentReference container, string productCode);
    }
}
