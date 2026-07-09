using System;
using System.Collections.Generic;

namespace Ericsson.Core.Schedulers.OrphanPagesReportJobs.Models;

public class OrphanReportPerformanceInfo
{
    public TimeSpan TotalTime { get; set; }

    public IEnumerable<RelatedContentInfoData> Items { get; set; }
}