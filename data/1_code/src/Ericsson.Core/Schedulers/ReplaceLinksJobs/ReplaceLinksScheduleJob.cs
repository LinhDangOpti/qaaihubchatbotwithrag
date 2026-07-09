#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.DataAbstraction;
using EPiServer.Logging;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Configuration;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.UpdateContentReferences;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.ContentsUpdate;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Core.Services.UpdateContentServices;
using Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using UpdateStatus = Ericsson.Core.Services.ContentsUpdate.Models.Bases.UpdateStatus;

namespace Ericsson.Core.Schedulers.ReplaceLinksJobs;

[ScheduledPlugIn(DisplayName = "Replace links jobs - customized",
    Description = "Replace internal or external links from one to another",
    GUID = JobGuid)]
public class ReplaceLinksScheduleJob : EricssonBaseScheduleJobAsync
{
    private readonly ILinkChangesStoreService _linkChangesStoreService;
    private readonly IUpdateContentsService _updateContentsService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IScheduledJobRepository _scheduledJobRepository;
    private readonly IMailService _mailService;
    private readonly ISiteDefinitionRepository _siteDefinitionRepository;
    private readonly GeneralConfiguration _generalConfiguration;
    public const string JobGuid = "FBAE5398-B5F6-4C12-A941-937B2C9DBD14";

    public ReplaceLinksScheduleJob(ILinkChangesStoreService linkChangesStoreService,
        IUpdateContentsService updateContentsService, IHttpContextAccessor httpContextAccessor,
        IScheduledJobRepository scheduledJobRepository, IMailService mailService,
        ISiteDefinitionRepository siteDefinitionRepository, GeneralConfiguration generalConfiguration)
    {
        _linkChangesStoreService = linkChangesStoreService;
        _updateContentsService = updateContentsService;
        _httpContextAccessor = httpContextAccessor;
        _scheduledJobRepository = scheduledJobRepository;
        _mailService = mailService;
        _siteDefinitionRepository = siteDefinitionRepository;
        _generalConfiguration = generalConfiguration;
    }

    protected override async Task<string> ExecuteAsync()
    {
        var clock = Stopwatch.StartNew();
        var lastJobRun = _scheduledJobRepository.Get(ScheduledJobId).LastExecution.ToUniversalTime();
        var allConfigLinks = _linkChangesStoreService.GetLinksConfig()
            .OrderByDescending(s => s.CreatedDate).ToList();

        var linkChangesConfigurationBases = allConfigLinks.Where(s => s.CreatedDate >= lastJobRun).ToList();

        var outdatedLinks = allConfigLinks.Where(s => s.CreatedDate < lastJobRun).ToList();
        RemoveOutdatedLinks(outdatedLinks);

        if (linkChangesConfigurationBases.Count == 0)
        {
            return "There are no link changes configured";
        }

        PrepareJobContext();
        var updateResults = new List<UpdateResultModel>();
        SummaryMessage.Append("<b>Update Results:<b><ul> ");

        var totalProcessed = 0;
        foreach (var linkChangesConfiguration in linkChangesConfigurationBases)
        {
            totalProcessed++;
            OnMessageChanged($"Total processed items: {totalProcessed}/{linkChangesConfigurationBases.Count}");
            var updateResult = await ReplaceLinkInternally(linkChangesConfiguration);
            updateResults.Add(updateResult);
            var isError = updateResult.Status is JobResultStatus.Error;
            SummaryMessage.Append(
                $"<li style=\"color:{(isError ? "red" : "green")}\">" +
                $"<p>Update at {DateTime.UtcNow} is {(isError ? "Error" : "Success")} " +
                $"{(!string.IsNullOrWhiteSpace(updateResult.Message) ? $" - {updateResult.Message}" : string.Empty)}");
            if (updateResult.UpdateReferencesResults != null)
            {
                SummaryMessage.Append(
                    $"<a target=\"_blank\" href=\"{updateResult.UpdateReferencesResults?.DownloadUrl}\"> history link</a>");
            }
            else
            {
                SummaryMessage.Append(
                    $" - This error is: Un-expected error occurred while updating link changes - no history was created. " +
                    $"- update information {JsonConvert.SerializeObject(linkChangesConfiguration)}");
            }

            SummaryMessage.Append("</p></li>");
        }

        SummaryMessage.Append("</ul>");

        var totalFails = updateResults.Count(s => s.Status == JobResultStatus.Error);
        var totalSuccesses = updateResults.Count(s => s.Status == JobResultStatus.Success);
        SummaryMessage.Insert(0,
            $"<p><strong>Total Configurations: {updateResults.Count} - <span style='color:red'>Fails: {totalFails} </span> - <span style='color:green'>Success: {totalSuccesses}</span></strong></p>");
        var message = SummaryMessage.ToString();
        var mailAttribute = new EmailAddressAttribute();
        var mailGroups = linkChangesConfigurationBases.Select(s => s.ChangedBy)
            .Where(s => mailAttribute.IsValid(s)).ToList();

        OnMessageChanged($"Start send mail to {string.Join(",", mailGroups)}");
        await SendMailAsync(mailGroups);
        if (totalFails > 0)
        {
            throw new Exception(message);
        }

        return message;
    }

