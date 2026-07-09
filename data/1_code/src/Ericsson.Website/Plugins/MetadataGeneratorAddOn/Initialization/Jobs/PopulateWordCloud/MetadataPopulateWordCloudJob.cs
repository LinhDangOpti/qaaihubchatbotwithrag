#nullable enable
using System;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find.Cms;
using EPiServer.PlugIn;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.WordCloudGenerate;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Web.Mvc.Html.Internal;
using Ericsson.Core.Models;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs.PopulateWordCloud
{
    [ScheduledPlugIn(DisplayName = "Content analysis bulk update word cloud - customized",
        Description =
            "Initialize word cloud for all pages that it's based on the configuration in the plugin page (/metadataConfiguration/Index)",
        GUID = JobId)]
    public class MetadataPopulateWordCloudJob : EricssonBaseScheduleJob
    {
        public const string JobId = "ABB294BE-E1DF-4BD5-B648-BA0DF75F0B5F";
        public const string LogContainerGuid = "ABB294BE-E1DF-4BD5-B648-AB0FD75F0B5F";
        private readonly IContentRepository _contentRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _contentModelUsage;
        private readonly MetadataSettingModel _metadataSettingModel;
        private readonly IGenerateWordCloudService _generateWordCloudService;
        private int _totalGeneratedItems;

        public MetadataPopulateWordCloudJob(IContentRepository contentRepository,
            IContentTypeRepository contentTypeRepository,
            IContentModelUsage contentModelUsage,
            IMetadataSettingService metadataSettingService,
            IGenerateWordCloudService generateWordCloudService)
        {
            _contentRepository = contentRepository;
            _contentTypeRepository = contentTypeRepository;
            _contentModelUsage = contentModelUsage;
            _generateWordCloudService = generateWordCloudService;
            _metadataSettingModel = metadataSettingService.GetSettingModel(false)
                                    ?? throw new Exception(
                                        "No Config found, Please set up your config (/metadataConfiguration/Index) ");
            IsStoppable = true;
            JobLogger = CommonLogger.GetLogger(LogContainerGuid, TimeSpan.FromDays(1));
        }

        protected override string ExecuteInternal()
        {
            using var jobLogScope = new JobMessageScope(OnStatusChanged, "Content analysis bulk update word cloud");
            if (_metadataSettingModel.DaysToKeepBulkJobLog > 0)
            {
                JobLogger.SetLogTime(TimeSpan.FromDays(_metadataSettingModel.DaysToKeepBulkJobLog));
            }

            var stopWatch = Stopwatch.StartNew();
            var generateTypes = PopulateWordCloudHelper.GetGeneratingTypesFromSettings(_metadataSettingModel);

            if (!generateTypes.Any())
            {
                return " - No specific types are selected";
            }

            var updateResults = PopulateWordCloud(generateTypes).Result;

            var successItems = updateResults.Where(m => m.Status == UpdateStatus.Success).ToList();
            var failItems = updateResults.Where(m => m.Status == UpdateStatus.Fail).ToList();
            SummaryMessage.Insert(0,
                @$" - Total items to generate = {_totalGeneratedItems} | success: {successItems.Count} | fail: {failItems.Count} | no-change: {updateResults.Count - successItems.Count - failItems.Count}
");

            stopWatch.Stop();

            SummaryMessage.AppendLine($" - Finished after {stopWatch.Elapsed}");
            var messageString = SummaryMessage.ToString();
            JobLogger.WriteLog(messageString);
            var errors = failItems.Select(_ => _.ToString()).ToList();
            ThrowIfErrors(errors);
            return GetSummary();
        }

        protected override void OnMessageChanged(string statusMessage, bool isImmediately = false,
            bool shouldLog = false,
            bool addToSummary = true)
        {
            if (addToSummary)
            {
                SummaryMessage.AppendLine($"{statusMessage}");
            }

            if (shouldLog)
            {
                JobLogger.WriteLog(statusMessage);
            }

            JobMessageScope.OnStatusChanged(statusMessage);
        }

        private async Task<IList<ContentUpdateMessage>> PopulateWordCloud(IList<int> typesToGeneratedId)
        {
            var migratedTypes = new List<int>();
            var results = new List<ContentUpdateMessage>();
            var configMessage = new StringBuilder();
            if (!typesToGeneratedId.Any())
            {
                OnMessageChanged(" - No specific types are selected");
                return results;
            }

            configMessage.AppendLine(" - Start generating word cloud for pages");
            var typesToGenerated = _contentTypeRepository.List()
                .Where(m => typeof(PublicContentPage).IsAssignableFrom(m.ModelType))
                .Where(m => typesToGeneratedId.Contains(m.ID)).ToList();

            if (!typesToGenerated.Any())
            {
                configMessage.Append(" - No specific types are selected");
                OnMessageChanged(configMessage.ToString());

                return results;
            }

            configMessage.AppendLine(
                $" - types to generate {typesToGeneratedId.Count} types ; {string.Join(", ", typesToGenerated.Select(m => m.LocalizedName))}");

            if (string.IsNullOrWhiteSpace(_metadataSettingModel.RootIdForGeneratingJob))
            {
                configMessage.Append(" - No specific root is selected");
                OnMessageChanged(configMessage.ToString());
                return results;
            }

            var rootIdReference = new ContentReference(_metadataSettingModel.RootIdForGeneratingJob);
            var rootItem = _contentRepository.Get<IContent>(rootIdReference);
            configMessage.AppendLine($" - Root Item: {rootItem.ContentLink.ID} - {rootItem.Name}");
            configMessage.AppendLine(
                $" - OnlyGenerateNoWordCloudPage : {_metadataSettingModel.OnlyGenerateNoWordCloudPage};  DaysToKeepBulkJobLog: {_metadataSettingModel.DaysToKeepBulkJobLog};GenerateOldType : {_metadataSettingModel.GenereateOldType}");
            configMessage.AppendLine(" - Item Details: ");

            OnMessageChanged(configMessage.ToString());

            var itemsToGenerate = _contentRepository.GetDescendents(rootIdReference).ToList();
            itemsToGenerate.Add(rootIdReference);

            foreach (var contentType in typesToGenerated)
            {
                var contentReferences = _contentModelUsage.ListContentOfContentType(contentType)
                    .Where(m => m.LanguageBranch == "en")
                    .Select(m => new ContentReference(m.ContentLink.ID)).DistinctBy(m => m.ID)
                    .Where(m => itemsToGenerate.Any(n => n.ID == m.ID))
                    .ToList();

                if (!contentReferences.Any())
                {
                    continue;
                }


                foreach (var contentRefs in contentReferences.Chunk(PopulateWordCloudConstants.MaxPageToFetchFromCMS))
                {
                    ThrowIfCancellationRequested();
                    var pages = _contentRepository.GetItems(contentRefs, new CultureInfo("en"))
                        .OfType<PublicContentPage>()
                        .Where(p => !p.PreventJobRegenerateWordCloud)
                        .Where(p => !_metadataSettingModel.OnlyGenerateNoWordCloudPage ||
                                    string.IsNullOrWhiteSpace(p.MetaKeywordWordCloud))
                        .Where(p => p is {Status: VersionStatus.Published, StopPublish: null}
                                    && p.RolesWithReadAccess().Contains("Everyone"))
                        .ToList();

                    _totalGeneratedItems += pages.Count;
                    results.AddRange(await RunPopulateChunkPages(pages));
                }


                if (!migratedTypes.Contains(contentType.ID))
                {
                    migratedTypes.Add(contentType.ID);
                }
            }

            PopulateWordCloudHelper.SaveMigratedTypes(migratedTypes);
            return results;
        }

        private async Task<IList<ContentUpdateMessage>> RunPopulateChunkPages(ICollection<PublicContentPage> pages)
        {
            var results = new List<ContentUpdateMessage>();

            foreach (var requestPagesChunks in pages.Chunk(PopulateWordCloudConstants.MaxJobToFetchHtml))
            {
                ThrowIfCancellationRequested();
                var updatePages = requestPagesChunks.Select(_ => new UpdateModifiedDateInfo
                {
                    UpdatePage = _,
                    VersionSavedTimeUtc = _.Saved.ToUniversalTime()
                }).ToList();
                var generateChunkResult =
                    await _generateWordCloudService.GenerateWordCloud(updatePages, CancellationToken);
                results.AddRange(generateChunkResult);
                ShowMessage(generateChunkResult);
            }

            return results;
        }

        private void ShowMessage(IList<ContentUpdateMessage> messages)
        {
            var messageString = new StringBuilder();
            foreach (var contentUpdateMessage in messages)
            {
                messageString.AppendLine($"   -  {contentUpdateMessage.ToString()}");
            }

            OnMessageChanged(messageString.ToString());
        }
    }
}