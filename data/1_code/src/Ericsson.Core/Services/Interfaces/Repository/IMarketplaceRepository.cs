using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface IMarketplaceRepository
    {
        /// <summary>
        /// Get all marketplace feature values from database
        /// </summary>
        /// <returns></returns>
        List<MarketplaceFeatureValue> GetAllMarketplaceFeatureValues();

        /// <summary>
        /// Insert new marketplace feature value into database
        /// </summary>
        /// <param name="featureValue"></param>
        /// <returns></returns>
        MarketplaceFeatureValue Insert(MarketplaceFeatureValue featureValue);

        /// <summary>
        /// Get all marketplace feature include marketplace feature values from database
        /// </summary>
        /// <returns></returns>
        List<MarketplaceFeature> GetAllMarketplaceFeaturesIncludeValues();

        /// <summary>
        /// Get all marketplace feature from database
        /// </summary>
        /// <returns></returns>
        List<MarketplaceFeature> GetAllMarketplaceFeatures();

        MarketplaceFeature Insert(MarketplaceFeature feature);

        MarketplaceProductFeatureValue GetProductFeatureValue(int pageId);

        Task DeleteProductFeaturesAsync(int pageId, List<int> featureValueIds);

        MarketplaceProductFeatureValue Insert(MarketplaceProductFeatureValue productFeatureValue);

        Task DeleteMarketplaceProducts(List<int> pageIds);

        Task DeleteMarketplaceFeatureValues(List<string> featureValues);

        Task<MarketplaceFeature> UpdateMarketplaceFeature(MarketplaceFeature marketplaceFeature);

        void ResetMarketplaceTables();
    }
}