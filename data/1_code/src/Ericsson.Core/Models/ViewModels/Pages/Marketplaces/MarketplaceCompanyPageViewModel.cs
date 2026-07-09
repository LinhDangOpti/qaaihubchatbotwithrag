using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Models.ViewModels.Pages.Marketplaces
{
    public class MarketplaceCompanyPageViewModel
    {
        private readonly UrlResolver _urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();

        public string Name { get; set; }
        public XhtmlString Statement { get; set; }
        public string Logo { get; set; }
        public string MainContact { get; set; }
        public string MainContactEmail { get; set; }
        public string MarketingContact { get; set; }
        public string MarketingContactEmail { get; set; }
        public string Url { get; set; }

        public MarketplaceCompanyPageViewModel(CompanyPage companyPage)
        {
            if (companyPage != null)
            {
                Name = companyPage.Title;
                Statement = companyPage.Statement;
                MainContact = companyPage.MainContact;
                MainContactEmail = companyPage.MainContactEmail;
                MarketingContact = companyPage.MarketingContact;
                MarketingContactEmail = companyPage.MarketingContactEmail;
                Logo = companyPage.Logo;
                Url = _urlResolver.GetUrl(companyPage);
            }
        }
    }
}