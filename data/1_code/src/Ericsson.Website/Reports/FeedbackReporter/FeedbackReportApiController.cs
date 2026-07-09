using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Website.Reports.FeedbackReporter.Models;
using Ericsson.Website.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Ericsson.Website.Reports.FeedbackReporter
{
    public class FeedbackReportApiController : BaseApiController
    {
        private readonly IFeedbackRepository _feedbackRepository;
        public FeedbackReportApiController(IFeedbackRepository feedbackRepository)
        {
            _feedbackRepository = feedbackRepository;
        }
        [HttpPost]
        [Route("/api/feedback/save")]
        public async Task<JsonResult> Index(FeedbackApiRequest feedbackRequest)
        {
            feedbackRequest.CreatedDate = DateTime.Now;
            var result = await _feedbackRepository.CreateFeedbackAsync(feedbackRequest.Feedback, feedbackRequest.Rate, feedbackRequest.CreatedDate, feedbackRequest.Url);
            return new JsonResult(new
            {
                isSuccess = result != null
            });
        }
    }
}