using System.Collections.Generic;

namespace Ericsson.Core.Models.Translation;

public class PropertyItem
{
    public string PropertyName { get; set; }
    public string PropertyStringValue { get; set; }
    public string GroupName { get; set; }
    public int Order { get; set; }
    public List<ContentDisplay> NestedContents { get; set; } = new();
    public List<PropertyItem> PropertyListValue { get; set; } = new();
}