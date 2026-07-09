using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using Moq;

namespace Ericsson.Application.Tests;

public class ScheduledJobServiceTests
{
    private static List<ScheduledJob> _jobs;
    private DateTime _dateTime;
    private Mock<IServiceProvider> _mockServiceProvider;
    private Mock<IScheduledJobRepository> _mockScheduledJobRepository;
    private Mock<IScheduledJobLogRepository> _mockScheduledJobLogRepository;
    private Mock<IPlugInDescriptorRepository> _mockPlugInDescriptorRepository;
    private ScheduledJobService _scheduledJobService;
    
    [SetUp]
    public void Setup()
    {
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockScheduledJobRepository = new Mock<IScheduledJobRepository>();
        _mockScheduledJobLogRepository = new Mock<IScheduledJobLogRepository>();
        _mockPlugInDescriptorRepository = new Mock<IPlugInDescriptorRepository>();
        
        _dateTime = new DateTime(2025, 2, 17, 12, 0, 0, DateTimeKind.Utc);
        
        _jobs =
        [
            new ScheduledJob(Guid.NewGuid(), "Job 1", true, _dateTime.AddHours(-1), _dateTime.AddHours(1), false,
                null, ScheduledIntervalType.Hours, 2, null, true, null, null, null),

            new ScheduledJob(Guid.NewGuid(), "Job 2", true, _dateTime.AddHours(-1), _dateTime.AddHours(1), false,
                null, ScheduledIntervalType.Hours, 2, null, true, null, null, null),

            new ScheduledJob(Guid.NewGuid(), "Job 3", true, _dateTime.AddHours(-1), _dateTime.AddHours(1), false,
                null, ScheduledIntervalType.Hours, 2, null, true, null, null, null)

        ];

        // Setup mock
        _mockServiceProvider.Setup(x => x.GetService(typeof(IScheduledJobRepository)))
            .Returns(_mockScheduledJobRepository.Object);
        _mockServiceProvider.Setup(x => x.GetService(typeof(IScheduledJobLogRepository)))
            .Returns(_mockScheduledJobLogRepository.Object);
        
        _mockScheduledJobRepository.Setup(x => x.List()).Returns(_jobs);
        
        ServiceLocator.SetServiceProvider(_mockServiceProvider.Object);

        _scheduledJobService = new ScheduledJobService(
            _mockScheduledJobRepository.Object,
            _mockScheduledJobLogRepository.Object, 
            _mockPlugInDescriptorRepository.Object);
    }

    [Test]
    public void GetLastExecutionTime_WhenJobNotFound_ShouldReturnDateTimeNow()
    {
        // Act
        var result = _scheduledJobService.GetLastExecutionTimeAsync("NonExistedJob").Result;
    
        // Assert
        Assert.AreEqual(result.Day, DateTime.UtcNow.Day);
        Assert.AreEqual(result.Year, DateTime.UtcNow.Year);
    }
    
    [Test]
    public void GetLastExecutionTime_WhenJobFound_ShouldReturnJobCompleteTime()
    {
        // Arrange
        var dateTime = DateTime.UtcNow.AddHours(-1);
        var scheduledJobItems = new List<ScheduledJobLogItem>()
        {
            new()
            {
                Status = ScheduledJobExecutionStatus.Succeeded,
                CompletedUtc = dateTime
            }
        };
        var pageScheduleResults = new PagedScheduledJobLogResult(scheduledJobItems, 1);
        _mockScheduledJobLogRepository.Setup(x => x.GetAsync(It.IsAny<Guid>(), It.IsAny<long>(), It.IsAny<int>()))
            .ReturnsAsync(pageScheduleResults);
    
        // Act
        var result = _scheduledJobService.GetLastExecutionTimeAsync("Job 1").Result;
    
        // Assert
        Assert.AreEqual(dateTime, result);
    }
    
    [Test]
    public void GetRelatedScheduledJobByName_WhenJobNotFound_ShouldReturnNone()
    {
        // Act
        var result = _scheduledJobService.GetRelatedScheduledJobByName(new List<string>()
        {
            "NonExistedJob"
        });
    
        // Assert
        Assert.IsEmpty(result);
    }
    
    [Test]
    public void GetRelatedScheduledJobByName_WhenJobFound_ShouldReturnListOfJobs()
    {
        // Act
        var result = _scheduledJobService.GetRelatedScheduledJobByName(new List<string>()
        {
            "Job 1",
            "Job 2"
        });
    
        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.That(result.Any(job => job.Name == "Job 1"));
        Assert.That(result.Any(job => job.Name == "Job 2"));
    }
    
[Test]
    public async Task GetLastExecutionTimeAsync_ReturnsCurrentDateTime_WhenNoSucceededLogItemsExist()
    {
        //Arrange
        var jobName = "JobWithoutSucceededLogs";
        var jobId = Guid.NewGuid();
        var job = new ScheduledJob { Name = jobName, ID = jobId };
        var expectedDateTime = new DateTime(2025, 2, 17, 12, 0, 0, DateTimeKind.Utc);
        var pagedScheduledJobLogResult = new PagedScheduledJobLogResult( new List<ScheduledJobLogItem>
        {
            new()
            {
                Status = ScheduledJobExecutionStatus.Succeeded,
                Message = "This is a message",
                CompletedUtc = expectedDateTime,
            },
            new()
            {
                Status = ScheduledJobExecutionStatus.Succeeded,
                Message = "This is a message",
                CompletedUtc = DateTime.UtcNow
            }
        }, 2);
        
        _mockScheduledJobRepository.Setup(repo => repo.List()).Returns(new List<ScheduledJob> { job });
        
        _mockScheduledJobLogRepository
            .Setup(repo => repo.GetAsync(jobId, 0, 10))
            .ReturnsAsync(pagedScheduledJobLogResult);
        
        //Act
        var result = await _scheduledJobService.GetLastExecutionTimeAsync(jobName);
    
        //Asser
        Assert.AreEqual(expectedDateTime, result);
    }
    
    [Test]
    public void GetRelatedScheduledJobById_ReturnsEmptyList_WhenNoMatchingIdsExist()
    {
        var jobId = Guid.NewGuid();
        _mockScheduledJobRepository.Setup(repo => repo.List()).Returns(new List<ScheduledJob> { new() { ID = jobId } });
    
        var result = _scheduledJobService.GetRelatedScheduledJobById([Guid.NewGuid().ToString()]);
    
        Assert.IsEmpty(result);
    }
    
    [Test]
    public void GetRelatedScheduledJobByName_ReturnsEmptyList_WhenNoMatchingNamesExist()
    {
        _mockScheduledJobRepository.Setup(repo => repo.List()).Returns(new List<ScheduledJob> { new() { Name = "NonMatchingJob" } });
    
        var result = _scheduledJobService.GetRelatedScheduledJobByName(["UnrelatedJob"]);
    
        Assert.IsEmpty(result);
    }
    
    [Test]
    public void GetRelatedScheduledJobById_ThrowsFormatException_WhenInvalidIdProvided()
    {
        Assert.Throws<FormatException>(() => _scheduledJobService.GetRelatedScheduledJobById(["InvalidGuid"]));
    }
    
}