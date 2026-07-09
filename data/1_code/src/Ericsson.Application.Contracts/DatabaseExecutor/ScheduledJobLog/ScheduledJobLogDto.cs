using EPiServer.DataAbstraction;
using EPiServer.Scheduler;

namespace Ericsson.Application.Contracts.DatabaseExecutor.ScheduledJobLog;

public class ScheduledJobLogDto
{
    public string ScheduleJobName { get; set; }

    public Guid ScheduleJobGuid { get; set; }

    public ScheduledJobExecutionStatus Status { get; set; }

    public string Message { get; set; }

    public DateTime CompletedUtc { get; set; }

    public TimeSpan? Duration { get; set; }

    public ScheduledJobTrigger Trigger { get; set; }

    public string Server { get; set; }
}