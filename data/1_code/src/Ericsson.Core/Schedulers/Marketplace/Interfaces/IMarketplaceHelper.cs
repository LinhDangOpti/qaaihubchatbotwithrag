using System;
using System.Threading.Tasks;
using EPiServer.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Schedulers.Marketplace.Models.DataModels;
using Ericsson.Core.WebApi.Models;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface IMarketplaceHelper
    {
        /// <summary>
        /// Reads the partner list based on the specified parameters.
        /// </summary>
        /// <param name="updatedFrom">The minimum date and time when a partner was last updated.</param>
        /// <param name="currentPage">The current page number.</param>
        /// <param name="itemsPerPage">The number of items to display per page.</param>
        /// <returns>A Task representing the asynchronous operation. The result contains a PartnerListResponse object that contains the partner list.</returns>
        Task<PartnerListResponse> ReadPartnerList(DateTime updatedFrom, int currentPage, int itemsPerPage);

        /// <summary>
        /// Reads the product list from the marketplace from API.
        /// </summary>
        /// <param name="updatedFrom">The date from which to fetch updated products.</param>
        /// <param name="currentPage">The current page of the product list.</param>
        /// <param name="itemsPerPage">The number of items to display per page.</param>
        /// <returns>Returns a task that represents the asynchronous operation. The task result contains the marketplace product list response.</returns>
        Task<MarketplaceProductListResponse> ReadProductList(DateTime updatedFrom, int currentPage, int itemsPerPage);

        /// <summary>
        /// Reads the list of marketplace categories from API.
        /// </summary>
        /// <param name="updatedFrom">The start date and time for retrieving updated categories.</param>
        /// <param name="currentPage">The current page number of the category list.</param>
        /// <param name="itemsPerPage">The number of items to return per page.</param>
        /// <returns>The task that represents the asynchronous operation, containing the marketplace category list response.</returns>
        Task<MarketplaceCategoryListResponse> ReadCategoryList(DateTime updatedFrom, int currentPage, int itemsPerPage);

        /// <summary>
        /// Sends a request for a quote to partner via API.
        /// </summary>
        /// <param name="input">The input information for the request quote such as: name, email and message</param>
        /// <returns>A task representing the asynchronous operation. The result of the task is a MarketplaceRequestQuoteOutput object.</returns>
        Task<MarketplaceRequestQuoteOutput> SendRequestQuoteAsync(MarketplaceRequestQuoteInput input);

        /// <summary>
        /// Create checksum from object to compare data
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="obj">The object used to generate the checksum.</param>
        /// <returns>A string representing the checksum of the object.</returns>
        string CreateChecksumFromObject<T>(T obj);

        /// <summary>
        /// Create a placeholder page to store all product & partner page into it
        /// </summary>
        /// <param name="parentPage">A marketplace start page</param>
        /// <param name="pageName">A name of placeholder page that will be created</param>
        /// <returns></returns>
        ContentReference CreatePlaceholderContainerPage(PageReference parentPage, string pageName);

        /// <summary>
        /// Get API configuration based on the service type.
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        ApiConfiguration GetApiConfiguration(ApiServices serviceType);
    }
}