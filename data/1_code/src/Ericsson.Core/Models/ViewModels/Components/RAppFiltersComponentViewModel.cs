using System.Collections.Generic;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Models.ViewModels.Components;

public class RAppFiltersComponentViewModel
{
    public ICollection<RAppFilter> Filters { get; set; }

    public object ProductList { get; set; }
}