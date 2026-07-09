using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "Benefit block faker", GUID = "C7751FAB-AA1E-4262-92BC-F2E56566F7A7",
    Description = "",
    AvailableInEditMode = false)]
public class BenefitBlockFaker : BlockData
{
    public virtual string Description { get; set; }

    public virtual string Title { get; set; }
    
    public virtual int SortOrder { get; set; }
}