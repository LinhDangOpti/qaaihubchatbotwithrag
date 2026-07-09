using System;
using Ericsson.Core.Models.Entities;
namespace Ericsson.Website.Reports.FeedbackReporter.Models
{
    public class FeedbackApiRequest
    {
        public string Feedback { get; set; }
        public RateLevel Rate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Url { get; set; }
    }
}