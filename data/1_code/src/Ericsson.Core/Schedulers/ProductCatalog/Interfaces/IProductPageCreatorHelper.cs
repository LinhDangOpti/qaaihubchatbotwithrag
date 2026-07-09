using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using ProductPageComponents=Ericsson.Core.Models.Pages.ProductPageComponents;

namespace Ericsson.Core.Schedulers.ProductCatalog.Interfaces
{
    public interface IProductPageCreatorHelper
    {
        /// <summary>
        /// Check if page needs to be updated or newly created
        /// </summary>
        /// <param name="categoryPage"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="existingProductPageFromDb"></param>
        /// <param name="parentPage"></param>
        /// <param name="portfolioTag"></param>
        /// <param name="categoryTags"></param>
        /// <param name="importedPages"></param>
        /// <param name="errors"></param>
        /// <param name="changeStatus"></param>
        /// <param name="updatedPages"></param>
        /// <param name="importedProducts"></param>
        /// <param name="upsertedRAppProductCodes"></param>
        ContentReference CreateOrUpdateProductPage(Product categoryPage, CancellationToken cancellationToken,
            ProductPage existingProductPageFromDb,
            ContentReference parentPage, PageReference portfolioTag, List<TagPage> categoryTags,
            ConcurrentQueue<string> importedPages,
            ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<ProductPage> importedProducts,
            ConcurrentDictionary<string, bool> upsertedRAppProductCodes);

        /// <summary>
        /// Create or update page in epi
        /// </summary>
        /// <param name="product"></param>
        /// <param name="page"></param>
        /// <param name="portfolioTag"></param>
        /// <param name="categoryTags"></param>
        /// <param name="importedPages"></param>
        /// <param name="errors"></param>
        /// <param name="changeStatus"></param>
        /// <param name="updatedPages"></param>
        /// <param name="importedProducts"></param>
        /// <param name="isPageExists"></param>
        ContentReference CreateOrUpdateProductPage(Product product, ProductPage page,
            PageReference portfolioTag, List<TagPage> categoryTags,
            ConcurrentQueue<string> importedPages, ConcurrentQueue<string> errors, Action<string> changeStatus,
            ConcurrentQueue<string> updatedPages, ConcurrentBag<ProductPage> importedProducts, bool isPageExists);

        /// <summary>
        /// Converts Json Links object to Product page link model
        /// </summary>
        /// <param name="links"></param>
        /// <returns></returns>
        List<ProductPageComponents.Link> ConvertToProductPageLinks(List<Link> links);

        /// <summary>
        /// Converts Json Benefit object to Product page benefit model
        /// </summary>
        /// <param name="benefits"></param>
        /// <returns></returns>
        List<ProductPageComponents.Benefit> ConvertToProductPageBenefits(List<Benefit> benefits);

        /// <summary>
        /// Converts Json custom tabs object to Product page custom tabs model
        /// </summary>
        /// <param name="tabs"></param>
        /// <returns></returns>
        List<ProductPageComponents.CustomTab> ConvertToProductPageCustomTabs(List<CustomTab> tabs);

        /// <summary>
        /// Converts Json highlights object to Product page highlights model
        /// </summary>
        /// <param name="highlights"></param>
        /// <returns></returns>
        List<ProductPageComponents.Highlight> ConvertToProductPageHighlights(List<Highlight> highlights);

        /// <summary>
        /// Converts Json HighlightType object to Product page HighlightType model
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        List<ProductPageComponents.HighlightType> ConvertToProductPageHighlightType(List<HighlightType> types);

        /// <summary>
        /// Perform the post import process (setting up canonical links, sort order, etc).
        /// </summary>
        /// <param name="productStructure">The product structure.</param>
        /// <param name="allProductPagesInDb">All product pages in the database.</param>
        void PostImportProcess(List<Product> productStructure, List<ProductPage> allProductPagesInDb);

        /// <summary>Sets the content type tag for all product pages.</summary>
        /// <param name="productPagesWithoutContentType">All product pages in database which don't have content type tag.</param>
        /// <param name="settingsPage">The settings page.</param>
        void SetContentTypeTag(List<ProductPage> productPagesWithoutContentType, SiteSettingsPage settingsPage);

        /// <summary>
        /// setting up canonical links.
        /// </summary>
        /// <param name="allProductPagesInDb">All product pages in the database.</param>
        void UpdateCanonicalLinks(List<ProductPage> allProductPagesInDb);
    }
}