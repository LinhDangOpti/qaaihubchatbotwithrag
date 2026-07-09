using EPiServer.DataAbstraction;

namespace Ericsson.Website.Reports.LinkStatus.Models;

public class CreateUpdatedPropertyResult
{
    public string PropertyKey { get; set; }
    public string NewValue { get; set; }
    public string NewLink { get; set; }
    
    public string OriginLink { get; set; }
    
    public int PropertyId { get; set; }
    
    public SoftLink SoftLink { get; set; }
}