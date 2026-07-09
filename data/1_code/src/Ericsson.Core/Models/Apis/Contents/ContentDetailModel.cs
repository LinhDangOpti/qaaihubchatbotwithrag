using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Apis.Contents;

public  class ContentDetailModel
{
    public string Name { get; set; }
    
    public DateTime Saved { get; set; }
    
    public string ContentId { get; set; }
    
    public IDictionary<string, string> Properties { get; set; }
    
}