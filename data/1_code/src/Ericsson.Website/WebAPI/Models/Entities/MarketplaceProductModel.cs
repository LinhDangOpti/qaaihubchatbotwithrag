using System.Collections.Generic;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;

namespace Ericsson.Website.WebApi.Models.Entities
{
    public class MarketplaceProductModel : ApiContentModel
    {
        public string ProductName { get; set; }

        public string ProductId { get; set; }

        public string QuoteEmail { get; set; }

        public string Description { get; set; }

        public string ProductUrl { get; set; }

        public string Media { get; set; }

        public string CompanyImage { get; set; }

        public string CompanyUrl { get; set; }

        public string CompanyName { get; set; }

        public List<BadgeViewModel> Badges { get; set; }

        public string PurchaseUrl { get; set; }

        public string PurchaseButtonText { get; set; }

        public string AdditionalInformation { get; set; }

        public MarketplaceProductModel()
        {
        }

        public MarketplaceProductModel(MarketplaceProductModel cloningModel)
        {
            ProductName = cloningModel.ProductName;
            ProductId = cloningModel.ProductId;
            QuoteEmail = cloningModel.QuoteEmail;
            Description = cloningModel.Description;
            ProductUrl = cloningModel.ProductUrl;
            Media = cloningModel.Media;
            CompanyImage = cloningModel.CompanyImage;
            CompanyUrl = cloningModel.CompanyUrl;
            CompanyName = cloningModel.CompanyName;
            Badges = cloningModel.Badges;
            PurchaseUrl = cloningModel.PurchaseUrl;
            PurchaseButtonText = cloningModel.PurchaseButtonText;
            AdditionalInformation = cloningModel.AdditionalInformation;
        }
    }
}