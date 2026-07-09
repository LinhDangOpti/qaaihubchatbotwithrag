using System;
using System.Collections.Generic;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Website.Plugins.ProductCatalogConfiguration.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.ProductCatalogConfiguration
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("[controller]/[action]")]
    public class ProductCatalogConfigurationController : Controller
    {
        private readonly IBaseDdsService<ProductCatalogConfig> _productCatalogConfigService;
        private readonly IScheduledJobService _scheduledJobService;

        public ProductCatalogConfigurationController(
            IBaseDdsService<ProductCatalogConfig> productCatalogConfigService, 
            IScheduledJobService scheduledJobService)
        {
            _productCatalogConfigService = productCatalogConfigService;
            _scheduledJobService = scheduledJobService;
        }

        public ActionResult Index()
        {
            var model = new ProductCatalogConfigurationViewModel { Configs = _productCatalogConfigService.ListAll() };
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobByName(new List<string>()
            {
                Global.ProductCatalogImportJobName
            });
            return View("~/Plugins/ProductCatalogConfiguration/Views/Index.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ProductCatalogConfigurationViewModel model)
        {
            var item = new ProductCatalogConfig
            {
                SiteSettingPageId = model.SiteSettingPageId
            };

            if (model.SelectedItemId != Guid.Empty)
                item.Id = model.SelectedItemId;

            _productCatalogConfigService.Save(item);

            model = new ProductCatalogConfigurationViewModel { Configs = _productCatalogConfigService.ListAll() };

            ModelState.Clear();

            return RedirectToAction("Index");
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string selectedItemId)
        {
            if (!string.IsNullOrEmpty(selectedItemId))
            {
                var itemId = new Guid(selectedItemId);
                _productCatalogConfigService.Delete(itemId);
            }
            
            return RedirectToAction("Index");
        }
    }
}