namespace Ericsson.Core.Models.Search;

public interface IGstClickTrackingRequest
{
    string ClickUrl { get; set; }

    string Username { get; set; }
}