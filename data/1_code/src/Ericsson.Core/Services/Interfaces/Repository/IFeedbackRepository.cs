using Ericsson.Core.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface IFeedbackRepository
    {
        Task<FeedbackReport> CreateFeedbackAsync(string feedback, RateLevel rateLevel, DateTime createdDate, string url);
        List<FeedbackReport> GetAllFeedBack(int pageSize, int page, out int totalRecords);
        Task DeleteFeedbackAsync(long id);
        Task DeleteAllFeedbacksAsync();
        List<FeedbackReport> GetAllFeedbacksForReport();
    }
}