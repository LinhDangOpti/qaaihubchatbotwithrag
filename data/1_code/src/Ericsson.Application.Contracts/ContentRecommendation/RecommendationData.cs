namespace Ericsson.Application.Contracts.ContentRecommendation
{
    public class RecommendationData
    {
        public int ContentId { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Description { get; set; } 
        public string ImageMarkup { get; set; } 
    }
}