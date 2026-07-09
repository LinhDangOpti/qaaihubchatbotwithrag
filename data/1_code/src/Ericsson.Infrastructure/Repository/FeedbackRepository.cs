using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Infrastructure.Repository
{
    [ServiceConfiguration(typeof(IFeedbackRepository))]
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly EriDbContext _dbContext;
        private static readonly IWebsiteLogger Logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        public FeedbackRepository(EriDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<FeedbackReport> CreateFeedbackAsync(string feedback, RateLevel rateLevel, DateTime createdDate, string url)
        {
            try
            {
                var targetContent = UrlResolver.Current.Route(new UrlBuilder(url));
                if (targetContent is PublicContentPage publicContentPage)
                {
                    var contentOwnerEmail = publicContentPage.ContentOwnerEmail;
                    var newFeedback = new FeedbackReport
                    {
                        Feedback = feedback,
                        Rate = rateLevel,
                        CreatedDate = createdDate,
                        UserMail = contentOwnerEmail,
                        Url = url
                    };
                    var addedFeedback = await _dbContext.FeedbackReports.AddAsync(newFeedback);
                    await _dbContext.SaveChangesAsync();
                    return addedFeedback.Entity;
                }

                Logger.Error("Wrong url");
                return null;
            }
            catch (Exception e)
            {
                Logger.Error(e, "Error while add feedback");
                return null;
            }
        }
        public async Task DeleteFeedbackAsync(long id)
        {
            try
            {
                var feedbackToRemove = new FeedbackReport
                {
                    Id = id
                };
                _dbContext.FeedbackReports.Remove(feedbackToRemove);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Logger.Error(e, "Error while delete feedback");
            }
        }
        public List<FeedbackReport> GetAllFeedBack(int pageSize, int page, out int totalRecords)
        {
            try
            {
                var feedbacks = _dbContext.FeedbackReports.AsQueryable().OrderByDescending(m => m.Id).ToList();
                totalRecords = feedbacks.Count;
                if (page != -1 && pageSize != -1)
                    feedbacks = feedbacks.Skip(page * pageSize).Take(pageSize).ToList();
                return feedbacks;
            }
            catch (Exception e)
            {
                Logger.Error(e, "Error while get all feedbacks");
                totalRecords = 0;
                return new List<FeedbackReport>();
            }
        }

        public async Task DeleteAllFeedbacksAsync()
        {
            try
            {
                _dbContext.FeedbackReports.RemoveRange(_dbContext.FeedbackReports.ToList());
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Logger.Error(e, "Error while delete all feedbacks");
            }
        }

        public List<FeedbackReport> GetAllFeedbacksForReport()
        {
            try
            {
                var feedbacks = _dbContext.FeedbackReports.AsQueryable().OrderByDescending(m => m.Id).ToList();
                return feedbacks;
            }
            catch (Exception e)
            {
                Logger.Error(e, "Error while get all feedbacks for report");
                return new List<FeedbackReport>();
            }
        }
    }
}

