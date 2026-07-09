using System.Threading.Tasks;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Core.WebApi.Helpers;
using Ericsson.Core.WebApi.Models.BlogListing;
using Ericsson.Website.WebAPI.Attributes;
using Ericsson.Website.WebAPI.Services.BlogListing;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers
{
    public class BlogListingApiController : BaseListingApiController
    {
        private readonly IBlogListingService _blogListingService;
        private readonly ISettingRepository _settingRepository;

        public BlogListingApiController(IBlogListingService blogListingService, ISettingRepository settingRepository)
        {
            _blogListingService = blogListingService;
            _settingRepository = settingRepository;
        }

        [Route("api/getBlogPosts")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetBlogPosts([FromQuery] BlogListingRequest tagPageRequest)
        {
            var apiPageModel = _blogListingService.BuildApiModel(tagPageRequest);

            // Set the status of request
            apiPageModel.Result = true;

            return Ok(apiPageModel);
        }

        [Route("api/contributors")]
        [HttpGet]
        [ExceptionFilter]
        [JsonCamelCase]
        public async Task<IActionResult> GetAuthors(string language)
        {
            var siteSettings = _settingRepository.SiteSettings;
            var apiPageModel =
                await _blogListingService.GetOrSetAllContributors(siteSettings.ContributorTagContainer, language);

            return AppResultHelper.Success(apiPageModel);
        }
    }
}