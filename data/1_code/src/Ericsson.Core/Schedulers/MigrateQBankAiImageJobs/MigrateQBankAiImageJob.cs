using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EnumsNET;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Find;
using EPiServer.PlugIn;
using EPiServer.Security;
using EPiServer.Web;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.EriRelatedLinkServices;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.QbankApiServices;
using Qbank.Connector.Core;
using Qbank.Connector.Core.Model;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Extend.Managers;
using Qbank.Connector.EpiCore.Extend.Models;
using Qbank.Connector.EpiCore.Interfaces;
using Qbank.Connector.EpiCore.Models;
using QBankApi;
using QBankApi.Enums;
using QBankApi.Model;
using QBankConstants = Ericsson.Core.Global.QBank;

namespace Ericsson.Core.Schedulers.MigrateQBankAiImageJobs;

[ScheduledPlugIn(DisplayName = "Migrate QBank AI image job - customized", Description = "Migrate qBank ai images",
    GUID = JobId)]
public class MigrateQBankAiImageJob : EricssonBaseScheduleJobAsync
{
    public const string JobId = "34B8CC73-5E6F-49DB-8980-2B7017D9A701";
    private readonly IWebsiteLogger _logger;
    private readonly IContentRepository _contentRepository;
    private readonly IQbankApiService _qBankApiService;
    private readonly ISiteDefinitionRepository _siteDefinitionRepository;
    private readonly IEpiMediaManager _epiMediaManager;

    private int _maxFetchingThread = 2;

    public MigrateQBankAiImageJob(IWebsiteLogger logger, IContentRepository contentRepository,
        IQbankApiService qBankApiService, ISiteDefinitionRepository siteDefinitionRepository,
        IEpiMediaManager epiMediaManager)
    {
        _logger = logger;
        _contentRepository = contentRepository;
        _qBankApiService = qBankApiService;
        _siteDefinitionRepository = siteDefinitionRepository;
        _epiMediaManager = epiMediaManager;
        JobLogger = CommonLogger.GetLogger(JobId, TimeSpan.FromDays(365));
    }

    protected override async Task<string> ExecuteAsync()
    {
        using var jobMessageScope = new JobMessageScope(OnStatusChanged);
        _maxFetchingThread =
            SiteSettingHelpers.SettingRepository.GetGlobalSiteSettings().MaxQBankAiMigrationJobThread ?? 2;
        
        _logger.Information($"Total fetching thread :{_maxFetchingThread}");
        var results = new List<JobSiteResult>();
        var siteLists = _siteDefinitionRepository.List();
        foreach (var siteDefinition in siteLists)
        {
            ThrowIfCancellationRequested();
            results.Add(MigrateSite(siteDefinition));
        }

        var messageLoggerBuilder = new StringBuilder();
        foreach (var migrateResult in results)
        {
            var failsCount = 0;
            var successCount = 0;

            var message = new StringBuilder();
            foreach (var jobDetailResultsByStatus in migrateResult.Items.OrderByDescending(s => s.Status)
                         .GroupBy(s => s.Status))
            {
                message.AppendLine($"   - {jobDetailResultsByStatus.Key.AsString()}");
                foreach (var jobDetailResult in jobDetailResultsByStatus)
                {
                    message.AppendLine($"     - {jobDetailResult.ToString()}");
                    switch (jobDetailResult.Status)
                    {
                        case Status.Success:
                            successCount++;
                            continue;
                        case Status.Error:
                            failsCount++;
                            continue;
                    }
                }
            }

            var noChangesCount = migrateResult.Items.Count - failsCount - successCount;
            migrateResult.IsSuccess = failsCount == 0;
            migrateResult.Summary =
                new StringBuilder(
                        $"- {migrateResult.SiteDefinition.Name} ({(migrateResult.IsSuccess ? "OK" : "FAILED")})")
                    .Append(
                        $" - total: {migrateResult.Items.Count} - fails: {failsCount} - success: {successCount} - no changes: {noChangesCount}");
            migrateResult.Message = message.ToString();
            messageLoggerBuilder.AppendLine()
                .AppendLine($"{migrateResult.Summary.ToString()} - {migrateResult.Message}")
                .AppendLine($"{message}");
        }

        await JobLogger.WriteLogAsync(messageLoggerBuilder.ToString());

        var messageString = $"Migrate completed - {GetDownloadLink()}";

        return messageString;
    }

