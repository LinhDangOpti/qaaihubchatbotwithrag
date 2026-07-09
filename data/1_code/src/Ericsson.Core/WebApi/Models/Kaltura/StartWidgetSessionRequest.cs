using Newtonsoft.Json;

namespace Ericsson.Core.WebApi.Models.Kaltura;

public class StartWidgetSessionRequest
{
    public StartWidgetSessionRequest()
    {
        Format = 1;
    }

    [JsonProperty("widgetId")]
    public string WidgetId { get; set; }

    [JsonProperty("expiry")]
    public int Expiry { get; set; }

    [JsonProperty("format")]
    public int Format { get; set; }
}

public class StartWidgetSessionResponse
{
    [JsonProperty("partnerId")]
    public string PartnerId { get; set; }

    [JsonProperty("ks")]
    public string KS { get; set; }

    [JsonProperty("userId")]
    public string UserId { get; set; }

    [JsonProperty("objectType")]
    public string ObjectType { get; set; }
}