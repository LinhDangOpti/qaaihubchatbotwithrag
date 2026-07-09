namespace Ericsson.Core.Models.Interfaces
{
    public interface IHasYoutubeMicroData
    {
        string Title { get; set; }
        string UploadDate { get; set; }
        string Duration { get; set; }
        string Description { get; set; }
        string ThumbnailUrl { get; set; }
    }
}