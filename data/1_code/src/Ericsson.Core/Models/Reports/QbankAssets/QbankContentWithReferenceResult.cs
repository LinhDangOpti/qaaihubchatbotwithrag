using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Reports.QbankAssets;

public class QbankContentWithReferenceResult
{
    public int TotalCount { get; set; }
    public IList<QbankContentWithReference> QbankContentWithReferences  = new List<QbankContentWithReference>();
}

public class QbankContentWithReference
{
    public int RefContentId { get; set; }
    public int QbankContentId { get; set; }
    public int QbankId { get; set; }
    public DateTime LastChanged { get; set; }
    public string ChangedBy { get; set; }
    public string Language { get; set; }
    public string QbankUrl { get; set; }
    public string SourceUrl { get; set; }
    public string TypeName { get; set; }
}