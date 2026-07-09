using Ericsson.Application.Contracts.ContentRecommendation;
using Ericsson.Website.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace Ericsson.Website.WebAPI.Controllers.ContentRecommendation
{
    [Route("api/[controller]")]
    public class ContentRecommendationController(IContentRecommendationService contentRecommendationService) : CommonApiController
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> Recommendation([FromBody] RecommendationRequestModel recommendationRequestModel)
        {
            if (recommendationRequestModel?.PageTrackingData == null)
            {
                return BadRequest("No data provided in request's body");
            }

            var recommendedContents = await contentRecommendationService.GetPageRecommendations(recommendationRequestModel.PageTrackingData, recommendationRequestModel.CurrentContentId);
            return Success(recommendedContents);
        }
    }
}