using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnumsNET;
using EPiServer.DataAbstraction;
using EPiServer.Find.Helpers.Text;
using EPiServer.PlugIn;
using EPiServer.Web;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Core.Services.Interfaces.Repository;

namespace Ericsson.Core.Schedulers.SendJobFailNotifications;

[ScheduledPlugIn(GUID = "AA56C42D-C778-4200-9C7A-E69D38DD11A7",
    DisplayName = "Send Failing job notification - customized",
    Description = "Send mail to notify user when any job got error")]
public class SendJobFailNotification : EricssonBaseScheduleJobAsync
{
    private readonly IMailService _mailService;
    private readonly ISettingRepository _settingRepository;
    private readonly ISiteDefinitionRepository _siteDefinitionRepository;
    private readonly GeneralConfiguration _generalConfiguration;
    private readonly IEricssonLogRepository _ericssonLogRepository;
    private readonly IWebsiteLogger _logger;
    private readonly IDatabaseExecutorService _databaseExecutorService;
    
    public SendJobFailNotification(IMailService mailService, ISettingRepository settingRepository,
        ISiteDefinitionRepository siteDefinitionRepository, GeneralConfiguration generalConfiguration,
        IEricssonLogRepository ericssonLogRepository, IWebsiteLogger logger, IDatabaseExecutorService databaseExecutorService)
    {
        _mailService = mailService;
        _settingRepository = settingRepository;
        _siteDefinitionRepository = siteDefinitionRepository;
        _generalConfiguration = generalConfiguration;
        _ericssonLogRepository = ericssonLogRepository;
        _logger = logger;
        _databaseExecutorService = databaseExecutorService;
    }

    protected override async Task<string> ExecuteAsync()
    {
        var globalSiteSettings = _settingRepository.GetGlobalSiteSettings();

        if (globalSiteSettings.DisableJobFailNotification)
        {
            return "Send mail job settings is disable in site setting";
        }

        if (globalSiteSettings.JobNotificationEmails?.Any() != true)
        {
            return "No email is config in app settings, job won't run";
        }

        var lastExecuteTime = _databaseExecutorService.GetLastSuccessfulJobExecutionTime(ScheduledJobId);

        var jobStartTime = DateTime.UtcNow;
        var jobInfo = $"from {lastExecuteTime} to {jobStartTime}";
        OnStatusChanged($"Start fetching fail jobs {jobInfo}");

        var jobResult = await GetFailedJobMessageAsync(globalSiteSettings, lastExecuteTime, jobStartTime, jobInfo);

        var formResult = await GetFailedFormSubmissionMessageAsync(globalSiteSettings, lastExecuteTime, jobStartTime, jobInfo);

        if (string.IsNullOrEmpty(jobResult) && string.IsNullOrEmpty(formResult))
        {
            return "No failed jobs and form submissions found.";
        }
        
        var mailBody = new StringBuilder()
            .Append(jobResult)
            .Append(formResult);

        var mailList = globalSiteSettings.JobNotificationEmails;

        var mailRequest = new MailRequest
        {
            Body = mailBody.ToString(),
            Subject = $"Failing job notification [{_generalConfiguration.Environment}]",
            SenderName = $"Ericsson {_generalConfiguration.Environment}",
            CcTo = mailList
        };
        
        // need to wait 5 second to flush cancel message to user
        OnStatusChanged("Mail will be sent in next 3 seconds, can not stop the job after this step");
        await ThrowIfCancellationRequestedAsync(5000);

        OnStatusChanged($"Sending mail to {string.Join(",", mailList)} (this step is unstoppable)");

        var notificationResults = await _mailService.SendAsync(mailRequest);
        if (!notificationResults)
        {
            throw new Exception($"Send mail got error, check the logs for more detail");
        }

        await ThrowIfCancellationRequestedAsync();

        return $"Send mail to {mailList.Count} users successfully";
    }

