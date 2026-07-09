using EPiServer;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Ericsson.Core.Models.Pages;
using EPiServer.Web;
using System.Linq;
using EPiServer.DataAccess;
using EPiServer.Security;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.UpdatePodcastDuration;

/// <summary>
/// Get podcast duration from Kaltura API and update podcast page which has no value.
/// </summary>
[ScheduledPlugIn(DisplayName = "Update podcast duration - customized", Description =
    "Update audio duration in Podcast page which have empty duration value")]
public class UpdatePodcastDurationJob : ScheduledJobBase
{
    private readonly IContentRepository _contentRepository;
    private readonly ISiteDefinitionRepository _siteDefinitionRepository;
    private readonly ContentLocator _contentLocator;

    private readonly CancellationTokenSource _cancellationTokenSource;

    public readonly IKalturaClient _kalturaClient;
    private readonly IWebsiteLogger _log;

    public UpdatePodcastDurationJob(IContentRepository contentRepository, 
        ISiteDefinitionRepository siteDefinitionRepository, 
        IKalturaClient kalturaClient,
        IWebsiteLogger log,
        ContentLocator contentLocator)
    {
        IsStoppable = true;

        _cancellationTokenSource = new CancellationTokenSource();

        _kalturaClient = kalturaClient;

        _log = log;

        _contentRepository = contentRepository;
        _siteDefinitionRepository = siteDefinitionRepository;
        _contentLocator = contentLocator;
    }

    /// <summary>
    /// Executes the operation to update the podcast duration.
    /// </summary>
    /// <returns>The message indicating the completion status of the update operation.</returns>
    public override string Execute()
    {
        OnStatusChanged("Starting update podcast duration");

        var sw = new Stopwatch();
        sw.Start();

        var message = UpdatePodcastDuration();

        sw.Stop();

        if (!_cancellationTokenSource.IsCancellationRequested)
        {
            OnStatusChanged("Update podcast duration was completed.");
        }

        return message;
    }

    /// <summary>
    /// Stops the execution of the podcast duration updating process.
    /// </summary>
    public override void Stop()
    {
        OnStatusChanged("Podcast duration updating execution was cancelled.");
        _cancellationTokenSource.Cancel();
        base.Stop();
    }

    /// <summary>
    /// Updates the podcast duration for all podcast pages that meet the specific conditions (empty duration value).
    /// </summary>
    /// <returns>A string indicating the number of pages updated or a message if no pages were updated.</returns>
    private string UpdatePodcastDuration()
    {
        // Retrieve all sites configured for the instance
        var availableSites = _siteDefinitionRepository.List();

        List<int> updatedPageIdCollection = new List<int>();

        foreach (var siteDefinition in availableSites)
        {
            // Verify site definition, start page & site settings page.
            if (_contentRepository.TryGet(siteDefinition.StartPage, out StartPage startPage))
            {
                if (startPage != null)
                {
                    var podcastPageCollection = _contentLocator.GetAll<PodcastPage>(startPage.ContentLink)
                        .Where(i => i.AudioDuration == 0 || i.AudioLength == 0 && (!string.IsNullOrEmpty(i.QBankKalturaId) || !string.IsNullOrEmpty(i.AudioId)))
                        .ToList();

                    if (podcastPageCollection.Any())
                    {
                        foreach (var page in podcastPageCollection)
                        {
                            try
                            {
                                var podcastPage = page.CreateWritableClone() as PodcastPage;

                                var kalturaId = page.AudioId;

                                if (string.IsNullOrEmpty(kalturaId))
                                    kalturaId = page.QBankKalturaId;

                                if (!string.IsNullOrEmpty(kalturaId))
                                {
                                    var kalturaMedia = _kalturaClient.GetMediaAsync(kalturaId, useCache:true).Result;

                                    if (kalturaMedia != null && kalturaMedia.Duration > 0 && !string.IsNullOrEmpty(kalturaMedia.DataUrl))
                                    {
                                        podcastPage.AudioDuration = kalturaMedia.Duration;

                                        var fileLength = HttpRequestBaseHelper.GetTotalBytes(new Uri(kalturaMedia.DataUrl)).GetAwaiter().GetResult();

                                        if (fileLength.HasValue)
                                        {
                                            podcastPage.AudioLength = (int)fileLength.Value;
                                        }

                                        OnStatusChanged($"Updating page: {podcastPage.Name}");

                                        _contentRepository.Save(podcastPage, SaveAction.Patch, AccessLevel.NoAccess);

                                        updatedPageIdCollection.Add(podcastPage.ContentLink.ID);
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                _log.Error(e.Message);
                            }
                        }
                    }
                }
            }
        }

        if (updatedPageIdCollection.Any())
        {
            return updatedPageIdCollection.Count > 1 ? $"{updatedPageIdCollection.Count} pages are updated: {string.Join(",", updatedPageIdCollection)}" : 
                $"{updatedPageIdCollection.Count} page is updated: {string.Join(",", updatedPageIdCollection)}";
        }

        return "No page updated";
    }
}