using System;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class MarketplaceProduct
    {
        public string AdditionalInfo { get; set; }

        public string CreationTime { get; set; }

        public string Description { get; set; }

        public string DescriptionHtml { get; set; }

        public string Ean { get; set; }

        public string FccId { get; set; }

        public Uri Media { get; set; }

        public string ModifiedTime { get; set; }

        public List<MarketplaceProductFeature> ProductFeatures { get; set; }

        public string ProductId { get; set; }

        public string ProductName { get; set; }

        public string PurchasesPageUrl { get; set; }

        public string QuoteEmail { get; set; }

        public string SapId { get; set; }

        public string ApprovalStatus { get; set; }

        public bool BuyNow { get; set; }

        public List<MarketplaceSimilarProduct> SimilarProducts { get; set; } = new List<MarketplaceSimilarProduct>();
        public ICollection<MarketplaceImage> Image { get; set; } = new HashSet<MarketplaceImage>();
        public ICollection<MarketplaceDataSheet> DataSheet { get; set; } = new HashSet<MarketplaceDataSheet>();
        public ICollection<MarketplaceBadgeResponseModel> Badge { get; set; } = new HashSet<MarketplaceBadgeResponseModel>();
        public List<CompanyInformationResponseModel> CompanyInformation { get; set; } = new List<CompanyInformationResponseModel>();
    }
}