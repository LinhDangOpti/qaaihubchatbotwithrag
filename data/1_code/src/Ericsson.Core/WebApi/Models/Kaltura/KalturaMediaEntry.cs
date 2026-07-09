namespace Ericsson.Core.WebApi.Models.Kaltura;

public class KalturaMediaEntry
{
    public string Id { get; set; }
    
    public string Name { get; set; }

    public string Description { get; set; }

    public string DataUrl { get; set; }

    public string ThumbnailUrl { get; set; }
    
    public int Duration { get; set; }
    
    public long CreatedAt { get; set; }
}