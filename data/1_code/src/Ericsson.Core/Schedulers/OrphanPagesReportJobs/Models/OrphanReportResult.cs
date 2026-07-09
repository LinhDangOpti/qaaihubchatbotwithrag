namespace Ericsson.Core.Schedulers.OrphanPagesReportJobs.Models;

public class OrphanReportResult
{
    public OrphanReportPerformanceInfo ContentsHasNoPropertyListReferTo { get; set; }

    public OrphanReportPerformanceInfo ContentsHasSoftLinkReferTo { get; set; }

    public OrphanReportPerformanceInfo ContentsHasNoSoftLinkReferTo { get; set; }

    public OrphanReportPerformanceInfo ContentsHasPropertyListReferTo { get; set; }
}