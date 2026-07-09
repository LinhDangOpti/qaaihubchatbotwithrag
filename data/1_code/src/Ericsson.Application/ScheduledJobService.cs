using System.Reflection;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Application.Contracts;

namespace Ericsson.Application;

public class ScheduledJobService : IScheduledJobService
{
    private readonly IScheduledJobRepository _scheduledJobRepository;
    private readonly IScheduledJobLogRepository _scheduledJobLogRepository;
    private readonly IPlugInDescriptorRepository _plugInDescriptorRepository; 
    
    public ScheduledJobService(
        IScheduledJobRepository scheduledJobRepository, 
        IScheduledJobLogRepository scheduledJobLogRepository, 
        IPlugInDescriptorRepository plugInDescriptorRepository)
    {
        _scheduledJobRepository = scheduledJobRepository;
        _scheduledJobLogRepository = scheduledJobLogRepository;
        _plugInDescriptorRepository = plugInDescriptorRepository;
    }
    
    public async Task<DateTime> GetLastExecutionTimeAsync(string jobName)
    {
        var job = _scheduledJobRepository.List().FirstOrDefault(i => i.Name == jobName);

        if (job == null)
        {
            return DateTime.UtcNow;
        }

        var maxCount = 10;
        var startIndex = 0;
        long totalCount;
        ScheduledJobLogItem? logItem;

        do
        {
            var result = await _scheduledJobLogRepository.GetAsync(job.ID, startIndex, maxCount);

            totalCount = result.TotalCount;

            var pageResult = result.PagedResult;

            logItem = pageResult.FirstOrDefault(i => i.Status == ScheduledJobExecutionStatus.Succeeded);

            if (logItem != null)
                break;

            startIndex += maxCount;
        } while (startIndex <= totalCount);


        return logItem?.CompletedUtc ?? DateTime.UtcNow;
    }

    public List<ScheduledJob> GetRelatedScheduledJobById(List<string> ids)
    {
        return _scheduledJobRepository.List()
            .Where(j => ids.Any(id => j.ID.Equals(Guid.Parse(id)))).Select(job =>
            {
                var attribute =
                    _plugInDescriptorRepository
                        .Load(Type.GetType(Assembly.CreateQualifiedName(job.AssemblyName, job.TypeName)))
                        .GetAttribute(typeof(ScheduledPlugInAttribute)) as ScheduledPlugInAttribute;
                if (attribute != null)
                {
                    job.Name = attribute.DisplayName;
                }

                return job;
            }).ToList();
    }

    public List<ScheduledJob> GetRelatedScheduledJobByName(List<string> names)
    {
        return _scheduledJobRepository.List()
            .Where(j => names.Any(name => j.Name.Equals(name, StringComparison.OrdinalIgnoreCase))).ToList();
    }
}