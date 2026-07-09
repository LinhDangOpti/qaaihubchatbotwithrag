namespace Ericsson.Application.Contracts.YoutubeData
{
    public interface IYoutubeDataService
    {
        /// <summary>
        /// Fetches metadata for multiple YouTube videos in batches (used in scheduled jobs).
        /// </summary>
        /// <param name="youtubeIds">youtube ids in youtube url</param>
        Task<YoutubeVideoDataResult> FetchVideoMetadataAsync(List<string> youtubeIds);
    }
}