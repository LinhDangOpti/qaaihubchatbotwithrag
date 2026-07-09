using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;

namespace Ericsson.Core.Services.Interfaces
{
    public interface IMarketplaceService
    {
        /// <summary>
        /// Updates the product feature for a given marketplace product page.
        /// </summary>
        /// <param name="page">The marketplace product page.</param>
        /// <param name="product">The marketplace product being updated.</param>
        /// <param name="badges">A dictionary of badge view models.</param>
        void UpdateProductFeature(MarketplaceProductPage page, MarketplaceProduct product,
            Dictionary<string, BadgeViewModel> badges);

        /// <summary>
        /// Retrieves the marketplace features for a given filter.
        /// </summary>
        /// <param name="filters">The list of key-value pairs representing the filter criteria.</param>
        /// <returns>A list of MarketplaceFeature objects that match the specified filters.</returns>
        IList<MarketplaceFeature> GetMarketplaceFeaturesForFilter(List<KeyValuePair<string, string>> filters);

        /// <summary>
        /// Retrieves a list of all marketplace features.
        /// </summary>
        /// <returns>A list of MarketplaceFeature objects representing all the marketplace features.</returns>
        IList<MarketplaceFeature> GetAllMarketplaceFeatures();

        /// <summary>
        /// Deletes marketplace products from the system based on the provided pageIds.
        /// </summary>
        /// <param name="pageIds">A list of unique identifiers for the marketplace products to be deleted.</param>
        void DeleteMarketplaceProducts(List<int> pageIds);

        /// <summary>
        /// Deletes marketplace feature values.
        /// </summary>
        /// <param name="featureValues">The list of feature values to be deleted.</param>
        void DeleteMarketplaceFeatureValues(List<string> featureValues);

        /// <summary>
        /// Updates a marketplace feature.
        /// </summary>
        /// <param name="marketplaceFeature">The marketplace feature to be updated.</param>
        /// <returns>The updated marketplace feature.</returns>
        Task<MarketplaceFeature> UpdateMarketplaceFeature(MarketplaceFeature marketplaceFeature);

        /// <summary>
        /// Remove all data in custom tables of marketplace
        /// </summary>
        void ResetMarketplace();
    }
}