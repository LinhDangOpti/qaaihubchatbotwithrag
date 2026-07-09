using EPiServer.DataAbstraction;

namespace Ericsson.Application.Contracts;

public interface IScheduledJobService
{
    /// <summary>
    /// Get last execution time (UTC) of scheduled job. Fallback to DateTime.UtcNow if no data available
    /// </summary>
    /// <param name="jobName"></param>
    /// <returns></returns>
    Task<DateTime> GetLastExecutionTimeAsync(string jobName);

    /// <summary>
    /// Get scheduled jobs base on given Id
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    List<ScheduledJob> GetRelatedScheduledJobById(List<string> ids);

    /// <summary>
    /// Get scheduled jobs base on given names
    /// </summary>
    /// <param name="names"></param>
    /// <returns></returns>
    List<ScheduledJob> GetRelatedScheduledJobByName(List<string> names);
}