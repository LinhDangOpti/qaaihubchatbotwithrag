using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Interfaces;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.GetKalturaMediaInformation;

[ScheduledPlugIn(DisplayName = "Update Kaltura media information",
    Description = "Get extra information for Kaltura media from API and display it in the schema structure.")]
public class GetKalturaMediaInformationJob : ScheduledJobBase
{
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IContentRepository _contentRepository;
    private readonly IKalturaClient _kalturaClient;
    private readonly IWebsiteLogger _logger;

    public GetKalturaMediaInformationJob(
        IContentModelUsage contentModelUsage,
        IContentRepository contentRepository,
        IKalturaClient kalturaClient,
        IWebsiteLogger logger)
    {
        _contentModelUsage = contentModelUsage;
        _contentRepository = contentRepository;
        _kalturaClient = kalturaClient;
        _logger = logger;
    }

    public override string Execute()
    {
        OnStatusChanged("Starting Update blocks blank option");

        var result = string.Empty;

        try
        {
            var qbankKalturaContentTypes = ContentTypeHelpers.GetQBankKalturaContentTypes();

            foreach (var contentType in qbankKalturaContentTypes)
            {
                OnStatusChanged($"Starting update {contentType.Name}");

                var contentLinks = _contentModelUsage
                    .ListContentOfContentType(contentType)
                    .Select(usage => usage.ContentLink.ToReferenceWithoutVersion())
                    .Distinct()
                    .SelectMany(l => _contentRepository.GetLanguageBranches<IContent>(l))
                    .Select(c =>
                    {
                        var kalturaId = c.GetKalturaId();
                        return new KeyValuePair<IContent, string>(c, kalturaId);
                    })
                    .Where(i => !string.IsNullOrEmpty(i.Value))
                    .ToList();

                if (!contentLinks.Any())
                {
                    continue;
                }

                var updateResults = UpdateKalturaMediaInformation(contentLinks);

                if (!updateResults.Any()) continue;
                
                var successCount = updateResults.Count(r => r.Value);
                var successIds = updateResults.Where(r => r.Value).Select(r => r.Key).ToList();

                var failedCount = updateResults.Count(r => !r.Value);
                var failedIds = updateResults.Where(r => !r.Value).Select(r => r.Key).ToList();

                // Log the results
                result +=
                    $"{contentType.Name}:<br/>- Updated {successCount} entries {string.Join(",", successIds)}<br/>- Failed to update {failedCount} entries ({string.Join(",", failedIds)}).<br/>";
            }

            OnStatusChanged("Update blocks blank option finished.");
        }
        catch (Exception ex)
        {
            OnStatusChanged($"An error occurred: {ex.Message}.");
            _logger.Error(ex, "Update blocks blank option");
            throw;
        }

        return result;
    }

    /// <summary>
    /// Get Kaltura media information from Kaltura API and save data to database.
    /// </summary>
    /// <param name="contents"></param>
    /// <returns></returns>
    private List<KeyValuePair<int, bool>> UpdateKalturaMediaInformation(List<KeyValuePair<IContent, string>> contents)
    {
        var results = new List<KeyValuePair<int, bool>>();

        foreach (var item in contents)
        {
            try
            {
                var kalturaMedia = _kalturaClient.GetMediaAsync(item.Value, useCache:true).Result;

                if (kalturaMedia == null) continue;
                
                var writableData = ((ContentData)item.Key).CreateWritableClone();

                if (writableData is not IHasQBankKalturaPicker hasKalturaPicker) continue;
                
                kalturaMedia.Description = StringHelpers.StripHTML(kalturaMedia.Description);
                        
                hasKalturaPicker.KalturaMediaInformation = JsonConvert.SerializeObject(kalturaMedia);

                _contentRepository.Save((IContent)hasKalturaPicker, SaveAction.Patch, AccessLevel.NoAccess);

                results.Add(new KeyValuePair<int, bool>(item.Key.ContentLink.ID, true));
            }
            catch (Exception ex)
            {
                results.Add(new KeyValuePair<int, bool>(item.Key.ContentLink.ID, false));
            }
        }

        return results;
    }
}