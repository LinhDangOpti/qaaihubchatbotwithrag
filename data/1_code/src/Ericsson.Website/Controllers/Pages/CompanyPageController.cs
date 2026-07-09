using EPiServer;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Constants;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Search;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Ericsson.Website.Controllers.Pages
{
    public class CompanyPageController : PublicPageControllerBase<CompanyPage>
    {
        private readonly IMarketplaceBadgeService _badgeService;
        private readonly ISettingRepository _settingRepository;
        private readonly IFindHelper _findHelper;
        private static IUrlResolver _urlResolver;

        public CompanyPageController(IMarketplaceBadgeService badgeService,
            ISettingRepository settingRepository,
            IFindHelper findHelper,
            IUrlResolver urlResolver)
        {
            _badgeService = badgeService;
            _settingRepository = settingRepository;
            _findHelper = findHelper;
            _urlResolver = urlResolver;
        }

        [CacheControlFilter]
        public ActionResult Index(CompanyPage currentPage)
        {
            var model = new CompanyPageModel(currentPage)
            {
                Badges = _badgeService.GetBadgesByIds(currentPage.BadgeIds),
                SettingRepository = _settingRepository
            };

            if (_settingRepository.SiteSettings?.MarketplaceBadgeInformationLink != null)
            {
                var badgeLink = _urlResolver.GetUrl(new UrlBuilder(_settingRepository.SiteSettings?.MarketplaceBadgeInformationLink), ContextMode.Default);

                model.BadgeInformationUrl = string.IsNullOrEmpty(_settingRepository.SiteSettings?.MarketplaceBadgeInformationLink.ExtractRemainingPath()) ?
                    $"{badgeLink}{_settingRepository.SiteSettings?.MarketplaceBadgeInformationLink.ExtractRemainingPath()}" :
                    badgeLink;
            }

            var marketplaceListingPageUrl = urlResolver.GetUrl(SettingRepository.SiteSettings?.MarketplaceListingPage);

            var linkedProducts = _findHelper.GetAllMarketplaceProductByCompany(currentPage.Id);

            if (linkedProducts is { Items: { } } && linkedProducts.Items.Any())
            {
                model.Catalogues = new List<Tuple<string, string, int>>
                {
                    new(MarketplaceProductSpecialCategoryConstant.Hardware,
                        GenerateCatalogueUrl(marketplaceListingPageUrl, MarketplaceProductSpecialCategoryConstant.Hardware, currentPage),
                        linkedProducts.Items.Count(i =>
                            i.ProductInformation != null && i.ProductInformation.Any(j => j.Name == MarketplaceConstant.ProductCategoryName && j.Value == MarketplaceProductSpecialCategoryConstant.Hardware))),

                    new(MarketplaceProductSpecialCategoryConstant.Software,
                        GenerateCatalogueUrl(marketplaceListingPageUrl, MarketplaceProductSpecialCategoryConstant.Software, currentPage),
                        linkedProducts.Items.Count(i =>
                            i.ProductInformation != null && i.ProductInformation.Any(j => j.Name == MarketplaceConstant.ProductCategoryName && j.Value == MarketplaceProductSpecialCategoryConstant.Software))),

                    new(MarketplaceProductSpecialCategoryConstant.Service,
                        GenerateCatalogueUrl(marketplaceListingPageUrl, MarketplaceProductSpecialCategoryConstant.Service, currentPage),
                        linkedProducts.Items.Count(i =>
                            i.ProductInformation != null && i.ProductInformation.Any(j => j.Name == MarketplaceConstant.ProductCategoryName && j.Value == MarketplaceProductSpecialCategoryConstant.Service))),

                    new(MarketplaceProductSpecialCategoryConstant.Solutions,
                        GenerateCatalogueUrl(marketplaceListingPageUrl, MarketplaceProductSpecialCategoryConstant.Solutions, currentPage),
                        linkedProducts.Items.Count(i =>
                            i.ProductInformation != null && i.ProductInformation.Any(j => j.Name == MarketplaceConstant.ProductCategoryName && j.Value == MarketplaceProductSpecialCategoryConstant.Solutions))),
                };
            }

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        private string GenerateCatalogueUrl(string originalUrl, string category, CompanyPage companyPage)
        {
            if (string.IsNullOrEmpty(originalUrl))
                return null;

            return $"{originalUrl}?" +
                   $"{Global.ListingQueryStrings.FeatureFilters}=" +
                   $"{MarketplaceConstant.ProductCategoryName.Replace(" ", "_")}={WebUtility.UrlEncode(category.Replace(" ", "_"))}|" +
                   $"Company={WebUtility.UrlEncode(companyPage.Title.Replace(" ", "_"))}";
        }
    }
}