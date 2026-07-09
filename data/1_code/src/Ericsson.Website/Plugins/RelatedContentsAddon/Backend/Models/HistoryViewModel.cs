using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.UpdateContentReferences;

namespace Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Models;

public class HistoryViewModel
{
    public IList<LogLinkInfo> LogIds { get; set; }
    
    public HistoryDetailViewModel ActiveHistory { get; set; }
}

public class LogLinkInfo
{
    public ContentReference LogId { get; set; }
    
    public string Url { get; set; }
    
    public  string Name { get; set; }
}

public class HistoryDetailViewModel
{
    public UpdateReferencesResults UpdateReferencesResults { get; set; }

    public string UpdateRequestData { get; set; }
    
    public object UpdateRequest { get; set; }
}