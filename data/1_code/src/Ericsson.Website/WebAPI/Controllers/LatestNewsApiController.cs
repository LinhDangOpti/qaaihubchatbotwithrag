using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Core.WebApi.Models.LatestNews;
using Microsoft.AspNetCore.Mvc;
using ILatestNewsService = Ericsson.Website.WebAPI.Services.LatestNews.ILatestNewsService;

namespace Ericsson.Website.WebAPI.Controllers
{
    public class LatestNewsApiController : BaseListingApiController
    {
        private readonly ILatestNewsService _latestNewsService;
        private readonly ISettingRepository _settingRepository;
        private readonly IWebsiteCache _websiteCache;

        public LatestNewsApiController(ILatestNewsService latestNewsService, ISettingRepository settingRepository, ICachingProviderFactory cachingProviderFactory)
        {
            _latestNewsService = latestNewsService;
            _settingRepository = settingRepository;
            _websiteCache = cachingProviderFactory.Create();
        }


        /// <summary>
        /// Gets the news pages. This method is used by Latest News Page.
        /// </summary>
        /// <param name="userMarket">The selected globalization market.</param>
        /// <param name="lang">The language.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="requestData"></param>
        /// <returns></returns>
        [Route("api/getNewsPages")]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetNewsPages([FromQuery] LatestNewsRequest requestData)
        {
            var apiPageModel = _latestNewsService.BuildApiModel(requestData, HttpContext, true, true);
            return Ok(apiPageModel);
        }

    }
}
