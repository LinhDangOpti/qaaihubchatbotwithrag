using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace Ericsson.Core.Schedulers.ProductCatalog.Interfaces
{
    /// <summary>
    /// The interface for helper class which provides method to read Product Catelog and deserialize it to a strong typed model.
    /// </summary>
    public interface IProductImportHelper
    {
        /// <summary>
        /// Import Products from Product Catalog apis
        /// </summary>
        /// <param name="cancellationTokenSource"></param>
        /// <param name="onStatusChanged"></param>
        /// <param name="importedPages"></param>
        /// <param name="errors"></param>
        /// <param name="warningMessages"></param>
        /// <param name="deletedPages"></param>
        /// <param name="importedProductPages"></param>
        void ImportFromProductCatalog(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors,ConcurrentQueue<string> warningMessages, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<ProductPage> importedProductPages);

        /// <summary>
        /// Traverse through child pages and create/update products 
        /// </summary>
        /// <param name="portfolioTag"></param>
        /// <param name="categoryTags"></param>
        /// <param name="cancellationTokenSource"></param>
        /// <param name="onStatusChanged"></param>
        /// <param name="importedPages"></param>
        /// <param name="errors"></param>
        /// <param name="warningMessages"></param>
        /// <param name="deletedPages"></param>
        /// <param name="productsUpdated"></param>
        /// <param name="importedProductPages"></param>
        /// <param name="product"></param>
        /// <param name="productStructure"></param>
        /// <param name="parentPage"></param>
        void TraverseChildPages(PageReference portfolioTag, List<TagPage> categoryTags, CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> warningMessages, ConcurrentQueue<string> deletedPages,
            ConcurrentQueue<string> productsUpdated, ConcurrentBag<ProductPage> importedProductPages,
            Product product, List<Product> productStructure, ContentReference parentPage, 
            ConcurrentDictionary<string, bool> upsertedProductCodes);

        /// <summary>
        /// Get product details via API, after that create or update page data
        /// </summary>
        /// <param name="cancellationTokenSource"></param>
        /// <param name="onStatusChanged"></param>
        /// <param name="importedPages"></param>
        /// <param name="errors"></param>
        /// <param name="warningMessages"></param>
        /// <param name="deletedPages"></param>
        /// <param name="productsUpdated"></param>
        /// <param name="importedProductPages"></param>
        /// <param name="product"></param>
        /// <param name="parentPageLink"></param>
        /// <param name="portfolioTag"></param>
        /// <param name="categoryTags"></param>
        /// <returns></returns>
        ContentReference ImportSingleProduct(CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors,
            ConcurrentQueue<string> warningMessages,
            ConcurrentQueue<string> deletedPages,
            ConcurrentQueue<string> productsUpdated, ConcurrentBag<ProductPage> importedProductPages, Product product,
            Product? parent, ContentReference parentPageLink, PageReference portfolioTag, List<TagPage> categoryTags,
            ConcurrentDictionary<string, bool> upsertedProductCodes);

        /// <summary>
        /// Create Whole structure of product from product structure api and detail api
        /// </summary>
        /// <param name="CompleteProduct"></param>
        /// <param name="productDetail"></param>
        /// <returns></returns>
        Product SetProductProperties(Product CompleteProduct, Product productDetail);
    }
}
