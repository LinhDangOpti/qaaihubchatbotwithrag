using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EPiServer;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using MarketplaceProductFeature = Ericsson.Core.Models.Properties.PropertyLists.MarketplaceProductFeatures.MarketplaceProductFeature;

namespace Ericsson.Core.Services.Implementations
{
    public class MarketplaceService : IMarketplaceService
    {
        private readonly IMarketplaceRepository _marketplaceRepository;
        private readonly IContentRepository _contentRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly IMarketplaceBadgeService _badgeService;

        public MarketplaceService(IMarketplaceRepository marketplaceRepository,
            IContentRepository contentRepository,
            ISettingRepository settingRepository,
            IMarketplaceBadgeService badgeService)
        {
            _marketplaceRepository = marketplaceRepository;
            _contentRepository = contentRepository;
            _settingRepository = settingRepository;
            _badgeService = badgeService;
        }

        public void UpdateProductFeature(MarketplaceProductPage page, MarketplaceProduct product, Dictionary<string, BadgeViewModel> badges)
        {
            //Because product filter can search product type in product information. So pick product type from product information
            //and save it as product feature. 
            if (page.ProductInformation != null)
            {
                //Product type
                var productType = page.ProductInformation.FirstOrDefault(i =>
                    i.Name.Equals(MarketplaceConstant.ProductTypeName, StringComparison.OrdinalIgnoreCase));

                if (productType != null)
                {
                    page.ProductFeatures.Add(new MarketplaceProductFeature
                    {
                        Value = productType.Value,
                        Name = productType.Name
                    });
                }

                //Product category
                var productCategory = page.ProductInformation.FirstOrDefault(i =>
                    i.Name.Equals(MarketplaceConstant.ProductCategoryName, StringComparison.OrdinalIgnoreCase));

                if (productCategory != null)
                {
                    page.ProductFeatures.Add(new MarketplaceProductFeature
                    {
                        Value = productCategory.Value,
                        Name = productCategory.Name
                    });
                }

            }

            //Add company into feature tables (these values are used in marketplace filter dropdown)
            if (!string.IsNullOrEmpty(page.CompanyName))
            {
                page.ProductFeatures.Add(new MarketplaceProductFeature
                {
                    Value = page.CompanyName,
                    Name = MarketplaceConstant.CompanyFilterName
                });
            }

            //Add badges into feature tables (these values are used in marketplace filter dropdown)
            if (page.BadgeIds != null && page.BadgeIds.Any())
            {
                var relatedBadges = badges.Where(i => page.BadgeIds.Any(j => j.Equals(i.Key))).ToList();

                foreach (var badge in relatedBadges)
                {
                    page.ProductFeatures.Add(new MarketplaceProductFeature
                    {
                        Value = badge.Value.Name,
                        Name = MarketplaceConstant.BadgeFilterName
                    });
                }
            }

            //Get all records from db first
            var allFeatureValuesFromDb = _marketplaceRepository.GetAllMarketplaceFeatureValues();

            var allFeaturesFromDb = _marketplaceRepository.GetAllMarketplaceFeaturesIncludeValues();

            var productFeatureValueFromDb = _marketplaceRepository.GetProductFeatureValue(page.ContentLink.ID) ?? new MarketplaceProductFeatureValue
            {
                ProductPageId = page.ContentLink.ID,
                MarketplaceFeatureValues = new List<MarketplaceFeatureValue>()
            };

            //find all features are in page but not in db and add them to db
            var recordsAreNotInDb = productFeatureValueFromDb.MarketplaceFeatureValues == null ?
                page.ProductFeatures :
                page.ProductFeatures
                .Where(i => !productFeatureValueFromDb.MarketplaceFeatureValues
                    .Any(p => p.Value.Trim().Equals(i.Value.Trim()) &&
                              p.MarketplaceFeature.Name.Trim().Equals(i.Name.Trim()))).ToList();

            foreach (var item in recordsAreNotInDb)
            {
                var featureValueFromDb = allFeatureValuesFromDb.FirstOrDefault(i => i.Value.Equals(item.Value.Trim(), StringComparison.OrdinalIgnoreCase)
                    && i.MarketplaceFeature.Name.Equals(item.Name));

                if (featureValueFromDb == null)
                {
                    var featureFromDb = allFeaturesFromDb.FirstOrDefault(i => i.Name.Equals(item.Name.Trim(), StringComparison.OrdinalIgnoreCase));

                    //insert feature if not exist
                    if (featureFromDb == null)
                    {
                        featureFromDb = _marketplaceRepository.Insert(new MarketplaceFeature
                        {
                            Name = item.Name.Trim()
                        });

                        if (featureFromDb.Id > 0)
                            allFeaturesFromDb.Add(featureFromDb);
                    }

                    //insert feature value if not exist
                    featureValueFromDb = _marketplaceRepository.Insert(new MarketplaceFeatureValue
                    {
                        Value = item.Value.Trim(),
                        MarketplaceFeatureId = featureFromDb.Id
                    });

                    if (featureValueFromDb.Id > 0)
                        allFeatureValuesFromDb.Add(featureValueFromDb);
                }

                //insert value to MarketplaceProductFeatureValue table
                var importedMarketplaceProductFeatureValue = new MarketplaceProductFeatureValue
                {
                    ProductPageId = page.ContentLink.ID,
                    MarketplaceFeatureValueId = featureValueFromDb.Id
                };

                _marketplaceRepository.Insert(importedMarketplaceProductFeatureValue);

                if (importedMarketplaceProductFeatureValue.Id > 0)
                    productFeatureValueFromDb.MarketplaceFeatureValues.Add(featureValueFromDb);

            }

            //find all features are in db but not in page and delete them
            var recordsAreNotInPage = productFeatureValueFromDb?.MarketplaceFeatureValues != null ? productFeatureValueFromDb.MarketplaceFeatureValues
                .Where(i => page.ProductFeatures.All(p => p.Value.Trim() != i.Value.Trim()))
                .ToList() : new List<MarketplaceFeatureValue>();

            if (recordsAreNotInPage.Any())
            {
                _marketplaceRepository.DeleteProductFeaturesAsync(page.ContentLink.ID, recordsAreNotInPage.Select(i => i.Id).ToList());
            }
        }

