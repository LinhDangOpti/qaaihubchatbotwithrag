#nullable enable
using EPiServer;
using EPiServer.Cms.Shell;
using EPiServer.Core;
using EPiServer.Editor;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Web;
using Ericsson.Core.Exceptions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.ScheduledJobs
{
    [ScheduledPlugIn(
        GUID = JobId,
        DisplayName = "Web experimentation mass edit - customized",
        Description = "For more settings and guidance, please go to plugin page: /webexperimentationmasseditplugin/index",
        HelpFile = "/webexperimentationmasseditplugin/index")]
    public class WebExperimentationMassEditJob : ScheduledJobBase
    {
        public const string JobId = "6232B02C-860F-46FA-835F-A977446CF2FF";
        private const string _canceledMessage = "Job is cancelled.";

        private readonly HostDefinition? _editHost;

        private readonly WebExperimentationMassEditJobLogger _logger;
        private readonly IContentRepository _contentRepository;
        private readonly ISiteDefinitionRepository _siteDefinitionRepository;
        private readonly WebExperimentationMassEditService _webExperimentationMassEditService;
        private readonly IMailService _mailService;
        private readonly DateTime _jobStartTime;
        private bool _stopSignaled;

        public WebExperimentationMassEditJob(
            WebExperimentationMassEditJobLogger logger,
            IContentRepository contentRepository,
            ISiteDefinitionRepository siteDefinitionRepository,
            WebExperimentationMassEditService webExperimentationMassEditService,
            IMailService mailService)
        {
            IsStoppable = true;
            _logger = logger;
            _contentRepository = contentRepository;
            this._siteDefinitionRepository = siteDefinitionRepository;
            SiteDefinition globalSiteDefinition = _siteDefinitionRepository.GetGlobalSiteDefinition();
            this._editHost = globalSiteDefinition.Hosts.FirstOrDefault(x => x.Type == HostDefinitionType.Edit) ?? globalSiteDefinition.GetPrimaryHost(null) ?? globalSiteDefinition.GetPrimaryHost(new CultureInfo("en"));
            if (_editHost == null)
            {
                throw new NotFoundException("Couldn't find any edit hosts or primary hosts. Please check Manage Websites section.");
            }

            this._webExperimentationMassEditService = webExperimentationMassEditService;
            this._mailService = mailService;
            this._jobStartTime = DateTime.Now;
        }

        /// <summary>
        /// Called when a user clicks on Stop for a manually started job, or when ASP.NET shuts down.
        /// </summary>
        public override void Stop()
        {
            _stopSignaled = true;
            WriteLogAndUpdateJobStatus(_canceledMessage);
        }

        /// <summary>
        /// The main logic contains these actions:<br/>
        /// 1. Get job settings which is set via a plugin <seealso cref="Controllers.WebExperimentationMassEditPluginController"/>. <br/>
        /// 2. Go to all language versions of selected pages and their descendants to update the EnableWebExperimentation flag if needed. <br/>
        /// 3. Send notification to a set email.
        /// </summary>
        /// <returns>A status message to be stored in the database log and visible from admin mode</returns>
        public override string Execute()
        {
            WriteLogAndUpdateJobStatus($"Starting execution of: {GetType()}");

            WebExperimentationMassEditPluginSettings? settings = _webExperimentationMassEditService.GetSettings();
            if (settings == null)
            {
                string settingsNotFoundMessage = $"No settings found. Please setup this job at {BuildAbsoluteEditUri("/webexperimentationmasseditplugin/index")}.";
                WriteLogAndUpdateJobStatus(settingsNotFoundMessage);
                return settingsNotFoundMessage;
            }

            UpdateWebExperimentationFlagOfSelectedPagesAsync(settings).GetAwaiter().GetResult();

            WriteLogAndUpdateJobStatus("Job execution finished. Writing down logs...");

            string downloadLogUrl = BuildAbsoluteEditUri($"{WebExperimentationMassEditJobController.DownloadLogRoute}?blobId={_logger.LogFile.ID}");
            SendEmailNotificationAsync(settings, downloadLogUrl).GetAwaiter().GetResult();

            string finishMessage = $"Job execution completed. The details log can be downloaded here: <a href='{downloadLogUrl}' target='_blank' rel='noopener'>{_jobStartTime:yyyy-MM-dd_HH-mm-ss}_web experimentation mass edit.txt</a>.";
            return finishMessage;
        }

        private Task<bool> SendEmailNotificationAsync(WebExperimentationMassEditPluginSettings settings, string downloadLogUrl)
        {
            const string lineBreak = "<br/><br/>";
            return _mailService.SendAsync(new MailRequest
            {
                ToEmail = settings.NotificationReceiverEmail,
                Subject = $"[Web experimentation mass edit job] Your execution at {_jobStartTime:yyyy-MM-dd HH:mm:ss} completed.",
                Body = $"Hello,"
                    + lineBreak

                    + "Web experimentation mass edit job execution has completed."
                    + lineBreak

                    + $"You can download the detailed log here: <a href='{downloadLogUrl}'>{downloadLogUrl}</a>."
                    + lineBreak

                    + "Regards",
            });
        }

        /// <summary>
        /// Write log to a blob file and call <see cref="ScheduledJobBase.OnStatusChanged(string)"/>.
        /// </summary>
        /// <param name="message"></param>
        private void WriteLogAndUpdateJobStatus(string message)
        {
            try
            {
                OnStatusChanged(message);
                _logger.WriteLog(message);
            }
            catch (Exception ex)
            {
                string statusMessage = $"There's an error occurred while writing log to blob: {ex.Message}.";
                OnStatusChanged(statusMessage);
                throw;
            }
        }

        /// <summary>
        /// Go to all language versions of selected pages and their descendants to update the EnableWebExperimentation flag if needed. <br/>
        /// </summary>
        /// <param name="settings"></param>
        private async Task UpdateWebExperimentationFlagOfSelectedPagesAsync(WebExperimentationMassEditPluginSettings settings)
        {
            try
            {
                HashSet<ContentReference> selectedPageReferences = settings.PageIds.Select(x => new ContentReference(int.Parse(x))).ToHashSet();
                foreach (ContentReference rootPageReference in selectedPageReferences)
                {
                    if (_stopSignaled)
                    {
                        break;
                    }

                    await UpdateAllLanguageVersionsAsync(rootPageReference, settings);

                    IEnumerable<ContentReference> descendants = _contentRepository.GetDescendents(rootPageReference);
                    foreach (ContentReference descendantReference in descendants)
                    {
                        if (_stopSignaled)
                        {
                            break;
                        }

                        await UpdateAllLanguageVersionsAsync(descendantReference, settings);
                    }
                }
            }
            catch (Exception ex)
            {
                string resultMessage = $"Error: {ex.Message};";
                WriteLogAndUpdateJobStatus(resultMessage);
            }
        }

        /// <summary>
        /// Update the EnableWebExperimentation flag on all language versions of a page only if the current value is different from the plugin settings.
        /// </summary>
        /// <param name="pageReference"></param>
        /// <param name="settings"></param>
        private Task UpdateAllLanguageVersionsAsync(ContentReference pageReference, WebExperimentationMassEditPluginSettings settings)
        {
            if (!_contentRepository.TryGet(pageReference, out PublicContentPage _))
            {
                return Task.CompletedTask;
            }

            WriteLogAndUpdateJobStatus($"Getting all language versions of Page Id: '{pageReference}'.");
            IEnumerable<PublicContentPage> languageVersions = _contentRepository.GetLanguageBranches<PublicContentPage>(pageReference);
            List<Task> updateLanguageVersionTasks = new();
            foreach (PublicContentPage languageVersion in languageVersions)
            {
                updateLanguageVersionTasks.Add(UpdateOneLanguageVersionAsync(languageVersion, settings));
            }

            return Task.WhenAll(updateLanguageVersionTasks);
        }

        /// <summary>
        /// Update the EnableWebExperimentation flag on one language version of a page only if the current value is different from the plugin settings.
        /// </summary>
        /// <param name="languageVersion"></param>
        /// <param name="settings"></param>
        /// <returns></returns>
        private Task UpdateOneLanguageVersionAsync(PublicContentPage languageVersion, WebExperimentationMassEditPluginSettings settings)
        {
            if (languageVersion.IsPublished()
                                && languageVersion.EnableWebExperimentation != settings.ShouldEnable
                                && languageVersion.CreateWritableClone() is PublicContentPage clone)
            {
                string editUrl = BuildAbsoluteEditUri(PageEditing.GetEditUrlForLanguage(languageVersion.ContentLink, languageVersion.Language.Name));
                WriteLogAndUpdateJobStatus($"Begin updating page id: '{languageVersion.ContentLink}'; page name: '{languageVersion.Name}'; page language: '{languageVersion.Language.Name}'; edit url: {editUrl}.");
                clone.EnableWebExperimentation = settings.ShouldEnable;
                _contentRepository.Save(clone, EPiServer.DataAccess.SaveAction.Patch, EPiServer.Security.AccessLevel.NoAccess);
                WriteLogAndUpdateJobStatus($"Finish updating page id: '{languageVersion.ContentLink}.");
                WriteLogAndUpdateJobStatus("==============");
            }

            return Task.CompletedTask;
        }

        private string BuildAbsoluteEditUri(string relativeUrl)
        {
            string[] pathAndQuery = relativeUrl.Split('?');

            var uriBuilder = new UriBuilder(_editHost.Url)
            {
                Path = pathAndQuery[0],
                Query = pathAndQuery.Length > 1 ? pathAndQuery[1] : string.Empty,
            };

            return uriBuilder.Uri.AbsoluteUri;
        }
    }
}
