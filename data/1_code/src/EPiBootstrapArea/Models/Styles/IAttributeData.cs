using System.Collections.Generic;

namespace EPiBootstrapArea.Models.Styles;

public interface IAttributeData
{
    public int? StyleSpeed { get; set; }
    public string StyleOrientation { get; set; }
    public Dictionary<string, string> GetAttributesData();
}