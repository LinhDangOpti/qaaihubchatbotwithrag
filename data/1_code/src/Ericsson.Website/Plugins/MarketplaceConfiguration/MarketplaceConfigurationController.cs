using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Security;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Models;
using Ericsson.Website.Plugins.MarketplaceConfiguration.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.MarketplaceConfiguration
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]")]
    public class MarketplaceConfigurationController : Controller
    {
        private readonly IMarketplaceService _marketplaceService;
        private readonly IMarketplaceBadgeService _badgeService;
        private readonly IMarketplaceHelper _marketplaceHelper;
        private readonly ISettingRepository _settingRepository;
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _logger;

        public MarketplaceConfigurationController(
            IMarketplaceService marketplaceService,
            IMarketplaceBadgeService badgeService,
            IMarketplaceHelper marketplaceHelper,
            ISettingRepository settingRepository,
            IContentRepository contentRepository,
            IWebsiteLogger logger)
        {
            _marketplaceService = marketplaceService;
            _badgeService = badgeService;
            _marketplaceHelper = marketplaceHelper;
            _settingRepository = settingRepository;
            _contentRepository = contentRepository;
            _logger = logger;
        }

        [Route("[action]")]
        public ActionResult Index()
        {
            var model = new MarketplaceConfigurationViewModel
            {
                Features = _marketplaceService.GetAllMarketplaceFeatures().ToList()
            };

            return View("~/Plugins/MarketplaceConfiguration/Views/Index.cshtml", model);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<JsonResult> UpdateFeature(MarketplaceFeature marketplaceFeature)
        {
            var updatedItem = await _marketplaceService.UpdateMarketplaceFeature(marketplaceFeature);

            return Json(updatedItem);
        }

        [HttpPost]
        [Route("[action]")]
        public JsonResult UpdateMarketplaceProductWeight()
        {
            int updatedPageCounter = 0;
            bool isSuccess = true;
            List<string> errors = new List<string>();

            try
            {
                var marketplaceContainer = _settingRepository.SiteSettings.MarketplacePagesContainer;

                if (marketplaceContainer != null)
                {
                    var pages = _contentRepository.GetDescendents(marketplaceContainer)
                        .Select(x => _contentRepository.Get<PageData>(x))
                        .Where(x => x is MarketplaceProductPage)
                        .Cast<MarketplaceProductPage>()
                        .ToList();

                    foreach (var page in pages)
                    {
                        var productPage = (MarketplaceProductPage)page.CreateWritableClone();

                        productPage.Weight = _badgeService.CalculateTotalWeight(productPage.BadgeIds);

                        if (productPage.Weight != page.Weight)
                        {
                            _contentRepository.Save(productPage, SaveAction.Publish | SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);

                            updatedPageCounter++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
                _logger.Error(ex, "[MarketplaceConfiguration.UpdateMarketplaceProductWeight]");
                isSuccess = false;
            }

            return Json(new AjaxResult
            {
                Succeeded = isSuccess,
                ResponseError = string.Join("#", errors),
                Result = updatedPageCounter
            });
        }
    }
}