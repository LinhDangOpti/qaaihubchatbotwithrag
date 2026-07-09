using System.Collections.Generic;

namespace Ericsson.Core.Models.Translation;

public class ContentDisplay
{
    public string ContentName { get; set; }
    public int ContentId { get; set; }
    public List<PropertyItem> Properties { get; set; } = new();
}