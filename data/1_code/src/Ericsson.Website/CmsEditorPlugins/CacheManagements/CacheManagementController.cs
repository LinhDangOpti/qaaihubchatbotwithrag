using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Website.Plugins;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Website.CmsEditorPlugins.CacheManagements
{
    [CmsEditorPluginAuthorize(PluginCode = CmsEditorPluginCode.CacheManagement)]
    [Route("/editor-plugins/cache-management/[action]")]
    [ApiController]
    public class CacheManagementController : Controller
    {
        private readonly ICfCacheService _cfCacheService;

        public CacheManagementController(ICfCacheService cfCacheService)
        {
            _cfCacheService = cfCacheService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("~/CmsEditorPlugins/CacheManagements/Views/Index.cshtml");
        }

        [HttpPost]
        public async Task<GenericResponseModel<object>> PurgeMediaBankUrls([FromBody] PurgeMediabankRequestModel model)
        {
            HashSet<CfUri> input = model.AbsoluteUrls.ToCfUriHashSet();
            CfCachePurgeResult result = await _cfCacheService.PurgeUrlsAsync(input);
            return new GenericResponseModel<object>
            {
                IsSuccess = result.Success,
                Data = result,
            };
        }
    }
}
