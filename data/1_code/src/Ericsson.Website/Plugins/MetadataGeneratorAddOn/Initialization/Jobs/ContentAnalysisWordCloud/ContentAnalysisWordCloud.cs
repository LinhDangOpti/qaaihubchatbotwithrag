#nullable enable
using EPiServer;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.WordCloudGenerate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Models;
using Ericsson.Core.Services.RecentlyChangedContents;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs.ContentAnalysisWordCloud
{
    [ScheduledPlugIn(DisplayName = "Content analysis update word cloud on publish - customized",
        GUID = Guid,
        Description = "Update word cloud of Changed items",
        SortIndex = 10000, IntervalType = ScheduledIntervalType.Minutes, IntervalLength = 2, DefaultEnabled = true)]
    public class ContentAnalysisWordCloud : RecentlyChangedBaseScheduleJob
    {
        public const string Guid = "DF246C77-8C08-42FD-B0F1-55D7953717FF";
        public const string LogContainerGuid = "F32B06AE-1330-457B-B2B9-D692D205589A";
        protected override TimeSpan IntervalMessageTime => TimeSpan.FromSeconds(1);

        private readonly IGenerateWordCloudService _generateWordCloudService;

        public ContentAnalysisWordCloud(
            IGenerateWordCloudService generateWordCloudService)
        {
            _generateWordCloudService = generateWordCloudService;
            JobLogger = CommonLogger.GetLogger(LogContainerGuid, TimeSpan.FromDays(30));
        }

        protected override async Task<IList<ContentUpdateMessage>> ExecuteAsync()
        {
            return await ReGenerateWordCloud();
        }

        public async Task<IList<ContentUpdateMessage>> ReGenerateWordCloud()
        {
            var settings = ServiceLocator.Current.GetInstance<IMetadataSettingService>().GetSettingModel(false);
            if (settings?.DaysToKeepPublishJobLog > 0)
            {
                JobLogger.SetLogTime(TimeSpan.FromDays(settings.DaysToKeepBulkJobLog));
            }

            if (RecentlyChangedDdsService.GetOrCreateSetting().IsDisabled)
            {
                throw new Exception(
                    "Settings for this job is disabled, please enable it here   (/recently-changed-contents)");
            }

            var generateToTime = JobStartTime.AddMinutes(-(settings?.DelayMinutesRunGenerate ?? 0));

            var recentlyChangedContents = await RecentlyChangedContentServices.GetChangedContentsAsync(
                JobStatus.LastExecTime, generateToTime, ContentEventType.Published, ContentDeviceType.Client, "en",
                cancellationToken: CancellationToken);

            recentlyChangedContents.AddRange(await GetLastFailItems());
            RecentlyChangedContents = RecentlyChangedContentService.GetPagesInfo(recentlyChangedContents)
                .Where(_ => FilterPage(_.UpdatePage)).ToList();

            if (!RecentlyChangedContents.Any())
            {
                OnMessageChanged("No items to generate word cloud", addToSummary: true);
                return JobMessages;
            }

            JobMessages =
                await _generateWordCloudService.GenerateWordCloud(RecentlyChangedContents, CancellationToken);

            return JobMessages;
        }

        private bool FilterPage(PublicContentPage page)
        {
            return PopulateWordCloudHelper.FilterWordCloudPage(page) && !page.PreventJobRegenerateWordCloud
                                                                     && PopulateWordCloudConstants.AllowTypes.Contains(
                                                                         page.GetOriginalType());
        }
    }
}