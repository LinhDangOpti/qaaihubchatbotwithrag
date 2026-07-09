using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Cms.Shell;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Json;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.CustomIndexContents;

[ScheduledPlugIn(DisplayName = "Custom index contents job - customized", Description =
        "Index specific content types, languages which are setting in global site setting pages - tab \"Schedule Settings\"",
    GUID = JobId)]
public class CustomIndexContentsJob : EricssonBaseScheduleJobAsync
{
    public const string JobId = "52B8AA73-4E6F-49DB-8980-2B7017D9A701";
    private readonly IWebsiteLogger _logger;
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IContentRepository _contentRepository;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly ISettingRepository _settingRepository;
    private readonly ILanguageBranchRepository _languageBranchRepository;
    private readonly IClient _client;
    private readonly IContentCacheVersion _contentCacheVersion;
    private readonly IWebsiteCache _websiteCache;
    private readonly IBackgroundContextFactory _backgroundContextFactory;

    public CustomIndexContentsJob(IWebsiteLogger logger, IContentModelUsage contentModelUsage,
        IContentRepository contentRepository, IContentTypeRepository contentTypeRepository,
        ISettingRepository settingRepository, ILanguageBranchRepository languageBranchRepository, IClient client,
        IContentCacheRemover contentCacheRemover, IContentCacheVersion contentCacheVersion,
        IBackgroundContextFactory backgroundContextFactory)
    {
        _logger = logger;
        _contentModelUsage = contentModelUsage;
        _contentRepository = contentRepository;
        _contentTypeRepository = contentTypeRepository;
        _settingRepository = settingRepository;
        _languageBranchRepository = languageBranchRepository;
        _client = client;
        _contentCacheVersion = contentCacheVersion;
        _backgroundContextFactory = backgroundContextFactory;
        _websiteCache = CachingProviderFactory.CreateCache(true);
        JobLogger = CommonLogger.GetLogger(JobId, TimeSpan.FromDays(365));
    }

    protected override async Task<string> ExecuteAsync()
    {
        using var jobMessageScope = new JobMessageScope(OnStatusChanged);

        var results = await ExecuteIndexSettingsAsync();

        var messageSummary =
            new StringBuilder($"<strong>{results.Summary}</strong>");

        messageSummary.Append("<p>- Index summary:</p><ul> ");
        foreach (var indexContentTypeResult in results.Items)
        {
            messageSummary.Append(
                $"<li>- {indexContentTypeResult.Summary}</li>");
        }

        messageSummary.Append("</ul>");

        var messageLoggerBuilder = new StringBuilder();
        foreach (var indexSettingResult in results.Items)
        {
            messageLoggerBuilder.AppendLine($" - {indexSettingResult.Summary}:");
            foreach (var indexContentTypeResult in indexSettingResult.Items)
            {
                messageLoggerBuilder.AppendLine($"   - {indexContentTypeResult.Summary}")
                    .AppendLine($"{indexContentTypeResult.Message}");
            }
        }


        await JobLogger.WriteLogAsync(messageLoggerBuilder.ToString());

        var messageString = $"{messageSummary} - {GetDownloadLink()}";
        if (!results.IsSuccess)
        {
            throw new Exception(messageString);
        }


        return messageString;
    }

    private async Task<IndexSettingResults> ExecuteIndexSettingsAsync()
    {
        var summary = new StringBuilder();
        var results = new IndexSettingResults()
        {
            Summary = summary
        };
        var globalSiteSettings = _settingRepository.GetGlobalSiteSettings();
        var indexSettings = globalSiteSettings.IndexSettingsBlocks?.Where(s => s.EnableIndexSetting)?.ToList() ?? [];
        if (indexSettings.Count == 0)
        {
            results.Message = "No settings blocks found";
            return results;
        }

        var clearOldData = globalSiteSettings.ClearOldData;
        var maxThread = globalSiteSettings.MaxThread ?? 8;
        try
        {
            foreach (var indexSetting in indexSettings)
            {
                var indexSettingResult = await ExecuteIndexSettingAsync(indexSetting, clearOldData, maxThread);
                results.Items.Add(indexSettingResult);
            }

            JobMessageScope.OnStatusChanged($"Execute finished");

            var totalFails = results.Items.Count(s => !s.IsSuccess);
            var total = results.Items.Count;
            var totalSuccess = total - totalFails;
            summary.Insert(0,
                $"Index summary - Settings: total({total}) - failed({totalFails}) - success:({totalSuccess})");

            results.IsSuccess = totalFails == 0;

            return results;
        }
        catch (Exception e)
        {
            _logger.Error(e, $"Index content types failed");
            results.Message = e.Message;
            results.IsSuccess = false;
            return results;
        }
    }

