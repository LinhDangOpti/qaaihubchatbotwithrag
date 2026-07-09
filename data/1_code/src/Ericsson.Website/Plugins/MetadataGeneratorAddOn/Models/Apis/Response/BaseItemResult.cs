using System;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;

public class BaseItemResult
{
    public string Status => Enum.GetName(StatusEnum);

    public Status StatusEnum { get; set; }

    public string Message { get; set; }

    public string ContentIdentify { get; set; }

    public string ContentLinkId { get; set; }

}