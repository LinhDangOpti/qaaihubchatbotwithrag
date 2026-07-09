using Ericsson.Application.Contracts.ContentRecommendation;
using System.Collections.Generic;
namespace Ericsson.Website.WebAPI.Controllers.ContentRecommendation
{
    public class RecommendationRequestModel
    {
        public int CurrentContentId { get; set; }
        public List<PageTrackingData> PageTrackingData { get; set; }
    }
}