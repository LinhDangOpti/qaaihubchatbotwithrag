using EPiServer;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using EPiServer.Framework.Localization;
using EPiServer.Web;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EPiServer.Logging;
using Microsoft.Extensions.Logging;

namespace Ericsson.Website.Reports.TagPages
{
    /// <summary>
    /// Controller class for custom tag pages report.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
    [Route("[controller]")]
    public class TagPagesReportController : Controller
    {
        protected IContentRepository ContentFactory { get; set; }

        private ISiteDefinitionRepository _siteDefinitionRepository;
        
        private readonly ILogger<TagPagesReportController> _logger;

        /// <summary>
        /// The search client
        /// </summary>
        private readonly IClient _client = SearchClient.Instance;

        public TagPagesReportController(
          IContentRepository contentFactory,
          ISiteDefinitionRepository siteDefinitionRepository,
          ILogger<TagPagesReportController> logger)
        {
            ContentFactory = contentFactory;
            _siteDefinitionRepository = siteDefinitionRepository;
            _logger = logger;
        }

        [Route("[action]")]
        public ActionResult Index(string message)
        {
            return View("~/Reports/TagPages/Views/Index.cshtml", message);
        }

        [Route("[action]")]
        public ActionResult ExportExcel()
        {
            var now = DateTime.Now;
           
            // Queue the task async
            Hangfire.BackgroundJob.Enqueue(() => ExportTagReportsAsync(now));
            return RedirectToAction("Index",
                new {message = LocalizationService.Current.GetString("/reports/tagpages/messages/generating")});
        }

        public void ExportTagReportsAsync(DateTime createDateTime)
        {
            var reverseTicks = (DateTime.MaxValue - createDateTime).Ticks;
            // use reverse ticks to sort by desc
            var fileUniqueName = $"{reverseTicks}_{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}";
            // Loop through each site to perform generation
            var sites = _siteDefinitionRepository.List();
            foreach (var site in sites)
            {
                ExportTagReport(site, fileUniqueName);
            }
        }

        /// <summary>
        /// Exports the tag report for individual site.
        /// </summary>
        /// <param name="site"></param>
        /// <param name="fileUniqueName"></param>
        public void ExportTagReport(SiteDefinition site, string fileUniqueName)
        {
            try
            {
                if (!ContentFactory.TryGet<StartPage>(site.StartPage, out var startPage))
                {
                    return;
                }

                var settingsPage =
                    ContentFactory.GetChildren<SiteSettingsPage>(startPage.ContentLink).FirstOrDefault();
                if (ContentReference.IsNullOrEmpty(settingsPage?.TagPagesReportContainer))
                {
                    return;
                }

                var report = new DataSet();
                report.Tables.Add(GenerateMarketTagReport(startPage, settingsPage));
                report.Tables.Add(GenerateContentTypeTagReport(startPage, settingsPage));
                report.Tables.Add(GenerateCategoryTagReport(startPage, settingsPage));
                report.Tables.Add(GenerateContributorTagReport(startPage, settingsPage));
                report.Tables.Add(GenerateInternalTagReport(startPage, settingsPage));

                var excelStream = ExcelHelper.ExportDataSet(report);

                MediaHelpers.SaveOfficeFile(excelStream, ".xlsx",
                    $"Tag tab information report_{fileUniqueName}_{settingsPage!.ContentLink.ID:D10}",
                    $"Tag tab information report_{fileUniqueName}", settingsPage.TagPagesReportContainer);
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Export tag report for site {site.Name} - {fileUniqueName} error - {e.Message}");
            }
        }

