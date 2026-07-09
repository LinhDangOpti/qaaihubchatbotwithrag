using System;
using System.Linq;
using System.Threading.Tasks;
using EPiServer.Core;
using EPiServer.Find.Helpers;
using Ericsson.Core;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.WebApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.ServerCacheControl.Backend.Apis
{
    [ApiController]
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route($"api/{MainApiRoute}")]
    public class ServerCacheController : Controller
    {
        public const string MainApiRoute = "server-cache-control";
        private readonly IWebsiteCache _websiteCache;
        private readonly IContentCacheKeyCreator _cacheKeyCreator;

        public ServerCacheController(WebsiteCache websiteCache, IContentCacheKeyCreator cacheKeyCreator)
        {
            _websiteCache = websiteCache;
            _cacheKeyCreator = cacheKeyCreator;
        }

        [Route("clear-cache-keys")]
        [HttpPost]
        public Task<JsonResult> ClearCacheKeys([FromBody] string[] cacheKeys)
        {

            try
            {
                cacheKeys.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()).Distinct().ForEach(key =>
                {
                    _websiteCache.Remove(key);

                });
            }
            catch (Exception e)
            {

                return AppResultHelper.FromError($"Clear cache get error {e.Message}");
            }

            return AppResultHelper.FromSuccess(new { });
        }

        [Route("clear-cache-contents")]
        [HttpPost]
        public Task<JsonResult> ClearCacheContent([FromBody] ContentReference[] contentReferences)
        {

            try
            {
                contentReferences.Distinct().ForEach(content =>
                {
                    var contentKey = _cacheKeyCreator.CreateCommonCacheKey(content);
                    _websiteCache.Remove(contentKey);
                });
            }
            catch (Exception e)
            {

                return AppResultHelper.FromError($"Clear cache get error {e.Message}");
            }

            return AppResultHelper.FromSuccess(new { });
        }

        [Route("clear-version-key-cache")]
        [HttpPost]
        public Task<JsonResult> ClearCacheVersionContent()
        {

            try
            {

                _websiteCache.Remove(_cacheKeyCreator.VersionKey);
            }
            catch (Exception e)
            {

                return AppResultHelper.FromError($"Clear cache get error {e.Message}");
            }

            return AppResultHelper.FromSuccess(new { });
        }

    }
}
