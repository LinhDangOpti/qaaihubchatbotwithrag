using System.Collections.Concurrent;
using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface IMarketplaceProductDeleteHelper
    {
        /// <summary>
        /// Deletes unapproved products from the specified page container in the marketplace.
        /// </summary>
        /// <param name="unapprovedProducts">A list of unapproved products to be deleted.</param>
        /// <param name="pageContainer">The page container where the products are located.</param>
        /// <param name="deletedPages">A concurrent queue to store the paths of deleted pages.</param>
        /// <param name="errors">A concurrent queue to store any errors encountered during deletion.</param>
        void DeleteUnApprovedProducts(List<MarketplaceProduct> unapprovedProducts, ContentReference pageContainer,
            ConcurrentQueue<string> deletedPages, ConcurrentQueue<string> errors);
    }
}