    private async Task<IndexSettingResult> ExecuteIndexSettingAsync(CustomIndexSettingsBlock indexSetting,
        bool clearOldData, int maxThread)
    {
        var summary = new StringBuilder();
        var results = new IndexSettingResult()
        {
            Summary = summary
        };

        try
        {
            var allContentTypes = _contentTypeRepository.List().ToList();
            var allLanguages = _languageBranchRepository.ListEnabled().Select(s => s.Culture.Name).ToList();
            List<string> languages;
            if (indexSetting.IndexAllLanguages)
            {
                languages = allLanguages;
            }
            else
            {
                var settingLanguages = indexSetting.IndexLanguages?.ToList() ?? [];
                languages = allLanguages.Intersect(settingLanguages).ToList();
            }

            if (languages.Count == 0)
            {
                throw new Exception($"No language settings found");
            }

            var type = Type.GetType(indexSetting.ContentType);
            if (type == null)
            {
                throw new Exception($"Type of {indexSetting.ContentType} not found");
            }

            var contentTypesOfSetting = new List<ContentType>();
            var matchExactlyContentType =
                allContentTypes.FirstOrDefault(s => s.ModelType?.FullName == type.FullName);
            if (matchExactlyContentType != null)
            {
                contentTypesOfSetting.Add(matchExactlyContentType);
            }
            else
            {
                contentTypesOfSetting.AddRange(allContentTypes.Where(s =>
                    s.ModelType?.IsAssignableTo(type) == true));
            }

            if (contentTypesOfSetting.Count == 0)
            {
                throw new Exception($"Content types {indexSetting.ContentType} not found");
            }

            foreach (var contentType in contentTypesOfSetting)
            {
                await ThrowIfCancellationRequestedAsync();
                var result = await IndexContentTypeAsync(contentType, languages, clearOldData, maxThread);
                results.Items.Add(result);
            }

            JobMessageScope.OnStatusChanged($"Execute finished");

            var totalFails = results.Items.Count(s => !s.IsSuccess);
            var total = results.Items.Count;
            var totalSuccess = total - totalFails;
            var configuration =
                $"clear old data: {(clearOldData ? "yes" : "no")};max thread: {maxThread}; language: {string.Join(", ", languages)}; content types: {string.Join(", ", contentTypesOfSetting.Select(s => s.LocalizedName))}";
            summary.Insert(0,
                $"Content types: total({total}) - failed({totalFails}) - success:({totalSuccess}) - configuration: {configuration}");

            results.IsSuccess = totalFails == 0;

            return results;
        }
        catch (Exception e)
        {
            _logger.Error(e, $"Index content types failed");
            results.Message = e.Message;
            results.IsSuccess = false;
            return results;
        }
        finally
        {
            _contentCacheVersion.UpdateVersion();
        }
    }

    private async Task<IndexContentTypeResult> IndexContentTypeAsync(ContentType contentType, List<string> languages,
        bool clearOldData, int maxThread)
    {
        var result = new IndexContentTypeResult
        {
            ContentTypeName = contentType.LocalizedName
        };
        try
        {
            var isMedia = contentType.ModelType?.IsAssignableTo(typeof(MediaData)) == true;

            JobMessageScope.OnStatusChanged($"Start index content type {contentType.LocalizedName} at {DateTime.Now}");
            var deleteMessage = string.Empty;
            if (clearOldData)
            {
                var filter = _client.BuildFilter<IContent>().And(s => s.MatchType(contentType.ModelType));
                if (!isMedia)
                {
                    filter = filter.And(s => ((ILocalizable) s).Language.Name.In(languages));
                }

                var deletedItemsCount = await _client.Search<IContent>().Filter(filter).CountAsync();
                var deleteResult = await _client.DeleteAsync<IContent>(filter);

                deleteMessage =
                    $"Delete {deletedItemsCount} item(s) {(deleteResult.Ok ? "successfully" : "failed")}";
            }

            var contentUsages = _contentModelUsage.ListContentOfContentType(contentType);
            var validContentUsages = contentUsages.Select(s =>
                {
                    s.LanguageBranch = s.LanguageBranch.Trim();
                    return s;
                }).Where(s =>
                    isMedia || languages.Contains(s.LanguageBranch, StringComparer.InvariantCultureIgnoreCase))
                .DistinctBy(s => s.ContentLink.ID)
                .ToList();

            var contentRefsByLanguage = validContentUsages
                .GroupBy(s => s.LanguageBranch, StringComparer.InvariantCultureIgnoreCase).ToList();

            var indexedItemsResults = new ConcurrentBag<IndexItemResult>();

            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxThread,
                CancellationToken = CancellationToken
            };
            var totalRefs = contentRefsByLanguage.Sum(s => s.Count());
            var prefixLog =
                $"Content type: {contentType.LocalizedName} - start time: {DateTime.UtcNow}: total {totalRefs} references";

            foreach (var contentRefs in contentRefsByLanguage)
            {
                var chunks = contentRefs.Chunk(1000)
                    .Select((refs, index) => (refs.Select(s => new ContentReference(s.ContentLink.ID)), index))
                    .ToList();

                var language = string.IsNullOrWhiteSpace(contentRefs.Key)
                    ? CultureInfo.InvariantCulture
                    : new CultureInfo(contentRefs.Key);

                await Parallel.ForEachAsync(chunks, parallelOptions, async (chunkInfo, token) =>
                {
                    using var backgroundContext = _backgroundContextFactory.Create();
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }

                    await IndexChunks(chunkInfo.Item1.ToList(), language, indexedItemsResults,
                        $"{prefixLog} - chunk index: {chunkInfo.index}");
                    JobMessageScope.OnStatusChanged(
                        $"Total indexed items {indexedItemsResults.Count} / {chunkInfo.Item1.Count()} / {totalRefs} content references");
                });
            }


