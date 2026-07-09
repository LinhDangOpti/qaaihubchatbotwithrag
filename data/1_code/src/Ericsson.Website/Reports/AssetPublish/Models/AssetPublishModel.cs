using System;

namespace Ericsson.Website.Reports.AssetPublish.Models;

public class AssetPublishModel
{
    public int QbankId { get; set; }
    public string QbankUrl { get; set; }
    public string SourceUrl { get; set; }
    public string LastChanged { get; set; }
    public string ChangedBy { get; set; }
    public string Language {get; set;}
    public string TypeName { get; set; }
}