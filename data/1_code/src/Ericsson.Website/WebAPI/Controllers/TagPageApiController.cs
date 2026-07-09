using Ericsson.Core.WebApi.Attributes;
using Ericsson.Core.WebApi.Models.TagPage;
using Ericsson.Website.WebAPI.Services.TagPage;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers
{
    public class TagPageApiController : BaseListingApiController
    {
        private readonly ITagPageService _tagPageService;

        public TagPageApiController(ITagPageService tagPageService)
        {
            _tagPageService = tagPageService;
        }

        [Route("api/getRelatedTagContent")]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetRelatedTagContent([FromQuery] TagPageRequest tagPageRequest)
        {
            // Construct model base on return list
            var apiPageModel = _tagPageService.BuildApiModel(tagPageRequest);
            return Ok(apiPageModel);
        }
    }
}