    private async Task<string> GetFailedJobMessageAsync(SiteSettingsPage globalSiteSettings,
        DateTime lastExecuteTime,
        DateTime jobStartTime,
        string jobInfo)
    {
        try
        {
            await ThrowIfCancellationRequestedAsync(1000);

            var failJobs = _databaseExecutorService.GetFailedJobs(lastExecuteTime, jobStartTime)
                .Where(i => i.ScheduleJobGuid != ScheduledJobId)
                .OrderBy(i => i.ScheduleJobName)
                .ToList();

            if (!failJobs.Any())
            {
                return string.Empty;
            }

            await ThrowIfCancellationRequestedAsync();
            var jobLogsGrouping = failJobs.GroupBy(i => i.ScheduleJobGuid).ToList();
            OnStatusChanged($"Total jobs fail {jobLogsGrouping.Count}");

            var mailBody = new StringBuilder($"<h3>Failing job notification</h3>")
                .Append($"<p><b>Total {jobLogsGrouping.Count} job(s) got error {jobInfo}</b></p>")
                .Append("<ol>");

            var host = GetEditHost();
            foreach (var jobLogById in jobLogsGrouping)
            {
                await ThrowIfCancellationRequestedAsync(200);
                var jobError = new StringBuilder("<li>");//start

                if (!jobLogById.Any())
                {
                    continue;
                }

                var job = jobLogById.First();
                jobError.Append(
                        $" <p> Job: <a href='{GetScheduleJobUrl(job.ScheduleJobGuid)}'>{job.ScheduleJobName}</a></p>")
                    .Append($"<ol class='group-error-detail'>");
                var jobLogs = jobLogById.OrderByDescending(i => i.CompletedUtc).ToList();
                foreach (var logsByMessage in jobLogs.GroupBy(_ => RemoveDownloadLinkFromMessage(_.Message)))
                {
                    var lastError = logsByMessage.First();

                    jobError
                        .Append("<li>")
                        .Append($"{lastError.CompletedUtc.Add(-(lastError.Duration ?? TimeSpan.Zero)).ToString("MMM d, yyyy, HH:mm")}")
                        .Append("<ul class='error-detail'>") // start detail
                        .Append($"<li>Error status: {GetJobStatus(lastError.Status)}</li>")
                        .Append(
                            $"<li><p style='margin-left: 0px'>Message: {lastError.Message.StripHtml().GetSubStringWithFullWords(150, out var isTruncated)}{(isTruncated ? "..." : string.Empty)}</p>")
                        .Append("</li>")
                        .Append("</ul>") // end detail
                        .Append("</li>");
                }

                jobError.Append("</ol>");

                jobError.Append("</li>");//end
            
                mailBody.Append(jobError);
                mailBody.AppendLine();
            }

            mailBody.Append("</ol>");
            return mailBody.ToString();
        }
        catch (Exception e)
        {
            _logger.Error(e, "Unable to generate failing job report");
        }

        return string.Empty;
    }

    private async Task<string> GetFailedFormSubmissionMessageAsync(SiteSettingsPage globalSiteSettings,
        DateTime lastExecuteTime, DateTime jobStartTime, string jobInfo)
    {
        try
        {
            await ThrowIfCancellationRequestedAsync(1000);

            var failSubmissions =
                await _ericssonLogRepository.Get(lastExecuteTime, jobStartTime);

            if (!failSubmissions.Any())
            {
                return string.Empty;
            }

            await ThrowIfCancellationRequestedAsync();

            var groupByFormIdList = failSubmissions.GroupBy(i => i.ContentId).ToList();

            OnStatusChanged($"Total form fail {groupByFormIdList.Count}");

            var mailContent = new StringBuilder($"<h3>Failing form submission</h3>")
                .Append($"<p><b>Total {groupByFormIdList.Count} forms(s) got error {jobInfo}</b></p>")
                .Append("<ul>");

            var index = 1;

            foreach (var groupByFormId in groupByFormIdList)
            {
                await ThrowIfCancellationRequestedAsync(200);

                if (!groupByFormId.Any())
                {
                    continue;
                }

                var log = groupByFormId.First();
                var formLogs = groupByFormId.OrderBy(i => i.CreatedAtUtc).ToList();
                var lastError = formLogs.Last();

                var errorDetails = new StringBuilder("<li>");

                errorDetails.Append(
                        $" <p>{index}. Form: <a href='{GetFormEditUrl(log.ContentId.Value)}'>{log.ContentId}</a>")
                    .Append(
                        $" : {formLogs.Count} error(s) with last message at {lastError.CreatedAtUtc.Value.ToString("MMM d, yyyy, HH:mm")} </p>")
                    .Append("<ul>");

                errorDetails
                    .Append($"<li><p style='margin-left: 0px'>Last Message: {lastError.Message.GetSubStringWithFullWords(100, out _)}...</p>")
                    .Append("</li>")
                    .Append("</ul>")
                    .Append("</li>");

                mailContent.Append(errorDetails);
                mailContent.AppendLine();

                index++;
            }

            mailContent.Append("</ul>");

            return mailContent.ToString();
        }
        catch (Exception e)
        {
            _logger.Error(e, "Unable to generate failing form submission report");
        }

        return string.Empty;
    }

    private string GetJobStatus(ScheduledJobExecutionStatus status)
    {
        return status switch
        {
            ScheduledJobExecutionStatus.Aborted => "The job was aborted during a server shutdown",
            ScheduledJobExecutionStatus.Failed => "The execution failed",
            ScheduledJobExecutionStatus.UnableToStart => "The job was unable to be started",
            ScheduledJobExecutionStatus.Unknown => "The outcome of the execution is unknown",
            _ => status.AsString()
        };
    }

    private string GetScheduleJobUrl(Guid jobId)
    {
        return $"{GetEditHost()}EPiServer/EPiServer.Cms.UI.Admin/default#/ScheduledJobs/detailScheduledJob/{jobId}";
    }

    private string GetFormEditUrl(int formId)
    {
        return $"{GetEditHost()}EPiServer/CMS/#context=epi.cms.contentdata:///{formId}&viewsetting=viewlanguage:///en";
    }

    private Uri GetEditHost()
    {
        var globalSite = _siteDefinitionRepository.List().First();
        var host = globalSite.Hosts.FirstOfType(HostDefinitionType.Edit) ??
                   globalSite.Hosts.FirstOfType(HostDefinitionType.Primary);

        return host.Url;
    }
    
    private string RemoveDownloadLinkFromMessage(string message)
    {
        message = message.Split("See more information here").FirstOrDefault() ?? "";
        return message;
    }
}