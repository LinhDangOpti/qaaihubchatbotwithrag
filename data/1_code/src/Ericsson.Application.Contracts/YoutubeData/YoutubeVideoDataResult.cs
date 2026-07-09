namespace Ericsson.Application.Contracts.YoutubeData
{
    public class YoutubeVideoDataResult
    {
        public List<VideoResponse> SuccessfulResults { get; set; } = [];
        public List<string> FailedVideoIds { get; set; } = [];
    }
    
    public class YoutubeApiResponse
    {
        public List<VideoResponse> Items { get; set; }
        public PageInfo PageInfo { get; set; }
    }
    
    public class VideoResponse
    {
        public string Id { get; set; }
        public Snippet Snippet { get; set; }
        public ContentDetails ContentDetails { get; set; }
    }
    
    public class ContentDetails
    {
        public string Duration { get; set; }
    }
    
    public class Snippet
    {
        public string PublishedAt { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Thumbnails Thumbnails { get; set; }
    }
    
    public class Thumbnails
    {
        public Default Default { get; set; }
        public Default Medium { get; set; }
        public Default High { get; set; }
        public Default Standard { get; set; }
        public Default Maxres { get; set; }
    }
    
    public class Default
    {
        public string Url { get; set; }
        public long Width { get; set; }
        public long Height { get; set; }
    }
    
    public class PageInfo
    {
        public int TotalResults { get; set; }
        public int ResultsPerPage { get; set; }
    }
}