    private async Task<UpdateResultModel> ReplaceLinkInternally(LinkChangesConfigurationBase linkChangesConfiguration)
    {
        var updateResult = new UpdateResultModel
        {
            Key = linkChangesConfiguration.Id.ToString(),
        };
        try
        {
            OnMessageChanged(
                $"Processing link changes: {linkChangesConfiguration.ChangedBy}-{linkChangesConfiguration.ReplaceFrom}-{linkChangesConfiguration.ReplaceTo}");
            var updateInfos = new List<IUpdateInfo>();
            UpdateRequestModel requestModel;
            switch (linkChangesConfiguration)
            {
                case ExternalLinkChangesConfiguration externalLinkChangesConfiguration:
                    updateInfos.AddRange(linkChangesConfiguration.RelatedContentReferences.Select(s =>
                        new ReplaceExternalInfo(s, externalLinkChangesConfiguration.ReplaceFrom,
                            externalLinkChangesConfiguration.ReplaceTo,
                            externalLinkChangesConfiguration.ReplacementMode))
                    );
                    requestModel = new ReplaceExternalLinkModel
                    {
                        ReplacementMode = externalLinkChangesConfiguration.ReplacementMode,
                        ForceUpdate = externalLinkChangesConfiguration.ForceUpdate,
                        IgnoreValidationErrorIds = externalLinkChangesConfiguration.IgnoreValidationErrorIds,
                        From = externalLinkChangesConfiguration.ReplaceFrom,
                        To = externalLinkChangesConfiguration.ReplaceTo,
                        ContentIds = externalLinkChangesConfiguration.RelatedContentReferences.ToArray(),
                        IsTest = false,
                        LinkType = externalLinkChangesConfiguration.LinkType,
                    };
                    break;
                default:
                    var internalLinkChangesConfiguration = (InternalLinkChangesConfiguration) linkChangesConfiguration;
                    updateInfos.AddRange(linkChangesConfiguration.RelatedContentReferences.Select(s =>
                        new ReplaceInternalInfo(s, internalLinkChangesConfiguration.ReplaceFromGuid,
                            internalLinkChangesConfiguration.ReplaceToGuid)));
                    requestModel = new ReplaceInternalLinkModel
                    {
                        ForceUpdate = internalLinkChangesConfiguration.ForceUpdate,
                        IgnoreValidationErrorIds = internalLinkChangesConfiguration.IgnoreValidationErrorIds,
                        From = internalLinkChangesConfiguration.ReplaceFromGuid,
                        To = internalLinkChangesConfiguration.ReplaceToGuid,
                        ContentIds = internalLinkChangesConfiguration.RelatedContentReferences.ToArray(),
                        IsTest = false,
                        LinkType = internalLinkChangesConfiguration.LinkType,
                    };
                    break;
            }

            var updateContentInfos = _updateContentsService.UpdateContentsLinks(updateInfos,
                linkChangesConfiguration.ForceUpdate,
                linkChangesConfiguration.IgnoreValidationErrorIds);
            var results = new UpdateReferencesResults
            {
                UpdateInfos = updateContentInfos,
                ChangedBy = linkChangesConfiguration.ChangedBy,
                ChangedOn = DateTime.UtcNow,
                ValidationGroups = updateContentInfos.SelectMany(i => i.ValidationErrors)
                    .GroupBy(e => e.ContentTypeId)
                    .Select(e => new ValidationGroup
                    {
                        Errors = e.DistinctBy(x => x.Id).OrderBy(x => x.PropertyName).ToList(),
                        ContentTypeId = e.Key,
                        ContentTypeName = e.First().ContentTypeName,
                    }).OrderBy(g => g.ContentTypeName).ToList()
            };

            var logId = await _updateContentsService.SaveHistory(results, requestModel);
            results.DownloadUrl = $"/addons/{RelatedContentConstants.MainApiRoute}/history?logId={logId}";


            var hasError = results.UpdateInfos.Any(s => s.Status == UpdateStatus.Failure);
            updateResult.UpdateReferencesResults = results;
            if (hasError)
            {
                updateResult.Status = JobResultStatus.Error;
                updateResult.Message = "Update link has errors. See more details in log file";
            }
            else
            {
                updateResult.Status = JobResultStatus.Success;
            }
        }
        catch (Exception e)
        {
            Logger.Error("Replace link job has error", e);
            updateResult.Status = JobResultStatus.Error;
            updateResult.Message = e.Message;
        }
        finally
        {
            try
            {
                _linkChangesStoreService.DeleteLinkConfig(linkChangesConfiguration);
            }
            catch (Exception e)
            {
                Logger.Error("Remove Replace link config  has error", e);
            }
        }

        return updateResult;
    }

