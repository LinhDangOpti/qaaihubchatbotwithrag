using System;
using System.Collections.Generic;
using Ericsson.Core.Models.Entities;
namespace Ericsson.Website.Reports.FeedbackReporter.ViewModels
{
    public class FeedbackViewModel
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public List<FeedbackReport> Feedbacks { get; set; }
        public FeedbackViewModel(int totalRecords, List<FeedbackReport> feedbacks)
        {
            TotalRecords = totalRecords;
            Feedbacks = feedbacks;
        }
        public FeedbackViewModel(){}
    }
}