    private JobSiteResult MigrateSite(SiteDefinition siteDefinition)
    {
        var results = new JobSiteResult()
        {
            SiteDefinition = siteDefinition,
            Items = [],
        };
        try
        {
            var qBankFolder = GetCurrentMediaRootFolder(siteDefinition);
            if (qBankFolder.IsNullOrEmpty())
            {
                results.IsSuccess = true;
                results.Message = "QBank folder is null or empty";
                return results;
            }

            if (!_visitedQBankRootFolders.TryAdd(qBankFolder, results))
            {
                results.Message = $"QBank root folder already migrated in {results.SiteDefinition.Name}";
                results.IsSuccess = true;
                return results;
            }

            var qBankItems = GetMediaCollection(qBankFolder);
            qBankItems = qBankItems.OrderByDescending(s => s.Created).ToList();
            var groupItemsByMediaIds = qBankItems.GroupBy(s => s.QBankMediaId);
            var mediaBagStates = new ConcurrentBag<(QBankMedia QBankMedia, MediaResponse MediaResponse)>();
            
            Parallel.ForEach(groupItemsByMediaIds, new ParallelOptions()
            {
                MaxDegreeOfParallelism = _maxFetchingThread,
                CancellationToken = CancellationToken
            }, groupItem =>
            {
                var qBankMediaId = groupItem.Key;
                var aiTag = GetOrSetMediaApi(qBankMediaId);
                foreach (var qBankMedia in groupItem)
                {
                    mediaBagStates.Add((qBankMedia, aiTag));
                }
            });

            foreach (var mediaBagState in mediaBagStates)
            {
                var media = mediaBagState.QBankMedia;
                var mediaResponse = mediaBagState.MediaResponse;
                var detailResult = new JobDetailResult(media);
                results.Items.Add(detailResult);

                if (mediaResponse == null)
                {
                    detailResult.Status = Status.Error;
                    detailResult.Message = "Failed to get ai tag from api";
                    continue;
                }

                try
                {
                    if (media.HasAiTags())
                    {
                        detailResult.Message = "Media already migrated";
                        continue;
                    }

                    ThrowIfCancellationRequested();
                    var aiData = _epiMediaManager.GetQBankMediaProperties(mediaResponse);
                    var aiTag = aiData.FirstOrDefault(s =>
                        QBankConstants.AiGeneratedTag.Equals(s.SystemName, StringComparison.InvariantCultureIgnoreCase)
                        && QBankConstants.YesValue.Equals(s.Value, StringComparison.InvariantCultureIgnoreCase));

                    if (aiTag == null)
                    {
                        continue;
                    }

                    var writeableContent = media.CreateWritableClone() as QBankMedia;
                    var collection = writeableContent!.GetPropertyDataCollection();
                    collection.Add(aiTag);
                    writeableContent.SetPropertyDataCollection(collection);
                    _contentRepository.Save(writeableContent, SaveAction.Patch, AccessLevel.NoAccess);
                    detailResult.Status = Status.Success;
                }
                catch (Exception e)
                {
                    _logger.Error(e, $"Migrate item {media?.QBankMediaId} failed");
                    detailResult.Message = e.Message;
                    detailResult.Status = Status.Error;
                }
            }
        }
        catch (Exception e)
        {
            _logger.Error(e, $"Migrate site {siteDefinition.Name} failed");
            results.Message = e.Message;
            results.IsSuccess = false;
        }

        return results;
    }

    private readonly Dictionary<ContentReference, JobSiteResult> _visitedQBankRootFolders = new();

