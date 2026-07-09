using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Repository
{
    public class MarketplaceRepository : IMarketplaceRepository
    {
        private readonly EriDbContext _context;

        public MarketplaceRepository(EriDbContext context)
        {
            _context = context;
        }

        public MarketplaceProductFeatureValue GetProductFeatureValue(int pageId)
        {
            var result = from pfv in _context.MarketplaceProductFeatureValues.AsQueryable()
                         join fv in _context.MarketplaceFeatureValues.AsQueryable() on pfv.MarketplaceFeatureValueId equals fv.Id
                         join fea in _context.MarketplaceFeatures.AsQueryable() on fv.MarketplaceFeatureId equals fea.Id
                         where pfv.ProductPageId == pageId
                         select new
                         {
                             MarketplaceProductFeatureValueId = pfv.Id,
                             pfv.ProductPageId,
                             MarketplaceFeatureValueId = fv.Id,
                             MarketplaceFeatureValue = fv.Value,
                             MarketplaceFeatureName = fea.Name,
                             MarketplaceFeatureId = fea.Id
                         };

            if (result.Any())
            {
                var productFeatureValue = new MarketplaceProductFeatureValue
                {
                    MarketplaceFeatureValues = new List<MarketplaceFeatureValue>()
                };

                foreach (var item in result)
                {
                    productFeatureValue.Id = item.MarketplaceProductFeatureValueId;
                    productFeatureValue.ProductPageId = item.ProductPageId;

                    productFeatureValue.MarketplaceFeatureValues.Add(new MarketplaceFeatureValue
                    {
                        Id = item.MarketplaceFeatureValueId,
                        Value = item.MarketplaceFeatureValue,
                        MarketplaceFeature = new MarketplaceFeature
                        {
                            Id = item.MarketplaceFeatureId,
                            Name = item.MarketplaceFeatureName
                        }
                    });
                }

                return productFeatureValue;
            }

            return null;
        }

        public List<MarketplaceFeatureValue> GetAllMarketplaceFeatureValues()
        {
            return _context.MarketplaceFeatureValues.Include(x => x.MarketplaceFeature).ToList();
        }

        public List<MarketplaceFeature> GetAllMarketplaceFeaturesIncludeValues()
        {
            List<MarketplaceFeature> features = new List<MarketplaceFeature>();

            var result = (from feature in _context.MarketplaceFeatures.AsQueryable()
                          join featureValue in _context.MarketplaceFeatureValues.AsQueryable() on feature.Id equals featureValue
                              .MarketplaceFeatureId
                          select new
                          {
                              FeatureId = feature.Id,
                              FeatureName = feature.Name,
                              FeatureOrder = feature.Order,
                              feature.InactiveCategories,
                              FeatureDisplayName = feature.DisplayName,
                              FeatureValueId = featureValue.Id,
                              FeatureValue = featureValue.Value
                          })
                .ToList()
                .GroupBy(u => u.FeatureId)
                .Select(grp => grp.ToList())
                .ToList();

            foreach (var item in result)
            {
                var feature = new MarketplaceFeature
                {
                    Id = item[0].FeatureId,
                    Name = item[0].FeatureName,
                    Order = item[0].FeatureOrder,
                    InactiveCategories = item[0].InactiveCategories,
                    DisplayName = item[0].FeatureDisplayName,
                    MarketplaceFeatureValues = new List<MarketplaceFeatureValue>()
                };

                foreach (var value in item)
                {
                    feature.MarketplaceFeatureValues.Add(new MarketplaceFeatureValue
                    {
                        Id = value.FeatureValueId,
                        Value = value.FeatureValue,
                    });
                }

                feature.MarketplaceFeatureValues = feature.MarketplaceFeatureValues.OrderBy(i => i.Value).ToList();

                features.Add(feature);
            }

            return features.OrderBy(i => i.Order).ToList();
        }

        public List<MarketplaceFeature> GetAllMarketplaceFeatures()
        {
            return _context.MarketplaceFeatures.ToList();
        }

        public async Task DeleteProductFeaturesAsync(int pageId, List<int> featureValueIds)
        {
            var command =
                $"DELETE FROM [eri].[MarketplaceProductFeatureValue] WHERE [ProductPageId] = {pageId} AND [MarketplaceFeatureValueId] IN ({string.Join(",", featureValueIds)})";

            await _context.Database.ExecuteSqlRawAsync(command);
        }

        public MarketplaceFeatureValue Insert(MarketplaceFeatureValue featureValue)
        {
            _context.MarketplaceFeatureValues.Add(featureValue);

            _context.SaveChanges();

            return featureValue;
        }

        public MarketplaceFeature Insert(MarketplaceFeature feature)
        {
            _context.MarketplaceFeatures.Add(feature);

            _context.SaveChanges();

            return feature;
        }

        public MarketplaceProductFeatureValue Insert(MarketplaceProductFeatureValue productFeatureValue)
        {
            _context.MarketplaceProductFeatureValues.Add(productFeatureValue);

            _context.SaveChanges();

            return productFeatureValue;
        }

        public async Task DeleteMarketplaceProducts(List<int> pageIds)
        {
            //delete records in MarketplaceProductFeatureValues table
            var deletingRecords =
                _context.MarketplaceProductFeatureValues.AsQueryable().Where(i => pageIds.All(e => e == i.ProductPageId)).ToList();

            _context.MarketplaceProductFeatureValues.RemoveRange(deletingRecords);

            //delete records in MarketplaceFeatureValues that doesn't has any products
            var emptyFeatureValues = _context.MarketplaceFeatureValues.AsQueryable().Where(i =>
                _context.MarketplaceProductFeatureValues.All(j => j.MarketplaceFeatureValueId != i.Id));

            _context.MarketplaceFeatureValues.RemoveRange(emptyFeatureValues);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteMarketplaceFeatureValues(List<string> featureValues)
        {
            var deletingFeatureValueIds = _context.MarketplaceFeatureValues.AsQueryable().Where(i => featureValues.All(j => j.Equals(i.Value)))
                .Select(i => i.Id).ToList();

            if (deletingFeatureValueIds.Any())
            {
                //delete records in MarketplaceProductFeatureValues table
                _context.MarketplaceProductFeatureValues.RemoveRange(
                    _context.MarketplaceProductFeatureValues.AsQueryable().Where(i =>
                        deletingFeatureValueIds.All(j => j == i.MarketplaceFeatureValueId)));

                //delete records in MarketplaceFeatureValues
                _context.MarketplaceFeatureValues.RemoveRange(
                    _context.MarketplaceFeatureValues.AsQueryable().Where(i => deletingFeatureValueIds.All(j => j == i.Id)));

                await _context.SaveChangesAsync();
            }
        }

        public async Task<MarketplaceFeature> UpdateMarketplaceFeature(MarketplaceFeature marketplaceFeature)
        {
            var existingItem = _context.MarketplaceFeatures.FirstOrDefault(i => i.Id == marketplaceFeature.Id);

            if (existingItem != null)
            {
                existingItem.Order = marketplaceFeature.Order;
                existingItem.InactiveCategories = marketplaceFeature.InactiveCategories;
                existingItem.DisplayOption = marketplaceFeature.DisplayOption;
                existingItem.DisplayName = marketplaceFeature.DisplayName;

                _context.MarketplaceFeatures.Update(existingItem);

                await _context.SaveChangesAsync();
            }

            return existingItem;
        }

        public void ResetMarketplaceTables()
        {
            _context.Database.ExecuteSqlRaw("EXEC Ericsson_MarketplaceResetTables");
        }
    }
}