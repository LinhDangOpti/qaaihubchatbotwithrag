using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using EPiServer.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.WebApi.Models;
using EriDoc = Ericsson.Core.Models.Pages.ProductPageComponents.EriDoc;

namespace Ericsson.Core.Schedulers.ProductCatalog.Interfaces
{
    public interface IEriDocHelper
    {
        /// <summary>
        /// Get document detail and download file to store in blob storage
        /// </summary>
        /// <param name="page"></param>
        /// <param name="eriDoc"></param>
        /// <param name="errors"></param>
        EriDoc GetAndUpdateDocument(ProductPage page, EriDoc eriDoc, ConcurrentQueue<string> errors);

        /// <summary>
        /// Delete all unpublished document that downloaded before
        /// </summary>
        /// <param name="page"></param>
        void CleanUpProductAssetFolder(ProductPage page);

        /// <summary>
        /// Check change in document from Eridoc
        /// </summary>
        /// <param name="productPageFromDb">product page comes from DB</param>
        /// <param name="product">Product info comes from API</param>
        /// <returns></returns>
        bool HasAnyDocumentChanged(ProductPage productPageFromDb, Product product);

        /// <summary>
        /// Delete all document in product
        /// </summary>
        /// <param name="productPage"></param>
        void DeleteAllDocuments(ProductPage productPage);

        /// <summary>
        /// Find existing child folder in Eridoc folder.
        /// </summary>
        /// <param name="folderName"></param>
        /// <returns></returns>
        ContentReference GetStorageFolder(string folderName);

        /// <summary>
        /// Fetch Eridoc document and store it in specific folder
        /// </summary>
        /// <param name="documentNo"></param>
        /// <param name="revision"></param>
        /// <param name="savedFolder">where document is saved</param>
        /// <returns></returns>
        Task<Tuple<EriDoc, string, bool>> FetchDocument(string documentNo, EridocDownloadHistory revision, ContentReference savedFolder);

        /// <summary>
        /// Get API configuration based on service type
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        ApiConfiguration GetApiConfiguration(ApiServices serviceType);
    }
}