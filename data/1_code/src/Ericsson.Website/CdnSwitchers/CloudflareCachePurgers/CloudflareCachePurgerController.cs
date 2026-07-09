using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Website.Plugins;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Business;

namespace Ericsson.Website.CdnSwitchers.CloudflareCachePurgers
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]/[action]")]
    [ApiController]
    public class CloudflareCachePurgerController : Controller
    {
        private readonly ICfCacheService _cfCacheService;

        public CloudflareCachePurgerController(ICfCacheService cfCacheService)
        {
            _cfCacheService = cfCacheService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("~/CdnSwitchers/CloudflareCachePurgers/Views/Index.cshtml");
        }

        [HttpPost]
        public async Task<GenericResponseModel<object>> PurgeEverything()
        {
            CfCachePurgeResult result = await _cfCacheService.PurgeEverythingAsync();
            return new GenericResponseModel<object>
            {
                IsSuccess = result.Success,
                Data = result,
            };
        }

        [HttpPost]
        public async Task<GenericResponseModel<object>> PurgeUrls([FromBody] ISet<Uri> absoluteUrls)
        {
            CfCachePurgeResult result = await _cfCacheService.PurgeUrlsAsync(absoluteUrls.ToCfUriHashSet());
            return new GenericResponseModel<object>
            {
                IsSuccess = result.Success,
                Data = result,
            };
        }

        [HttpPost]
        public async Task<GenericResponseModel<object>> PurgeTags([FromBody] ISet<string> tags)
        {
            CfCachePurgeResult result = await _cfCacheService.PurgeAsync(tags, CachedContentType.Tags);
            return new GenericResponseModel<object>
            {
                IsSuccess = result.Success,
                Data = result,
            };
        }
    }
}
