using Ericsson.Core.Models.Search;

namespace Ericsson.GstSearch.Models;

public class GstClickTrackingRequest : IGstClickTrackingRequest
{
    public string ClickUrl { get; set; }

    public string Username { get; set; }
}