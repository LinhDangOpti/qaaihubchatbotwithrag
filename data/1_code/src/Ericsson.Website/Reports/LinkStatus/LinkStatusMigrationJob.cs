using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Internal;
using EPiServer.Data;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Website.Reports.LinkStatus;

[ScheduledPlugIn(DisplayName = "Link status migration job - customized",
    GUID = JobId,
    SortIndex = 1000000)]
public class LinkStatusMigrationJob : EricssonBaseScheduleJob
{
    public const string JobId = "F889F9C5-5CCD-46FD-B930-9C87785748B2";
    private readonly ServiceAccessor<IDatabaseExecutor> _databaseExecutor;
    private readonly ServiceAccessor<ContentSoftLinkIndexer> _contentSoftLinkIndexer;
    private readonly ServiceAccessor<IContentSoftLinkRepository> _contentSoftLinkRepo;
    private readonly IWebsiteLogger _websiteLogger;

    public LinkStatusMigrationJob(ServiceAccessor<IDatabaseExecutor> databaseExecutor,
        ServiceAccessor<IContentSoftLinkRepository> contentSoftLinkRepo,
        ServiceAccessor<ContentSoftLinkIndexer> contentSoftLinkIndexer, IWebsiteLogger websiteLogger)
    {
        _databaseExecutor = databaseExecutor;
        _contentSoftLinkRepo = contentSoftLinkRepo;
        _contentSoftLinkIndexer = contentSoftLinkIndexer;
        _websiteLogger = websiteLogger;
        JobLogger.SetLogTime(TimeSpan.FromDays(365));
    }

    protected override string ExecuteInternal()
    {
        var clock = Stopwatch.StartNew();
        Console.WriteLine("Starting migration link status");
        var ids = new List<(string id, int languageId)>();
        var executor = _databaseExecutor();
        executor.Execute(() =>
        {
            var cmd = executor.CreateCommand(
                $@"select distinct fkOwnerContentID, OwnerLanguageID from [dbo].[tblContentSoftLink]
                    WHERE fkOwnerPropertyDefinitionID is null",
                CommandType.Text);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ids.Add((reader["fkOwnerContentId"].ToString(), reader.GetInt32("OwnerLanguageID")));
            }
        });
        
        OnMessageChanged($"Total item to migrate:{ids.Count}", addToSummary: true);
        var languageRepo = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();
        var languages = languageRepo.ListEnabled();
        var items = new List<IContent>();

        var repo = ServiceLocator.Current.GetInstance<IContentRepository>();

        foreach (var idsByLang in ids.GroupBy(_ => _.languageId))
        {
            var language = languages.First(_ => _.ID == idsByLang.Key);
            var currentItems = repo.GetItems(idsByLang.Select(_ => new ContentReference(_.id)), language.Culture);
            items.AddRange(currentItems);
        }

        foreach (var content in items)
        {
            var contentInfo = GetContentInfo(content);
            try
            {
                var links = _contentSoftLinkIndexer().GetLinks(content);
                _contentSoftLinkRepo().Save(content.ContentLink.ToReferenceWithoutVersion(),
                    (content as ILocalizable)?.Language, links, false);

                OnMessageChanged($" - content: {contentInfo} - successfully", addToSummary: true);
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, $"Migrate content: {contentInfo} error:");
                OnMessageChanged($" - content: {contentInfo} - error: {e.Message}", addToSummary: true);
            }
        }

        clock.Stop();
        Console.WriteLine($"Migration link status end after: {clock.Elapsed}");
        JobLogger.WriteLog(SummaryMessage.ToString());
        return GetSummary();
    }

    private string GetContentInfo(IContent content)
    {
        return $"{content.Name}-{content.ContentLink}-{(content as ILocalizable)?.Language}";
    }
}