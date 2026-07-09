using Newtonsoft.Json;

namespace Ericsson.Core.WebApi.Models.BusinessPortals;

public class CommunitiesFeed
{
    public string Id { get; set; }
}

public class CommunitiesFeedResponse
{
    [JsonProperty("success")]
    public string Success { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }
}