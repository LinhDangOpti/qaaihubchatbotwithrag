using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using EnumsNET;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Internal;
using EPiServer.DataAbstraction;
using EPiServer.Logging;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.SendJobFailNotifications;

[ScheduledPlugIn(GUID = "CC56C42D-C799-4200-9C7A-E69D38DD11A7",
    DisplayName = "Migrate social media links - customized")]
public class MigrateSocialMediaLinksJob : EricssonBaseScheduleJob
{
    private readonly ServiceAccessor<ContentSoftLinkIndexer> _contentSoftLinkIndexer;
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IContentRepository _contentRepository;
    private readonly ServiceAccessor<IContentSoftLinkRepository> _contentSoftLinkRepo;

    public MigrateSocialMediaLinksJob(ServiceAccessor<ContentSoftLinkIndexer> contentSoftLinkIndexer,
        IContentModelUsage contentModelUsage, IContentTypeRepository contentTypeRepository,
        IContentRepository contentRepository, ServiceAccessor<IContentSoftLinkRepository> contentSoftLinkRepo)
    {
        _contentSoftLinkIndexer = contentSoftLinkIndexer;
        _contentModelUsage = contentModelUsage;
        _contentTypeRepository = contentTypeRepository;
        _contentRepository = contentRepository;
        _contentSoftLinkRepo = contentSoftLinkRepo;
    }


    protected override string ExecuteInternal()
    {
        var contentUsages =
            _contentModelUsage.ListContentOfContentType(_contentTypeRepository.Load<SocialMediaLinksBlock>());

        var contentLinks = contentUsages.Select(x => x.ContentLink).Distinct().ToList();
        var contents = _contentRepository.GetItems(contentLinks, CultureInfo.InvariantCulture)
            .GroupBy(s => (s as ILocalizable).Language.Name)
            .SelectMany(s =>
            {
                var itemsInLanguages = new List<IContent>();
                var contentsByIdGroup = s.GroupBy(c => c.ContentLink.ID);
                foreach (var contentsVersionById in contentsByIdGroup)
                {
                    var contentsVersion = contentsVersionById.OfType<IVersionable>().ToList();
                    var latestContent =
                        contentsVersion.FirstOrDefault(t => t.Status == VersionStatus.Published) as IContent;
                    if (latestContent != null)
                    {
                        itemsInLanguages.Add(latestContent);
                    }
                }

                return itemsInLanguages;
            }).ToList();

        var stopwatch = Stopwatch.StartNew();
        SummaryMessage.AppendLine($" - Start migrate social media links for {contents.Count} contents");
        var migrateResults = new List<JobMessageResultExtend>();
        foreach (var content in contents)
        {
            var updateResult = new JobMessageResultExtend()
            {
                Key = $"{content.Name}-{content.ContentLink}-{(content as ILocalizable).Language.Name}",
                Content = content
            };
            migrateResults.Add(updateResult);
            try
            {
                var links = _contentSoftLinkIndexer().GetLinks(content);
                _contentSoftLinkRepo().Save(content.ContentLink.ToReferenceWithoutVersion(),
                    content is ILocalizable localizable ? localizable.Language : null, links, false);
                updateResult.Status = JobResultStatus.Success;
            }
            catch (Exception e)
            {
                Logger.Error($"Migrate links for block {updateResult.Key} error: {e.Message}", e);
                updateResult.Status = JobResultStatus.Error;
                updateResult.Message = e.Message;
            }
        }

        var totalFails = migrateResults.Count(s => s.Status == JobResultStatus.Error);
        foreach (var migrateResultGrouping in migrateResults.GroupBy(s => s.Status))
        {
            SummaryMessage.AppendLine($" - Status: {migrateResultGrouping.Key.AsString()}");
            foreach (var migrateResult in migrateResultGrouping.OrderBy(s => s.Content?.ContentLink).ThenBy(s =>
                         s.Content is ILocalizable localizable ? localizable.Language.Name : string.Empty))
            {
                SummaryMessage.AppendLine($"   - {migrateResult.Key}: {migrateResult.Message}");
            }
        }

        stopwatch.Stop();
        SummaryMessage.Insert(0,
            $"Total migrated links: {migrateResults.Count},  {totalFails} errors, {migrateResults.Count - totalFails} success - took {stopwatch.Elapsed}");
        JobLogger.WriteLog(SummaryMessage.ToString());
        if (totalFails > 0)
        {
            throw new Exception($"<p>Has error while migrating social media links</p> {GetDownloadLink()}");
        }

        return GetSummary();
    }
}