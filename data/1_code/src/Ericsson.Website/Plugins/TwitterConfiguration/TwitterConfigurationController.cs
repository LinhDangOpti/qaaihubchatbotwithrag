using System;
using Ericsson.Core;
using Ericsson.Core.Models.Dds.SocialMedia;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Website.Plugins.TwitterConfiguration.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.TwitterConfiguration
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("[controller]/[action]")]
    public class TwitterConfigurationController : Controller
    {
        private readonly IBaseDdsService<TwitterConfig> _twitterConfigService;

        public TwitterConfigurationController(IBaseDdsService<TwitterConfig> twitterConfigService)
        {
            _twitterConfigService = twitterConfigService;
        }

        public ActionResult Index(string selectedItemId)
        {
            var model = new TwitterConfigurationViewModel { Configs = _twitterConfigService.ListAll() };
            if (!string.IsNullOrEmpty(selectedItemId))
            {
                var itemId = new Guid(selectedItemId);
                var item = _twitterConfigService.Get(itemId);
                if (item != null)
                {
                    model.SelectedItemId = itemId;
                    model.ScreenName = item.ScreenName;
                    model.ConsumerKey = item.ConsumerKey;
                    model.ConsumerSecret = item.ConsumerSecret;
                    model.AccessToken = item.AccessToken;
                    model.AccessTokenSecret = item.AccessTokenSecret;
                    model.CacheTimeout = item.CacheTimeOutInSec;
                }
            }

            return View("~/Plugins/TwitterConfiguration/Views/Index.cshtml", model);
        }
        
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(TwitterConfigurationViewModel model)
        {
            var item = new TwitterConfig
            {
                ScreenName = model.ScreenName,
                ConsumerKey = model.ConsumerKey,
                ConsumerSecret = model.ConsumerSecret,
                AccessToken = model.AccessToken,
                AccessTokenSecret = model.AccessTokenSecret,
                CacheTimeOutInSec = model.CacheTimeout
            };

            if (model.SelectedItemId != Guid.Empty)
                item.Id = model.SelectedItemId;

            _twitterConfigService.Save(item);

            model = new TwitterConfigurationViewModel
            {
                Configs = _twitterConfigService.ListAll()
            };

            ModelState.Clear();

            return View("~/Plugins/TwitterConfiguration/Views/Index.cshtml", model);
        }

        [ValidateAntiForgeryToken]
        public ActionResult Delete(string selectedItemId)
        {
            if (!string.IsNullOrEmpty(selectedItemId))
            {
                var itemId = new Guid(selectedItemId);
                _twitterConfigService.Delete(itemId);
            }

            return RedirectToAction("Index");
        }
    }
}