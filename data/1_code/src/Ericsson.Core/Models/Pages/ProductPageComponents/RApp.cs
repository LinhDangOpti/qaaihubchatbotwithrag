#nullable enable

using System.Collections.Generic;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.Pages.ProductPageComponents;

public class RApp
{
    [JsonProperty("rAPP filters - MANUAL-RAPPS")]
    public Dictionary<string, List<string>?>? RAppFilters { get; set; }
    
    public bool IsNullOrEmpty()
    {
        if (RAppFilters == null || RAppFilters.Count == 0)
        {
            return true;
        }
        
        foreach (var filter in RAppFilters)
        {
            if (filter.Value is { Count: > 0 })
            {
                return false;
            }
        }

        return true;
    }
}