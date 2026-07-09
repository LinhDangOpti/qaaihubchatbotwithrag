using System.Collections.Generic;

namespace Ericsson.Website.Reports.LinkStatus.Models;

public class ReplaceBrokenLinkResult
{
    public string BrokenLink { get; set; }
    public string ReplaceLink { get; set; }
    public List<ContentModel> Contents { get; set; }
}