using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Core.Models.Blocks;

/// <summary>
/// Store information of cookie purpose such as description.
/// Consent Manager does not provide purpose description in API. This class will be used in site setting as fallback data
/// in case we can't get data. It matches by name in cookie list and show description 
/// </summary>
[ContentType(DisplayName = "Cookie purpose", GUID = "E7381515-DF12-4CC2-9F6E-E95A680F543C",
    Description = "Store cookie purpose information: description, mapping name",
    Order = 40,
    AvailableInEditMode = false,
    GroupName = Global.TypeGroupNames.Default)]
public class CookiePurposeBlock : BlockData
{
    [CultureSpecific]
    [Display(Order = 10)]
    public virtual string Name { get; set; }
    
    [CultureSpecific]
    [Display(Order = 20)]
    public virtual string DisplayName { get; set; }
    
    [CultureSpecific]
    [Display(Order = 30)]
    public virtual string Description { get; set; }
}