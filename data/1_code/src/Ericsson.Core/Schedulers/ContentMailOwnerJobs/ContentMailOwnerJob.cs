#nullable enable
using System;
using System.Linq;
using EnumsNET;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs.Models;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs.Services;
using Ericsson.Core.Services.Interfaces.Dds;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs
{
    [ScheduledPlugIn(DisplayName = "Content owner email update job - customized",
        Description =
            "Update content owner mail of specific page type, go to schedule job settings to config the job (/schedule-job-setting)",
        GUID = JobId,
        SortIndex = 1000000)]
    public class ContentMailOwnerJob : EricssonBaseScheduleJob
    {
        public const string JobId = "F694F9C5-5CCD-46FD-B930-9C87785748B2";

        protected override string ExecuteInternal()
        {
            JobLogger.SetLogTime(TimeSpan.FromDays(365));
            var settings = ServiceLocator.Current.GetInstance<IBaseDdsService<ContentOwnerMailDds>>().ListAll()
                .FirstOrDefault();
            if (settings != null)
            {
                OnMessageChanged($"Start running job {settings.JobMode.AsString()}", addToSummary: true);
            }

            var contentMailService = ContentOwnerMailFactory.GetService(settings);
            var result = contentMailService.PopulateContentMail(OnStatusChanged, CancellationToken);
            var failResults = result.UpdatePageResults.Where(_ => _.UpdateState is UpdateMailOwnerState.Error).ToList();
            var summary = result.ToString();
            JobLogger.WriteLog(summary);
            if (!failResults.Any())
            {
                return GetSummary();
            }

            var message = string.Join(" ", failResults.Select(_ => $"<pre> - {_}</pre>"));
            throw new Exception($"Job run has errors, to see full log, download this {GetDownloadLink()}: {message}");
        }
    }
}