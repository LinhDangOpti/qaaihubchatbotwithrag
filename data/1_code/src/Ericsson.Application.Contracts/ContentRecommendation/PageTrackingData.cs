namespace Ericsson.Application.Contracts.ContentRecommendation
{
    public class PageTrackingData
    {
        public int ContentId { get; set; }
        public int ContentTypeId { get; set; }
        
        /// <summary>
        /// Total number of times the content has been visited by the user.
        /// </summary>
        public int NumberOfVisits { get; set; }
        
        /// <summary>
        /// Total time spent on the current content in seconds.
        /// </summary>
        public int TimeSpentSeconds  { get; set; }
        
        /// <summary>
        /// Percentage of the content that was scrolled/viewed by the user (0–100).
        /// </summary>
        public double ScrollPercentage  { get; set; }
        
        /// <summary>
        /// UTC timestamp of the user's most recent visit to the content.
        /// </summary>
        public DateTime LastVisitUtc  { get; set; }
        
        /// <summary>
        /// List of category tags in the current content
        /// </summary>
        public int[] ContentTags  { get; set; }
    }
}