        public IList<MarketplaceFeature> GetMarketplaceFeaturesForFilter(List<KeyValuePair<string, string>> filters)
        {
            var marketplaceListingPage = _settingRepository.SiteSettings.MarketplaceListingPage;

            var productPages = _contentRepository.GetChildren<MarketplaceProductPage>(marketplaceListingPage)
                .ToList();

            var allBadges = _badgeService.GetAllBadges();

            var allFeatures = _marketplaceRepository.GetAllMarketplaceFeaturesIncludeValues();

            foreach (var feature in allFeatures)
            {
                foreach (var featureValue in feature.MarketplaceFeatureValues)
                {
                    if (feature.Name.Equals(MarketplaceConstant.ProductTypeName, StringComparison.OrdinalIgnoreCase))
                    {
                        featureValue.NumberOfProducts = productPages.Count(i => i.ProductInformation != null && i.ProductInformation.Any(j => j.Name.Equals(MarketplaceConstant.ProductTypeName) && j.Value.Equals(featureValue.Value)));
                    }
                    else if (feature.Name.Equals(MarketplaceConstant.ProductCategoryName, StringComparison.OrdinalIgnoreCase))
                    {
                        featureValue.NumberOfProducts = productPages.Count(i => i.ProductInformation != null && i.ProductInformation.Any(j => j.Name.Equals(MarketplaceConstant.ProductCategoryName) && j.Value.Equals(featureValue.Value)));
                    }
                    else if (feature.Name.Equals(MarketplaceConstant.CompanyFilterName))
                    {
                        featureValue.NumberOfProducts = productPages.Count(i => i.CompanyName.Equals(featureValue.Value));
                    }
                    else if (feature.Name.Equals(MarketplaceConstant.BadgeFilterName))
                    {
                        var badge = allBadges.FirstOrDefault(i => i.Value.Name.Equals(featureValue.Value));

                        if (!string.IsNullOrEmpty(badge.Key))
                        {
                            var count = productPages.Count(i => i.BadgeIds != null && i.BadgeIds.Any(j => j.Equals(badge.Key)));

                            featureValue.NumberOfProducts = count;
                        }
                    }
                    else
                    {
                        var count = productPages.Count(i => i.ProductFeatures.Any(j => j.Name.Equals(feature.Name) && j.Value.Equals(featureValue.Value)));

                        featureValue.NumberOfProducts = count;
                    }
                }
            }

            //remove feature which has not connected products
            foreach (var feature in allFeatures)
            {
                var noProductFeatureValue = feature.MarketplaceFeatureValues.Where(i => i.NumberOfProducts <= 0).ToList();

                foreach (var item in noProductFeatureValue)
                {
                    feature.MarketplaceFeatureValues.Remove(item);
                }
            }

            return allFeatures;
        }

        public void DeleteMarketplaceProducts(List<int> pageIds)
        {
            if (pageIds != null && pageIds.Any())
            {
                _marketplaceRepository.DeleteMarketplaceProducts(pageIds);
            }
        }

        public void DeleteMarketplaceFeatureValues(List<string> featureValues)
        {
            _marketplaceRepository.DeleteMarketplaceFeatureValues(featureValues);
        }

        public IList<MarketplaceFeature> GetAllMarketplaceFeatures()
        {
            return _marketplaceRepository.GetAllMarketplaceFeatures();
        }

        public async Task<MarketplaceFeature> UpdateMarketplaceFeature(MarketplaceFeature marketplaceFeature)
        {
            return await _marketplaceRepository.UpdateMarketplaceFeature(marketplaceFeature);
        }

        public void ResetMarketplace()
        {
            _marketplaceRepository.ResetMarketplaceTables();
        }
    }
}