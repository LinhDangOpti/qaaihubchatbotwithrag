using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.Marketplace.Models.Service
{
    public class Partner
    {
        public bool ActiveFlag { get; set; }
        public string CompanyLink { get; set; }
        public string CompanyLogo { get; set; }
        public string CompanyStatement { get; set; }
        public string Name { get; set; }
        public string PartnerId { get; set; }
        public List<string> EcoSystem { get; set; }
        public List<string> VendorTypes { get; set; }
        public string MainContact { get; set; }
        public string MainContactEmail { get; set; }
        public string MarketingContact { get; set; }
        public string MarketingContactEmail { get; set; }
        public string CreatedTime { get; set; }
        public string ModifiedTime { get; set; }

        public ICollection<BadgeApiResponse> Badges { get; set; }
    }

    public class BadgeApiResponse
    {
        public string BadgeId { get; set; }
        public string Url { get; set; }
    }
}