            result.TotalItem = indexedItemsResults.Count;
            var failItems = indexedItemsResults.Where(s => s.IndexStatus == IndexStatus.Error).ToList();
            var skippedItems = indexedItemsResults.Where(s => s.IndexStatus == IndexStatus.None).ToList();
            var successItems = indexedItemsResults.Where(s => s.IndexStatus == IndexStatus.Success).ToList();
            var skippedItemsCount = skippedItems.Count;
            var totalSuccess = successItems.Count;
            var totalFailed = failItems.Count;

            result.TotalFailed = totalFailed;
            result.TotalSuccess = totalSuccess;
            result.IsSuccess = failItems.Count == 0;

            var messageBuilder = new StringBuilder();
            if (totalFailed > 0)
            {
                messageBuilder.AppendLine($"       - Fails Items ({totalFailed}): ");
                foreach (var failItem in failItems)
                {
                    messageBuilder.AppendLine($"        - {failItem}");
                }

                JobMessageScope.OnStatusChanged(messageBuilder.ToString());
                result.IsSuccess = false;
            }

            if (skippedItemsCount > 0)
            {
                messageBuilder.AppendLine($"       - Skipped Items ({skippedItemsCount}): ");
                foreach (var skippedItem in skippedItems)
                {
                    messageBuilder.AppendLine($"         - {skippedItem}");
                }
            }

            if (totalSuccess > 0)
            {
                messageBuilder.AppendLine($"       - Success Items ({totalSuccess}): ");
                foreach (var successItem in successItems)
                {
                    messageBuilder.AppendLine($"         - {successItem}");
                }

                JobMessageScope.OnStatusChanged(messageBuilder.ToString());
            }

