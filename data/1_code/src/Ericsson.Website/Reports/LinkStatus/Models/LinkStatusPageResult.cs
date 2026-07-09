using System.Collections.Generic;
using EPiServer.DataAbstraction;

namespace Ericsson.Website.Reports.LinkStatus.Models;

public class LinkStatusPageResult
{
    public IList<SoftLink> Links { get; set; }
    
    public int Total { get; set; }
    
    public int Offset { get; set; }
    
    
    public int Limit { get; set; }
}