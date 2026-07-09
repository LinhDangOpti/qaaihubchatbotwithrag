using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Models.ViewModels.Pages.Marketplaces
{
    public class MarketplaceProductPageViewModel : PageViewModel<MarketplaceProductPage>
    {
        public MarketplaceCompanyPageViewModel CompanyInformation { get; set; }
        public List<Dictionary<string, HashSet<string>>> ProductFeatureColumns { get; set; }
        public ICollection<MarketplaceSimilarProductViewModel> SimilarProducts { get; set; } = new HashSet<MarketplaceSimilarProductViewModel>();
        public ICollection<BadgeViewModel> Badges { get; set; } = new HashSet<BadgeViewModel>();
        public ContentReference DashboardPage { get; set; }
        public ISettingRepository SettingRepository { get; set; }
        public bool AllowedAccessAdditionalInformation { get; set; }
        public IList<MarketplaceFeature> MarketplaceFeatureConfigurations { get; set; }
        
        public MarketplaceProductPageViewModel(MarketplaceProductPage currentPage, IList<MarketplaceFeature> marketplaceFeatureConfigurations) : base(currentPage)
        {
            ProductFeatureColumns = new List<Dictionary<string, HashSet<string>>>
            {
                new(),
                new(),
                new(),
            };

            MarketplaceFeatureConfigurations = marketplaceFeatureConfigurations;

            Dictionary<string, HashSet<string>> productFeatureDictionary = currentPage
                .ProductFeatures?
                .GroupBy(x => x.Name)
                .ToDictionary(g => g.Key, g => new HashSet<string>(g.Select(x => x.Value).Distinct())) ?? new Dictionary<string, HashSet<string>>();


            Dictionary<string, HashSet<string>> orderedProductFeatureDictionary = new Dictionary<string, HashSet<string>>();

            foreach (var config in marketplaceFeatureConfigurations)
            {
                //make “Product information” in the product detail page honor the sort order of “product category”
                if (config.Name.Equals(MarketplaceConstant.ProductCategoryName))
                {
                    orderedProductFeatureDictionary.Add(config.Name, new HashSet<string>());
                }
                else if (productFeatureDictionary.TryGetValue(config.Name, out var featureValues))
                {
                    orderedProductFeatureDictionary.Add(config.Name, featureValues);
                }
            }

            for (int i = 1; i <= orderedProductFeatureDictionary.Count; i++)
            {
                KeyValuePair<string, HashSet<string>> feature = orderedProductFeatureDictionary.ElementAt(i - 1);

                Dictionary<string, HashSet<string>> layoutColumn;

                if (i <= 4)
                {
                    layoutColumn = ProductFeatureColumns[0];
                }
                else if (i is > 4 and <= 8)
                {
                    layoutColumn = ProductFeatureColumns[1];
                }
                else
                {
                    layoutColumn = ProductFeatureColumns[2];
                }

                //order LTE band support & 5G
                if (string.Equals(feature.Key, MarketplaceProductSpecialFeatureConstant.LTEBandSupport,
                        StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(feature.Key, MarketplaceProductSpecialFeatureConstant.FiveGBandSupport,
                        StringComparison.OrdinalIgnoreCase))
                {
                    var orderedList = feature.Value.OrderBy(s => int.Parse(Regex.Match(s, @"\d+").Value)).ToList();

                    feature = new KeyValuePair<string, HashSet<string>>(feature.Key, new HashSet<string>(orderedList));
                }

                //set display option
                if (marketplaceFeatureConfigurations.Any(j =>
                        j.Name.Equals(feature.Key, StringComparison.OrdinalIgnoreCase) &&
                        j.DisplayOption == MarketplaceFeatureDisplayOption.Inline.ToString()))
                {
                    feature = new KeyValuePair<string, HashSet<string>>(feature.Key, new HashSet<string> { string.Join(", ", feature.Value) });
                }

                layoutColumn.Add(feature.Key, feature.Value);
            }
        }
    }
}