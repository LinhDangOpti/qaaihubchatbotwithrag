using System.Collections.Generic;

namespace Ericsson.Core.Models.Translation;

public class PropertyGroup
{
    public string GroupName { get; set; }
    public List<PropertyItem> Properties { get; set; } = new();
}