using System;
using System.Threading;
using EPiServer.DataAbstraction;
using EPiServer.Logging;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Core.Services.RecentlyChangedContents;

namespace Ericsson.Core.Schedulers.CleanRecentlyPublishedItems;

[ScheduledPlugIn(DisplayName = "Clean old changed items - customized", Description =
    "Remove out date Changed item in database (configuration link /recently-changed-contents)",
    GUID = JobId,
    IntervalType = ScheduledIntervalType.Days, IntervalLength = 1)]
public class CleanRecentlyChangedItemsJob : ScheduledJobBase
{
    public const string JobId = "52B8AA73-4E6F-49DB-9762-2B8017D9A701";
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly IRecentlyChangedContentService _recentlyChangedContentService;
    private readonly IRecentlyChangedDdsService _recentlyChangedDdsService;

    private readonly ILogger _logger;
    private readonly IScheduledJobRepository _jobRepository;

    public CleanRecentlyChangedItemsJob(IRecentlyChangedContentService recentlyChangedContentService, IScheduledJobRepository jobRepository,
    IRecentlyChangedDdsService recentlyChangedDdsService)
    {
        _recentlyChangedContentService = recentlyChangedContentService;
        _jobRepository = jobRepository;
        _recentlyChangedDdsService = recentlyChangedDdsService;
        _cancellationTokenSource = new CancellationTokenSource();
        _logger = LogManager.GetLogger(typeof(CleanRecentlyChangedItemsJob));
    }

    public override string Execute()
    {
        try
        {
            var currentJob = _jobRepository.Get(Guid.Parse(JobId));
            if (currentJob == null)
            {
                return $"Can not find job {JobId}";
            }
            var settings = _recentlyChangedDdsService.GetOrCreateSetting();

            var startTime = DateTime.UtcNow;
            var endTime = startTime.AddHours(-settings.TotalHoursToKeepItem);
            var removeResults = _recentlyChangedContentService.RemoveChangedContentsAsync(DateTime.MinValue, endTime,
                cancellationToken: _cancellationTokenSource.Token).Result;

            return $"Remove total {removeResults} items before {endTime}";
        }
        catch (Exception e)
        {
            _logger.Error("Clean recently Changed items job error", e);
            throw;
        }
    }


    public override void Stop()
    {
        _cancellationTokenSource.Cancel();
        base.Stop();
    }
}