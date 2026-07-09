using EPiServer.Web.Routing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Controllers.Blocks
{
    public class SearchBlockComponent : AsyncBlockComponentBase<SearchBlock>
    {
        private readonly ISettingRepository _settingRepository;
        private readonly UrlResolver _urlResolver;


        public SearchBlockComponent(ISettingRepository settingRepository,
            UrlResolver urlResolver)
        {
            _settingRepository = settingRepository;
            _urlResolver = urlResolver;
        }
        protected override Task<IViewComponentResult> InvokeComponentAsync(SearchBlock currentContent)
        {
            var marketplaceListingPageUrl = _urlResolver.GetUrl(_settingRepository.SiteSettings?.MarketplaceListingPage).BuildAbsoluteUrl();
            ViewData["MarketplaceListingPageUrl"] = marketplaceListingPageUrl;
            return base.ViewComponentResultAsync(currentContent);
        }
    }
}