using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "Link block faker", GUID = "79B824EF-15F7-4213-99CC-6CD2D6086D2A",
    Description = "",
    AvailableInEditMode = false)]
public class LinkBlockFaker : BlockData
{
    public virtual string UrlText { get; set; }
    public virtual string Url { get; set; }
}