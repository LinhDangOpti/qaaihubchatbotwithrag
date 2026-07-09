using System.ComponentModel.DataAnnotations;
using System.Globalization;
using EPiServer.Core;

namespace Ericsson.Website.Reports.LinkStatus.Models;

public class ReplaceLinkModel
{
    public ContentReference ContentId { get; set; }
    public string BrokenLink { get; set; }
    
    [Required]
    [Range(0, int.MaxValue)]
    public int PropertyId { get; set; }
    
    public string ReplaceLink { get; set; }
    public CultureInfo OwnerLanguage { get; set; }
    public ContentReference RootPageId { get; set; }
    
}