            result.Message = messageBuilder.ToString();
            result.TotalSuccess = totalSuccess;
            result.Summary =
                $"{result.ContentTypeName} - Contents: Total({result.TotalItem}) - failed({result.TotalFailed}) - success({result.TotalSuccess}) - skipped({skippedItemsCount}) {(string.IsNullOrWhiteSpace(deleteMessage) ? string.Empty : $"- {deleteMessage}")}";
        }
        catch (Exception e)
        {
            _logger.Error(e,
                $"index content type {contentType.LocalizedName} - {string.Join(",", languages ?? [])} failed");
            result.IsSuccess = false;
            result.Message = e.Message;
            result.Summary = e.Message;
        }

        return result;
    }

    private async Task IndexChunks(List<ContentReference> contentReferences,
        CultureInfo language, ConcurrentBag<IndexItemResult> indexedItemsResults, string prefixLog)
    {
        var stopwatch = Stopwatch.StartNew();
        var items = _contentRepository.GetItems(contentReferences, language)
            .Where(s => !s.IsDeleted && s.IsPublished()).ToList();
        try
        {
            JobMessageScope.OnStatusChanged(
                $"{prefixLog} - Start index chunks - {contentReferences.Count} refs and {items.Count} items at {DateTime.UtcNow}");
            var epiFindSerializer = Serializer.CreateDefault();
            epiFindSerializer.ContractResolver = _client.Conventions.ContractResolver;
            _client.CustomizeSerializer(epiFindSerializer);
            string disableIndexFieldDisplayName = null;
            var disableIndexFieldName = nameof(IIndexingDisable.IndexingDisabled);
            var validContents = new List<IContent>();
            foreach (var item in items)
            {
                try
                {
                    if (!ContentIndexer.Instance.ShouldIndex(item))
                    {
                        var skipIndexMessage = "Content is ignored by site configuration";
                        if (item is IIndexingDisable {IndexingDisabled: true})
                        {
                            disableIndexFieldDisplayName ??=
                                item.Property[disableIndexFieldName].TranslateDisplayName();

                            var isHiddenField = item.Property[disableIndexFieldName]?.DisplayEditUI != true;
                            skipIndexMessage =
                                $"{skipIndexMessage} - \"{disableIndexFieldDisplayName}\"{(isHiddenField ? "(is hidden)" : string.Empty)} is checked";
                        }

                        indexedItemsResults.Add(new IndexItemResult(item)
                        {
                            IndexStatus = IndexStatus.None,
                            Message = skipIndexMessage,
                        });
                        continue;
                    }

                    ThrowIfCancellationRequested();
                    epiFindSerializer.Serialize(item);
                    validContents.Add(item);
                }
                catch (Exception e)
                {
                    indexedItemsResults.Add(new IndexItemResult(item)
                    {
                        IndexStatus = IndexStatus.Error,
                        Message = $"Serialization error: {e.Message}",
                    });
                    _logger.Error(e,
                        $"Serialize content {item.ContentLink} - {item.Name} - {((ILocalizable) (item)).Language.Name} error: {e.Message}");
                    if (CancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                }
            }

            var indexOptions = new IndexOptions
            {
                IndexAllLanguageVersions = false,
            };

            ThrowIfCancellationRequested();
            foreach (var validContentChunks in validContents.Chunk(50))
            {
                var chunkIndexResults =
                    (await ContentIndexer.Instance.IndexAsync(validContentChunks, indexOptions)).ToList();

                foreach (var item in validContentChunks)
                {
                    ThrowIfCancellationRequested();
                    var indexResult = new IndexItemResult(item);
                    indexedItemsResults.Add(indexResult);

                    var findIndexResult =
                        chunkIndexResults.FirstOrDefault(s => s.ContentLink == item.ContentLink);

                    if (findIndexResult == null)
                    {
                        indexResult.IndexStatus = IndexStatus.Error;
                        indexResult.Message = "Content was not indexed";
                        continue;
                    }

                    if (!findIndexResult.Ok)
                    {
                        indexResult.IndexStatus = IndexStatus.Error;
                        indexResult.Message = findIndexResult.Error;
                        continue;
                    }

                    indexResult.IndexStatus = IndexStatus.Success;
                }

                JobMessageScope.OnStatusChanged(
                    $"{prefixLog} - indexed items - {indexedItemsResults.Count} items at {DateTime.UtcNow}");
            }

            JobMessageScope.OnStatusChanged(
                $"{prefixLog} - End   index chunks with {contentReferences.Count} refs and {items.Count} items at {DateTime.UtcNow} - {stopwatch}");
        }
        catch (Exception e)
        {
            var chunksInfo = string.Join(", ", items.Select(GetContentInfo));
            var message =
                $"Index content chunks {chunksInfo} error: {e.Message}";
            _logger.Error(e, message);
            foreach (var content in items)
            {
                indexedItemsResults.Add(new IndexItemResult(content)
                {
                    IndexStatus = IndexStatus.Error,
                    Message = e.Message,
                });
            }
        }

    }

    private string GetContentInfo(IContent content)
    {
        return $"{content.Name} ({content.ContentLink} - {(content as ILocalizable)?.Language.Name})";
    }

    private class IndexSettingResult
    {
        public string Message { get; set; }

        public StringBuilder Summary { get; set; } = new();
        public bool IsSuccess { get; set; }
        public List<IndexContentTypeResult> Items { get; set; } = new();
    }

    private class IndexSettingResults
    {
        public string Message { get; set; }

        public StringBuilder Summary { get; set; } = new();
        public bool IsSuccess { get; set; }
        public List<IndexSettingResult> Items { get; set; } = new();
    }

    private class IndexContentTypeResult
    {
        public string Summary { get; set; }
        public string ContentTypeName { get; set; }

        public string Message { get; set; }

        public int TotalFailed { get; set; }

        public int TotalSuccess { get; set; }

        public int TotalItem { get; set; }

        public bool IsSuccess { get; set; }

        public string ConfigurationType { get; set; }
    }

    private enum IndexStatus
    {
        None,
        Success,
        Error
    }

    private class IndexItemResult
    {
        public string Name { get; set; }

        public string ContentLink { get; set; }

        public string LanguageBranch { get; set; } = string.Empty;

        public string Message { get; set; }

        public IndexStatus IndexStatus { get; set; }

        public IndexItemResult()
        {
        }

        public IndexItemResult(IContent content)
        {
            Name = content.Name;
            ContentLink = content.ContentLink.ToString();
            LanguageBranch = (content as ILocalizable)?.Language.Name ?? string.Empty;
        }

        public override string ToString()
        {
            return
                $"{Name}({ContentLink}{(string.IsNullOrWhiteSpace(LanguageBranch) ? string.Empty : $" - {LanguageBranch}")}){(string.IsNullOrWhiteSpace(Message) ? string.Empty : $" : {Message}")}";
        }
    }
}