        private DataTable GenerateMarketTagReport(StartPage startPage, SiteSettingsPage settingsPage)
        {
            var result = new List<MarketTagPage>();

            // Prepare Data table for csv export
            var exportTable = new DataTable("Visible to market");

            // Prepare Column
            exportTable.Columns.Add("ID");
            exportTable.Columns.Add("Market tag");
            exportTable.Columns.Add("No. of occurrences");

            if (settingsPage != null 
                 && !ContentReference.IsNullOrEmpty(settingsPage.MarketTagContainer)
                 && !ContentReference.IsNullOrEmpty(settingsPage.TagPagesReportContainer))
            {
                var marketPages = ContentFactory.GetDescendents(settingsPage.MarketTagContainer)?
                    .Select(x => ContentFactory.Get<PageData>(x, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())))
                    .Where(x => x is MarketTagPage)
                    .Cast<MarketTagPage>().Distinct(new MarketTagPage.Comparer()).OrderBy(t => t.MarketName).ToList();

                // Sort the markets so that Global market is always on top.
                var globalMarket = marketPages?.FirstOrDefault(t =>
                    t.ContentLink.CompareToIgnoreWorkID(settingsPage.GlobalMarketTagPage));
                if (globalMarket != null)
                {
                    result = new List<MarketTagPage>();
                    result.Add(globalMarket);
                    result.AddRange(marketPages.Where(t =>
                        !t.ContentLink.CompareToIgnoreWorkID(settingsPage.GlobalMarketTagPage)));
                }
                else
                {
                    result = marketPages?.ToList();
                }

                // Add row for individual market tag page
                if (result.Any())
                {
                    foreach (var marketTagPage in result)
                    {
                        var filter = BuildMarketTagFilter<PublicContentPage>(marketTagPage);
                        var queryResult = _client.Search<PublicContentPage>(Language.All).Filter(t =>
                                t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                            .Filter(filter).GetContentResult();

                        var row = new object[]
                        {
                            marketTagPage.ContentLink.ID,
                            marketTagPage.Name,
                            queryResult.TotalMatching
                        };

                        exportTable.Rows.Add(row);
                    }
                }

                // Last row for pages without any market tag
                var nonTaggedPagesResult = _client.Search<PublicContentPage>(Language.All)
                    .Filter(t => t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                    .Filter(t => !t.MarketVisible.Exists() | t.MarketVisible.Count(0)).GetContentResult();

                var lastRow = new object[]
                {
                    string.Empty,
                    "No. of pages that have no market tag",
                    nonTaggedPagesResult.TotalMatching
                };

                // Add empty row
                exportTable.Rows.Add();

                // Add last row
                exportTable.Rows.Add(lastRow);
            }

            return exportTable;
        }

        private DataTable GenerateCategoryTagReport(StartPage startPage, SiteSettingsPage settingsPage)
        {
            // Prepare Data table for csv export
            var exportTable = new DataTable("Category");

            // Prepare Column
            exportTable.Columns.Add("ID");
            exportTable.Columns.Add("Category tag");
            exportTable.Columns.Add("No. of occurrences");

            if (settingsPage != null
                 && !ContentReference.IsNullOrEmpty(settingsPage.CategoryTagContainer)
                 && !ContentReference.IsNullOrEmpty(settingsPage.TagPagesReportContainer))
            {
                var tagPages = ContentFactory.GetDescendents(settingsPage.CategoryTagContainer)
                    .Select(x => ContentFactory.Get<PageData>(x, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())))
                    .Where(x => x is TagPage)
                    .Cast<TagPage>().OrderBy(t => t.Name).ToList();

                // Add row for individual tag page
                if (tagPages.Any())
                {
                    foreach (var tagPage in tagPages)
                    {
                        var queryResult = _client.Search<PublicContentPage>(Language.All).Filter(t =>
                                t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                            .Filter(x => x.ContentTags.MatchContained(m => m.ID, tagPage.ContentLink.ID)).GetContentResult();

                        var row = new object[]
                        {
                            tagPage.ContentLink.ID,
                            tagPage.Name,
                            queryResult.TotalMatching
                        };

                        exportTable.Rows.Add(row);
                    }
                }

                // Last row for pages without any tag
                var nonTaggedPagesResult = _client.Search<PublicContentPage>(Language.All)
                    .Filter(t => t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                    .Filter(t => !t.ContentTags.Exists() | t.ContentTags.Count(0)).GetContentResult();

                var lastRow = new object[]
                {
                    string.Empty,
                    "No. of pages that have no category tag",
                    nonTaggedPagesResult.TotalMatching
                };

                // Add empty row
                exportTable.Rows.Add();

                // Add last row
                exportTable.Rows.Add(lastRow);
            }

            return exportTable;
        }

        private DataTable GenerateContentTypeTagReport(StartPage startPage, SiteSettingsPage settingsPage)
        {
            // Prepare Data table for csv export
            var exportTable = new DataTable("Content type");

            // Prepare Column
            exportTable.Columns.Add("ID");
            exportTable.Columns.Add("Content type tag");
            exportTable.Columns.Add("No. of occurrences");

            if (settingsPage != null
                 && !ContentReference.IsNullOrEmpty(settingsPage.ContentTypeContainer)
                 && !ContentReference.IsNullOrEmpty(settingsPage.TagPagesReportContainer))
            {
                var tagPages = ContentFactory.GetDescendents(settingsPage.ContentTypeContainer)
                    .Select(x => ContentFactory.Get<PageData>(x, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())))
                    .Where(x => x is TagPage)
                    .Cast<TagPage>().OrderBy(t => t.Name).ToList();

                // Add row for individual tag page
                if (tagPages.Any())
                {
                    foreach (var tagPage in tagPages)
                    {
                        var queryResult = _client.Search<PublicContentPage>(Language.All).Filter(t =>
                                t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                            .Filter(x => x.ContentTypeTag.ID.Match(tagPage.ContentLink.ID)).GetContentResult();

                        var row = new object[]
                        {
                            tagPage.ContentLink.ID,
                            tagPage.Name,
                            queryResult.TotalMatching
                        };

                        exportTable.Rows.Add(row);
                    }
                }

                // Last row for pages without any tag
                var nonTaggedPagesResult = _client.Search<PublicContentPage>(Language.All)
                    .Filter(t => t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                    .Filter(t => !t.ContentTypeTag.Exists() | t.ContentTypeTag.ID.Match(0)).GetContentResult();

                var lastRow = new object[]
                {
                    string.Empty,
                    "No. of pages that have no content type tag",
                    nonTaggedPagesResult.TotalMatching
                };

                // Add empty row
                exportTable.Rows.Add();

                // Add last row
                exportTable.Rows.Add(lastRow);
            }

            return exportTable;
        }

        private DataTable GenerateContributorTagReport(StartPage startPage, SiteSettingsPage settingsPage)
        {
            // Prepare Data table for csv export
            var exportTable = new DataTable("Contributor");

            // Prepare Column
            exportTable.Columns.Add("ID");
            exportTable.Columns.Add("Contributor");
            exportTable.Columns.Add("No. of occurrences");

            if (settingsPage != null
                 && !ContentReference.IsNullOrEmpty(settingsPage.ContributorTagContainer)
                 && !ContentReference.IsNullOrEmpty(settingsPage.TagPagesReportContainer))
            {
                var contributorPages = ContentFactory.GetDescendents(settingsPage.ContributorTagContainer)
                    .Select(x => ContentFactory.Get<PageData>(x, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())))
                    .Where(x => x is ContributorPage)
                    .Cast<ContributorPage>().OrderBy(t => t.Name).ToList();

                // Add row for individual contributor page
                if (contributorPages.Any())
                {
                    foreach (var contributor in contributorPages)
                    {
                        var queryResult = _client.Search<BlogPostPage>(Language.All).Filter(t =>
                                t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                            .Filter(x => x.ContributorTags.MatchContained(m => m.ID, contributor.ContentLink.ID)).GetContentResult();

                        var row = new object[]
                        {
                            contributor.ContentLink.ID,
                            contributor.Name,
                            queryResult.TotalMatching
                        };

                        exportTable.Rows.Add(row);
                    }
                }

                // Last row for blog post pages without any contributor tag
                var nonTaggedPagesResult = _client.Search<BlogPostPage>(Language.All)
                    .Filter(t => t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                    .Filter(t => !t.ContributorTags.Exists() | t.ContributorTags.Count(0)).GetContentResult();

                var lastRow = new object[]
                {
                    string.Empty,
                    "No. of blog post pages that have no contributor tag",
                    nonTaggedPagesResult.TotalMatching
                };

                // Add empty row
                exportTable.Rows.Add();

                // Add last row
                exportTable.Rows.Add(lastRow);
            }

            return exportTable;
        }

        private DataTable GenerateInternalTagReport(StartPage startPage, SiteSettingsPage settingsPage)
        {
            // Prepare Data table for csv export
            var exportTable = new DataTable("Internal tags");

            // Prepare Column
            exportTable.Columns.Add("ID");
            exportTable.Columns.Add("Internal tag");
            exportTable.Columns.Add("No. of occurrences");

            if (settingsPage != null
                 && !ContentReference.IsNullOrEmpty(settingsPage.InternalTagContainer)
                 && !ContentReference.IsNullOrEmpty(settingsPage.TagPagesReportContainer))
            {
                var tagPages = ContentFactory.GetDescendents(settingsPage.InternalTagContainer)
                    .Select(x => ContentFactory.Get<PageData>(x, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())))
                    .Where(x => x is TagPage)
                    .Cast<TagPage>().OrderBy(t => t.Name).ToList();

                // Add row for individual tag page
                if (tagPages.Any())
                {
                    foreach (var tagPage in tagPages)
                    {
                        var queryResult = _client.Search<PublicContentPage>(Language.All).Filter(t =>
                                t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                            .Filter(x => x.InternalTags.MatchContained(m => m.ID, tagPage.ContentLink.ID)).GetContentResult();

                        var row = new object[]
                        {
                            tagPage.ContentLink.ID,
                            tagPage.Name,
                            queryResult.TotalMatching
                        };

                        exportTable.Rows.Add(row);
                    }
                }

                // Last row for pages without any tag
                var nonTaggedPagesResult = _client.Search<PublicContentPage>(Language.All)
                    .Filter(t => t.Ancestors().Match(startPage.ContentLink.ID.ToString()))
                    .Filter(t => !t.InternalTags.Exists() | t.InternalTags.Count(0)).GetContentResult();

                var lastRow = new object[]
                {
                    string.Empty,
                    "No. of pages that have no internal tag",
                    nonTaggedPagesResult.TotalMatching
                };

                // Add empty row
                exportTable.Rows.Add();

                // Add last row
                exportTable.Rows.Add(lastRow);
            }

            return exportTable;
        }

        /// <summary>
        /// Build filter to query page tagged with a specific market
        /// </summary>
        private FilterBuilder<T> BuildMarketTagFilter<T>(MarketTagPage marketTagPage) where T : PublicContentPage
        {
            var filter = _client.BuildFilter<T>();
            if (marketTagPage == null)
            {
                return filter;
            }

            // Find the parent market e.g. Africa, Asia...
            if (ContentFactory.TryGet(marketTagPage.ParentLink, out MarketTagPage parentMarket))
            {
                filter = filter.Or(t => t.MarketVisible.MatchContained(i => i.ID, parentMarket.ContentLink.ID));
            }

            filter = filter.Or(t => t.MarketVisible.MatchContained(i => i.ID, marketTagPage.ContentLink.ID));

            return filter;
        }
    }
}