using System;
using Ericsson.Core;
using Ericsson.Core.Models.Dds.Cision;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Website.Plugins.CisionFeedConfiguration.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.CisionFeedConfiguration
{
    /// <inheritdoc />
    /// <summary>
    /// The controller class for Cision Feed settings
    /// </summary>
    /// <seealso cref="T:System.Web.Mvc.Controller" />
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("[controller]/[action]")]
    public class CisionFeedConfigurationController : Controller
    {
        private readonly IBaseDdsService<CisionFeedConfig> _cisionConfigService;

        public CisionFeedConfigurationController(IBaseDdsService<CisionFeedConfig> cisionConfigService)
        {
            _cisionConfigService = cisionConfigService;
        }

        public ActionResult Index(string selectedItemId)
        {
            var model = new CisionFeedConfigurationViewModel { Configs = _cisionConfigService.ListAll() };
            if (!string.IsNullOrEmpty(selectedItemId))
            {
                var itemId = new Guid(selectedItemId);
                var item = _cisionConfigService.Get(itemId);
                if (item != null)
                {
                    model.SelectedItemId = itemId;
                    model.Language = item.Language;
                    model.SiteSettingPageId = item.SiteSettingPageId;
                    model.FeedUrl = item.FeedUrl;
                }
            }

            return View("~/Plugins/CisionFeedConfiguration/Views/Index.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(CisionFeedConfigurationViewModel model)
        {
            var item = new CisionFeedConfig
            {
                Language = model.Language,
                SiteSettingPageId = model.SiteSettingPageId,
                FeedUrl = model.FeedUrl
            };

            if (model.SelectedItemId != Guid.Empty)
                item.Id = model.SelectedItemId;

            _cisionConfigService.Save(item);

            model = new CisionFeedConfigurationViewModel { Configs = _cisionConfigService.ListAll() };

            ModelState.Clear();

            return View("~/Plugins/CisionFeedConfiguration/Views/Index.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Delete(string selectedItemId)
        {
            if (!string.IsNullOrEmpty(selectedItemId))
            {
                var itemId = new Guid(selectedItemId);
                _cisionConfigService.Delete(itemId);
            }

            return RedirectToAction("Index");
        }
    }
}