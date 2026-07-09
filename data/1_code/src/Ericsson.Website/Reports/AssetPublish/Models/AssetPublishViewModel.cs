using System.Collections.Generic;
using EPiServer.DataAbstraction;

namespace Ericsson.Website.Reports.AssetPublish.Models;

public class AssetPublishViewModel
{
    public IList<LanguageBranch> LanguageBranches { get; set; }

    public string StartDate { get; set; }

    public string EndDate { get; set; }
}