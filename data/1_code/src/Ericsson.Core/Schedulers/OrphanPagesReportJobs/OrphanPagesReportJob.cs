#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.PlugIn;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Schedulers.OrphanPagesReportJobs.Models;
using Ericsson.Core.Schedulers.OrphanPagesReportJobs.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Ericsson.Core.Schedulers.OrphanPagesReportJobs
{
    [ScheduledPlugIn(DisplayName = "Orphan pages report job - customized",
        GUID = JobId,
        SortIndex = 1000000)]
    public class OrphanPagesReportJob : EricssonBaseScheduleJob
    {
        private const string JobId = "F904F6C4-5CCD-55FD-B660-9C87785748B2";
        private readonly IOrphanPageReportService _orphanPageReportService;
        private readonly IContentRepository _contentRepository;
        private readonly IContentTypeRepository _contentTypeRepository;

        public OrphanPagesReportJob(IOrphanPageReportService orphanPageReportService,
            IContentRepository contentRepository, IContentTypeRepository contentTypeRepository)
        {
            _orphanPageReportService = orphanPageReportService;
            _contentRepository = contentRepository;
            _contentTypeRepository = contentTypeRepository;
        }

        protected override string ExecuteInternal()
        {
            var stopwatch = Stopwatch.StartNew();
            using var scope = new ContentCacheScope();
            scope.SlidingExpiration = TimeSpan.FromMinutes(5);
            var data = _orphanPageReportService.GetAllOrphanPages(CancellationToken);
            var reportDetail = CreateReport(data.ContentsHasNoPropertyListReferTo.Items);
            Console.WriteLine($"Total time of job {stopwatch.Elapsed}");
            CancellationToken.ThrowIfCancellationRequested();
            return
                $"Job execute successfully after {stopwatch.Elapsed}, click <a href='{reportDetail.GetFriendlyUrl()}'>here</a> to download report";
        }

        private OfficeFile CreateReport(IEnumerable<RelatedContentInfoData> items)
        {
            var functionStopwatch = Stopwatch.StartNew();
            var itemsList = items.ToList();

            var pageTypesDictionary = _contentTypeRepository.List()
                .Where(t => t.ModelType != null && t.ModelType.IsAssignableTo(typeof(PublicContentPage)))
                .ToDictionary(t => t.ID);

            var pages = IContentRepositoryHelper
                .GetItemsParallel(itemsList.Select(i => i.ContentReference),
                    settings: LanguageSelector.MasterLanguage(), maxItemsPerThread: 2000).OfType<PublicContentPage>()
                .Where(p => p.QueryDistinctAccess(AccessLevel.Read)).ToList();

            var orphanPagesWithTypes = pages
                .Select(p => new
                {
                    Page = p,
                    ContentType = pageTypesDictionary[p.ContentTypeID]
                })
                .OrderBy(p => p.ContentType.LocalizedName).ThenBy(p => p.Page.Name).ToList();
            Console.WriteLine(
                $"Total time to get items : ids: {itemsList.Count}, pages: {orphanPagesWithTypes.Count()} take {functionStopwatch.Elapsed}");

            functionStopwatch.Restart();

            var headers = new List<string>()
            {
                "Page name", "Source url", "No. of language versions",
                "Publication date", "Last changed", "Change by",
                "Language", "Page type"
            };
            var isDevelopment = ServiceLocator.Current.GetInstance<IHostEnvironment>().IsDevelopment();
            if (isDevelopment)
            {
                headers.Insert(0, "Content Id");
                headers.Insert(1, "Is leaf item");
            }

            var data = new DataSet();
            var dataTable = new DataTable();
            data.Tables.Add(dataTable);
            foreach (var header in headers)
            {
                dataTable.Columns.Add(header);
            }

            foreach (var orphanPagesWithType in orphanPagesWithTypes)
            {
                CancellationToken.ThrowIfCancellationRequested();
                var orphanPage = orphanPagesWithType.Page;
                var contentType = orphanPagesWithType.ContentType;
                var rowData = new List<object?>
                {
                    orphanPage.Name, GetPageUrl(orphanPage), orphanPage.ExistingLanguages.Count(),
                    orphanPage.StartPublish, orphanPage.Changed,
                    orphanPage.ChangedBy, orphanPage.Language.Name,
                    contentType.LocalizedName
                };
                if (isDevelopment)
                {
                    var isLeafItem = _contentRepository.GetDescendents(orphanPage.ContentLink).IsNullOrEmpty();
                    rowData.Insert(0, $"{orphanPage.ContentLink.ID}");
                    rowData.Insert(1, isLeafItem);
                }

                dataTable.Rows.Add(rowData.ToArray());
            }

            Console.WriteLine($"total time to create report {functionStopwatch.Elapsed}");
            CancellationToken.ThrowIfCancellationRequested();
            var container = GetOrCreateContainer();
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH-mm-ss");
            Console.WriteLine("Start exporting");
            using var excelStream = ExcelHelper.ExportDataSet(data, CancellationToken);
            CancellationToken.ThrowIfCancellationRequested();
            var fileName = $"Orphan pages report_{timestamp}";
            var file = MediaHelpers.SaveOfficeFile(excelStream, ".xlsx", fileName, string.Empty, container.ContentLink);
            return file;
        }

        private ContentAssetFolder GetOrCreateContainer()
        {
            var repo = ServiceLocator.Current.GetInstance<IContentRepository>();
            const string containerName = "Orphan Pages Reports";
            var existingContainer = repo.GetChildren<ContentAssetFolder>(ContentReference.GlobalBlockFolder)
                ?.FirstOrDefault(m => m.Name.Equals(containerName));

            if (existingContainer == null)
            {
                existingContainer = repo.GetDefault<ContentAssetFolder>(ContentReference.GlobalBlockFolder);
                existingContainer.Name = containerName;
                repo.Save(existingContainer, SaveAction.Publish, AccessLevel.NoAccess);
            }

            return existingContainer;
        }

        private string GetPageUrl(PublicContentPage page)
        {
            if (page.LinkURL?.StartsWith("http") == true)
            {
                return page.LinkURL;
            }

            var url = UrlResolver.Current.GetUrl(page.ContentLink, page.Language.Name,
                new VirtualPathArguments()
                {
                    ForceAbsolute = true
                });

            return url;
        }
    }
}