    private void RemoveOutdatedLinks(List<LinkChangesConfigurationBase> outdatedLinks)
    {
        if (outdatedLinks.Count == 0)
        {
            return;
        }

        foreach (var configurationBase in outdatedLinks)
        {
            try
            {
                _linkChangesStoreService.DeleteLinkConfig(configurationBase);
            }
            catch (Exception e)
            {
                Logger.Error($"remove out date link error {configurationBase.Id} ", e);
            }
        }
    }

    private void PrepareJobContext()
    {
        
        // _httpContextAccessor.HttpContext = new DefaultHttpContext()
        // {
        //     RequestServices = ServiceLocator.Current
        // };
    }

    private class UpdateResultModel : JobMessageResult
    {
        public UpdateReferencesResults? UpdateReferencesResults { get; set; }
    }

    private async Task SendMailAsync(List<string> emails)
    {
        try
        {
            var sendResult = await _mailService.SendAsync(new MailRequest
            {
                Body =
                    $"<p>Replacement links job completed, follow this <a href=\"{GetScheduleJobUrl(ScheduledJobId)}\"> link </a> to see details.</p> ",
                Subject = "Replace link job",
                SenderName = $"[{_generalConfiguration.Environment}] Ericsson CMS Job",
                CcTo = emails,
            });
            OnMessageChanged($"Send mail to user finished: {(sendResult ? "successful" : "unsuccessful")}");
        }
        catch (Exception e)
        {
            Logger.Error("Send mail to users error", e);
        }
    }

    private Uri GetEditHost()
    {
        var globalSite = _siteDefinitionRepository.List().First();
        var host = globalSite.Hosts.FirstOfType(HostDefinitionType.Edit) ??
                   globalSite.Hosts.FirstOfType(HostDefinitionType.Primary);

        return host.Url;
    }

    private string GetScheduleJobUrl(Guid jobId)
    {
        return $"{GetEditHost()}EPiServer/EPiServer.Cms.UI.Admin/default#/ScheduledJobs/detailScheduledJob/{jobId}";
    }

    
}