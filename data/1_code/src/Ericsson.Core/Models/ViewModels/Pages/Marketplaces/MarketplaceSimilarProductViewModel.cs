using System;
using System.Collections.Generic;
using EPiServer.Core;

namespace Ericsson.Core.Models.ViewModels.Pages.Marketplaces
{
    public class MarketplaceSimilarProductViewModel
    {
        public string ProductId { get; set; }
        public string Url { get; set; }
        public Uri Thumbnail { get; set; }
        public string Heading { get; set; }
        public string ProductName { get; set; }
        public ICollection<BadgeViewModel> Badges { get; set; } = new HashSet<BadgeViewModel>();
        public XhtmlString DescriptionHtml { get; set; }
        public XhtmlString Description { get; set; }
        public string QuoteEmail { get; set; }
        public string CompanyName { get; set; }
        public Uri CompanyLogo { get; set; }

        public override bool Equals(object obj)
        {
            return obj is MarketplaceSimilarProductViewModel model &&
                   ProductId == model.ProductId;
        }

        public override int GetHashCode()
        {
            return -661295095 + EqualityComparer<string>.Default.GetHashCode(ProductId);
        }
    }
}