    private readonly ConcurrentDictionary<int, MediaResponse?> _qBankInfoDictionary = new();

    private MediaResponse? GetOrSetMediaApi(int qBankMediaId)
    {
        try
        {
            var aiTag = _qBankInfoDictionary.GetOrAdd(qBankMediaId, (id) =>
            {
                try
                {
                    ThrowIfCancellationRequested();
                    var response = _qBankApiService.GetQbankMedia(id);
                    return response;
                }
                catch (Exception e)
                {
                    _logger.Error(e, $"Get media response for {qBankMediaId} failed");
                    return null;
                }
            });

            return aiTag;
        }
        catch (Exception e)
        {
            _qBankInfoDictionary.TryAdd(qBankMediaId, null);

            return null;
        }
    }

    private List<QBankMedia> GetMediaCollection(ContentReference parentFolder)
    {
        var results = new List<QBankMedia>();
        var children = _contentRepository.GetChildren<IContent>(parentFolder).ToList();
        var startDate = new DateTime(2025, 10, 1);

        var allFolders = new List<ContentFolder>();
        foreach (var folder in children.OfType<ContentFolder>())
        {
            if (folder.Created.Year < startDate.Year)
            {
                _logger.Information($"Folder is outdated: {folder.Name} - {folder.ContentLink}");
                continue;
            }

            if (folder.Created.Year == startDate.Year)
            {
                var allowMonths = _contentRepository.GetChildren<ContentFolder>(folder.ContentLink)
                    .Where(s => s.Created.Month >= startDate.Month);
                allFolders.AddRange(allowMonths);
                continue;
            }

            allFolders.Add(folder);
        }

        foreach (var contentFolder in allFolders)
        {
            _logger.Information(
                $"Getting media under {contentFolder.Name} -  {contentFolder.ContentLink} - {contentFolder.Created}");
            var itemIds = _contentRepository.GetDescendents(contentFolder.ContentLink).ToList();
            var items = _contentRepository.GetItems(itemIds, CultureInfo.InvariantCulture).OfType<QBankMedia>()
                .Where(s => s.MediaType == MediaType.Image).ToList();
            results.AddRange(items);
        }

        return results;
    }

    private ContentReference GetCurrentMediaRootFolder(SiteDefinition siteDefinition)
    {
        var customSiteSetting = QBankSettings.CurrentQBankSettings.GetCustomSiteSettings()
            .Where((Func<CustomSiteSetting, bool>) (s => s.SiteId == siteDefinition.Id)).FirstOrDefault();
        return customSiteSetting != null && customSiteSetting.AssetsFolderId != 0
            ? new ContentReference(customSiteSetting.AssetsFolderId)
            : ContentReference.EmptyReference;
    }


    private string GetContentInfo(IContent content)
    {
        return $"{content.Name} ({content.ContentLink} - {(content as ILocalizable)?.Language.Name})";
    }

    private class JobSiteResult
    {
        public string Message { get; set; }

        public SiteDefinition SiteDefinition { get; set; }

        public StringBuilder Summary { get; set; } = new();
        public bool IsSuccess { get; set; }
        public List<JobDetailResult> Items { get; set; } = new();
    }

    private enum Status
    {
        None,
        Success,
        Error
    }

    private class JobDetailResult
    {
        public string Name { get; set; }

        public string ContentLink { get; set; }

        public string LanguageBranch { get; set; } = string.Empty;

        public string Message { get; set; }

        public Status Status { get; set; }

        public JobDetailResult()
        {
        }

        public JobDetailResult(IContent content)
        {
            Name = content.Name;
            ContentLink = content.ContentLink.ToString();
            LanguageBranch = (content as ILocalizable)?.Language.Name ?? string.Empty;
        }

        public override string ToString()
        {
            return
                $"[{Status.AsString()}]{Name}({ContentLink}){(string.IsNullOrWhiteSpace(Message) ? string.Empty : $" - Message : {Message}")}";
        }
    }
}