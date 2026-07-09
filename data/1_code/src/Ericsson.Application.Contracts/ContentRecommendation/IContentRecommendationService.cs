namespace Ericsson.Application.Contracts.ContentRecommendation
{
    public interface IContentRecommendationService
    {
        Task<List<RecommendationData>> GetPageRecommendations(List<PageTrackingData> pageTrackingDataList, int currentContentId0);
    }
}