using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "ErkPlay block faker", GUID = "792C8EA1-490A-4137-AE23-A0F956465A85",
    Description = "",
    AvailableInEditMode = false)]
public class ErkPlayBlockFaker : BlockData
{
    public virtual string Code { get; set; }
    public virtual string KalturaId { get; set; }
    public virtual string ObjectId { get; set; }
    public virtual string ThumbUrl { get; set; }
}