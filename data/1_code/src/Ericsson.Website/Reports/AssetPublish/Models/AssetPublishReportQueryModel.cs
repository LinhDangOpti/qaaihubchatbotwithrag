using System;

namespace Ericsson.Website.Reports.AssetPublish.Models;

public class AssetPublishReportQueryModel
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public int RootPage { get; set; }

    public bool PublishedByMe { get; set; }

    public string LanguageBranch { get; set; }

    public int PageSize { get; set; } = 20;

    public int PageNumber { get; set; }
}