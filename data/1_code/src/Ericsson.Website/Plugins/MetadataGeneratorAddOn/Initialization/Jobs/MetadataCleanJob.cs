using System;
using System.Linq;
using EPiServer.Data.Dynamic;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs
{
    [ScheduledPlugIn(DisplayName = "Metadata word cloud clean old page inqueue - customized", 
        GUID = JobId, IntervalLength = 10, IntervalType = ScheduledIntervalType.Days)]
    public class MetadataCleanJob : ScheduledJobBase
    {
        public const string JobId = "E6EE91DB-5CB9-4E56-B838-2A5C27165D1B";
        private readonly IScheduledJobRepository _scheduledJobRepository;
        private readonly IMetadataSettingService _metadataSettingService;

        public MetadataCleanJob(IScheduledJobRepository scheduledJobRepository, IMetadataSettingService metadataSettingService)
        {
            _scheduledJobRepository = scheduledJobRepository;
            _metadataSettingService = metadataSettingService;
        }
        public override string Execute()
        {
            try
            {
                var metadataSettings = _metadataSettingService.GetSettingModel();
                var timeToLiveOfQPage = metadataSettings?.TimeToLiveOfPage ?? 10;
                var lastExecutionTime = _scheduledJobRepository.Get(ScheduledJobId).LastExecution;
                var startDate = DateTime.Now;
                if (startDate < lastExecutionTime.AddDays(timeToLiveOfQPage))
                {
                    return "No page to clean";
                }
                var dds = typeof(MetadataModel).GetOrCreateStore();

                var oldItems = dds.LoadAll<MetadataModel>()
                    .Where(m => m.ModifiedDate.AddDays(timeToLiveOfQPage) < startDate).ToList();
                
                foreach (var metadataModel in oldItems)
                {
                    dds.Delete(metadataModel);
                }
                return $"Clean successfully {oldItems.Count()}";

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return $"Job fail {e.Message}";
            }
        }
    }
}
