using Newtonsoft.Json;

namespace Ericsson.Core.WebApi.Models.Kaltura;

public class MediaGetRequest
{
    public MediaGetRequest()
    {
        Format = 1;
    }

    [JsonProperty("entryId")]
    public string EntryId { get; set; }

    [JsonProperty("version")]
    public int Version { get; set; }

    [JsonProperty("format")]
    public int Format { get; set; }

    [JsonProperty("ks")]
    public string KS { get; set; }
}