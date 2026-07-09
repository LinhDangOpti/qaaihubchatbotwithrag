using Microsoft.EntityFrameworkCore;

namespace Ericsson.Core.Models.ViewModels.Entities
{
    [Keyless]
    public class MarketplaceProductFeatureFilterModel
    {
        public int FeatureId { get; set; }

        public string FeatureName { get; set; }

        public string InactiveCategories { get; set; }

        public int Order { get; set; }

        public string FeatureDisplayName { get; set; }

        public int FeatureValueId { get; set; }

        public string FeatureValue { get; set; }

        public int NumberOfProducts { get; set; }
    }
}