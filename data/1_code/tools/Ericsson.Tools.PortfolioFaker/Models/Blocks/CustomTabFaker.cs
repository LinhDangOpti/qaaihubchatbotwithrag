using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "Custom tab faker", GUID = "9083B829-1127-4A28-8B5D-F01D9B6E2729",
    Description = "",
    AvailableInEditMode = false)]
public class CustomTabFaker : BlockData
{
    public virtual string Name { get; set; }
    
    public virtual XhtmlString Content { get; set; }
    
    public virtual int SortOrder { get; set; }
}