using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "rApp filter option", GUID = "B6324749-1F7E-4F48-B001-F3E21B350E0B",
    Description = "",
    AvailableInEditMode = false)]
public class RAppFilterDictionaryBlockFaker : BlockData
{
    [Display(Name = "Name", Order = 10)]
    public virtual string FilterName { get; set; }

    [Display(Name = "Values", Order = 20)]
    public virtual IList<string> Values { get; set; }
}