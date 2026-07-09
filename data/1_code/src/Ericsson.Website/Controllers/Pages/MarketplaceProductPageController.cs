using AutoMapper;
using EPiServer.Core;
using EPiServer.Web.Routing;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Services.Interfaces.MailService;

namespace Ericsson.Website.Controllers.Pages
{
    public class MarketplaceProductPageController : PublicPageControllerBase<MarketplaceProductPage>
    {
        private readonly IMarketplaceSearchHelper _searchHelper;
        private readonly IMapper _mapper;
        private readonly IMarketplaceBadgeService _badgeService;
        private readonly ISettingRepository _settingRepository;
        private readonly UrlResolver _urlResolver;
        private readonly IMarketplaceService _marketplaceService;
        private readonly IMailService _mailService;

        public MarketplaceProductPageController(
            IMarketplaceSearchHelper searchHelper,
            IMapper mapper,
            IMarketplaceBadgeService badgeService,
            ISettingRepository settingRepository,
            UrlResolver urlResolver,
            IMarketplaceService marketplaceService,
            IMailService mailService)
        {
            _searchHelper = searchHelper;
            _mapper = mapper;
            _badgeService = badgeService;
            _settingRepository = settingRepository;
            _urlResolver = urlResolver;
            _marketplaceService = marketplaceService;
            _mailService = mailService;
        }

        [CacheControlFilter]
        public ActionResult Index(MarketplaceProductPage currentPage)
        {
            var marketplaceFeatureConfiguration = _marketplaceService.GetAllMarketplaceFeatures()
                .OrderBy(i => i.Order == 0)
                .ThenBy(i => i.Order)
                .ToList();

            var model = new MarketplaceProductPageViewModel(currentPage, marketplaceFeatureConfiguration)
            {
                SimilarProducts = _searchHelper
                    .GetProductPagesByIds(currentPage.SimilarProducts)
                    .Select(productPage =>
                    {
                        MarketplaceSimilarProductViewModel similarProductVm = _mapper.Map<MarketplaceSimilarProductViewModel>(productPage);
                        similarProductVm.Badges = _badgeService.GetBadgesByIds(productPage.BadgeIds);
                        similarProductVm.Url = urlResolver.GetUrl(productPage);

                        return similarProductVm;
                    })
                    .ToHashSet(),
                Badges = _badgeService.GetBadgesByIds(currentPage.BadgeIds),
                SettingRepository = _settingRepository,
            };

            if (!string.IsNullOrEmpty(currentPage.CompanyId))
            {
                var companyPage = _searchHelper.GetCompanyPageById(currentPage.CompanyId);
                model.CompanyInformation = companyPage == null ? null : new MarketplaceCompanyPageViewModel(companyPage);
            }

            if (_settingRepository.SiteSettings != null && !ContentReference.IsNullOrEmpty(_settingRepository.SiteSettings.DashboardPage))
            {
                model.DashboardPage = _settingRepository.SiteSettings.DashboardPage;
            }


            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        [HttpPost]
        [ValidateCaptcha]
        public async Task<ActionResult> RequestQuote(MarketplaceRequestQuoteViewModel model)
        {
            var response = new AjaxResult();

            if (!ModelState.IsValid)
            {
                response.ValidForm = false;

                return Json(response);
            }

            var productPage = _searchHelper.GetProductPageById(model.ProductId);

            var companyPage = _searchHelper.GetCompanyPageById(productPage.CompanyId);

            var message = $"<b>Customer name:</b> {model.CustomerName}<br/>" +
                                         $"<b>Customer email:</b> {model.CustomerEmail}<br/>" +
                                         $"<b>Product name:</b> {productPage.ProductName}<br/>" +
                                         $"<b>Product ID:</b> {productPage.ProductId}<br/>" +
                                         $"<b>Product URL:</b> {_urlResolver.GetUrl(productPage).BuildAbsoluteUrl()}<br/>" +
                                         $"<b>Message: </b><br/> {model.Quotation.Replace("\n", "<br/>")}";

            var isSentSuccessfully = false;

            var toEmail = !string.IsNullOrEmpty(productPage.QuoteEmail)
                ? productPage.QuoteEmail
                : companyPage.MainContactEmail;
            
            if (!string.IsNullOrEmpty(toEmail))
            {
                var mailRequest = new MailRequest{
                    SenderName = "Ericsson Marketplace",
                    ToEmail = toEmail,
                    Subject = $"Quote - {productPage.ProductId}",
                    Body = message
                };
            
                isSentSuccessfully = await _mailService.SendAsync(mailRequest);
            }
            
            response.Succeeded = isSentSuccessfully;
            var result = $"<b>This information has been sent to {companyPage.Title}:</b><br/><br/>" + message;
            response.Result = result;

            return Json(response);
        }
    }
}