using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Tools.PortfolioFaker.Models.SelectionFactory;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "rApp filter selection", GUID = "90358318-379F-45E1-B72E-24F8366B5F78",
    Description = "",
    AvailableInEditMode = false)]
public class RAppFilterSelectionBlockFaker : BlockData
{
    [Display(Name = "Name", Order = 10)]
    [SelectOne(SelectionFactoryType = typeof(RAppFilterNameFakerSelectionFactory))]
    public virtual string FilterName { get; set; }

    [Display(Name = "Value", Order = 20)]
    [SelectOne(SelectionFactoryType = typeof(RAppFilterValueFakerSelectionFactory))]
    public virtual string Value { get; set; }
}