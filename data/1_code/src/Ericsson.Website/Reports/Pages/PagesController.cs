using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Editor;
using EPiServer.Web;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Report;
using Ericsson.Website.Reports.Pages.ViewModels;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EPiServer;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace Ericsson.Website.Reports.Pages
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
    [Route("[controller]")]
    public class PagesController : Controller
    {
        private readonly ILanguageBranchRepository _languageBranchRepository;
        private readonly AntiforgeryOptions _antiforgeryOptions;
        private readonly IReportQueryService _reportQueryService;
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _logger;
        private readonly IContentLoader _contentLoader;
        
        public PagesController(ILanguageBranchRepository languageBranchRepository,
            IOptions<AntiforgeryOptions> antiforgeryOptions, 
            IReportQueryService reportQueryService, 
            IContentRepository contentRepository,
            IWebsiteLogger logger, 
            IContentLoader contentLoader)
        {
            _languageBranchRepository = languageBranchRepository;
            _reportQueryService = reportQueryService;
            _contentRepository = contentRepository;
            _antiforgeryOptions = antiforgeryOptions.Value;
            _logger = logger;
            _contentLoader = contentLoader;
        }

        [Route("[action]")]
        public IActionResult PublishedPageReport()
        {
            var model = CreateModel();
            model.ReportType = 0;
            return View("~/Reports/Pages/Views/Index.cshtml", model);
        }

        [Route("[action]")]
        public IActionResult ChangedPageReport()
        {
            var model = CreateModel();
            model.ReportType = 1;
            return View("~/Reports/Pages/Views/Index.cshtml", model);
        }

        [HttpGet]
        [Route("[action]")]
        public JsonResult GetPages(PagesReportQueryModel query)
        {
            var startRowIndex = query.PageSize * (query.PageNumber - 1);
            
            var pages = GetPagesData(query, startRowIndex, out var totalCount);

            var responseModel = new PagesReportResponseModel
            {
                PageNumber = query.PageNumber,
                Total = totalCount,
                PageSize = query.PageSize,
                Success = true,
                Data = new List<PageModel>()
            };

            if (!pages.Any()) return Json(responseModel);
            
            foreach (var page in pages)
            {
                var pageModel = new PageModel
                {
                    PageId = page.ContentLink.ID,
                    PageName = page.PageName,
                    PageLink = PageEditing.GetEditUrl(page.ContentLink),
                    SourceUrl = GetSourceUrl(page),
                    PublicationDate = page.StartPublish.HasValue
                        ? page.StartPublish.Value.ToShortDateString()
                        : string.Empty,
                    PublicationStopped = page.StopPublish.HasValue
                        ? page.StopPublish.Value.ToShortDateString()
                        : string.Empty,
                    LastChanged = page.Saved.ToShortDateString(),
                    ChangedBy = page.ChangedBy,
                    Language = page.Language.Name,
                    PageType = page.PageTypeName,
                    RedirectedUrl = GetRedirectedUrl(page),
                };

                if (page is PublicContentPage pcp)
                {
                    pageModel.ContentOwnerEmail = pcp.ContentOwnerEmail;
                    pageModel.ContentType = pcp.ContentTypeTag != null
                        ? _contentRepository.Get<TagPage>(pcp.ContentTypeTag).Name
                        : string.Empty;
                    pageModel.Category = pcp.GetContentTags();
                    pageModel.MarketTag = pcp.GetMarkets();
                    pageModel.InternalTag = pcp.GetInternalTags();
                    pageModel.SearchEngineVisibility = pcp.SearchEngineVisibility;
                }
                
                responseModel.Data.Add(pageModel);
            }

            return Json(responseModel);
        }

        [HttpGet]
        [Route("[action]")]
        public FileResult ExportPages(PagesReportQueryModel query)
        {
            // Generate current protocol & host
            var linkPrefix = Request.GetAuthorityPart();

            // Get pages data
            var reportType = query.ReportType == 0 ? ContentReportQueryType.Published : ContentReportQueryType.Changed;
           
            //set to 0 because we want to get all data
            query.PageSize = 0;
            
            var pages = GetPagesData(query, 0, out _)
                .ToList();

            // Prepare Data table for csv export
            var exportTable = new DataTable();

            switch (query.ReportType)
            {
                // Prepare Column
                case 1:
                    exportTable.Columns.Add("Page Name");
                    exportTable.Columns.Add("Edit URL");
                    exportTable.Columns.Add("Source URL");
                    exportTable.Columns.Add("Last Changed");
                    exportTable.Columns.Add("Changed By");
                    exportTable.Columns.Add("Language");
                    exportTable.Columns.Add("Page Type");
                    break;
                case 0:
                    exportTable.Columns.Add("Edit url");
                    exportTable.Columns.Add("Source url");
                    exportTable.Columns.Add("Content owner email");
                    exportTable.Columns.Add("Publication date");
                    exportTable.Columns.Add("Last changed");
                    exportTable.Columns.Add("Changed by");
                    exportTable.Columns.Add("Language");
                    exportTable.Columns.Add("Content type");
                    exportTable.Columns.Add("Category");
                    exportTable.Columns.Add("Market tag");
                    exportTable.Columns.Add("Internal tag");
                    exportTable.Columns.Add("Search engine visibility");
                    exportTable.Columns.Add("Redirected to URL");
                    break;
            }

            // Prepare data rows
            if (pages != null)
            {
                // Filter out dummy page.
                var pageCollection = pages.Where(t => t.Language != null).ToList();
                foreach (var page in pageCollection)
                {
                    try
                    {
                        var row = query.ReportType == 0 ? new object[]
                        {
                            !string.IsNullOrWhiteSpace(linkPrefix) ? $"{linkPrefix}{UIPathResolver.Instance.CombineWithUI(PageEditing.GetEditUrl(page.ContentLink))}"
                                : UIPathResolver.Instance.CombineWithUI(PageEditing.GetEditUrl(page.ContentLink)),
                            GetSourceUrl(page),
                            page is PublicContentPage pcp ? pcp.ContentOwnerEmail : string.Empty,
                            page.StartPublish?.ToString("d"),
                            page.Saved.ToString("d"),
                            page.ChangedBy,
                            page.Language.Name,
                            page is PublicContentPage pcp1 ? pcp1.ContentTypeTag != null ? _contentRepository.Get<TagPage>(pcp1.ContentTypeTag).Name : string.Empty : string.Empty,
                            page is PublicContentPage pcp2 ? pcp2.GetContentTags() : string.Empty,
                            page is PublicContentPage pcp3 ? pcp3.GetMarkets() : string.Empty,
                            page is PublicContentPage pcp4 ? pcp4.GetInternalTags() : string.Empty,
                            page is PublicContentPage pcp5 ? pcp5.SearchEngineVisibility : string.Empty,
                            GetRedirectedUrl(page),
                        } : new object[]
                        {
                            page.Name,
                            !string.IsNullOrWhiteSpace(linkPrefix) ? $"{linkPrefix}{UIPathResolver.Instance.CombineWithUI(PageEditing.GetEditUrl(page.ContentLink))}"
                                : UIPathResolver.Instance.CombineWithUI(PageEditing.GetEditUrl(page.ContentLink)),
                            page.GetFriendlyUrl().ToExternalUrl(),
                            page.Saved.ToString("d"),
                            page.ChangedBy,
                            page.Language.Name,
                            page.PageTypeName
                        };
                        
                        exportTable.Rows.Add(row);
                    }
                    catch (Exception e)
                    {
                        _logger.Error(e, $"Unable to export page {page.ContentLink.ID} to published page report");
                    }
                }
            }

            var csvString = CsvHelper.ConvertDataTableToCsvString(exportTable);
            var bytes = new System.Text.UTF8Encoding().GetBytes(csvString);

            return new FileContentResult(bytes, "text/csv"){ FileDownloadName = $"{Enum.GetName(reportType)} Pages.csv"};
        }

        /// <summary>
        /// Get page data based on query string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="startRowIndex"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        private PageDataCollection GetPagesData(PagesReportQueryModel query, int startRowIndex, out int totalCount)
        {
            var reportType = query.ReportType == 0 ? ContentReportQueryType.Published : ContentReportQueryType.Changed;
            var sortExpression = query.ReportType == 0 ? "StartPublish ASC" : "Saved ASC";
            return _reportQueryService.GetPages(reportType, new PageReference(query.StartPage), 
                query.StartDate, query.EndDate, query.LanguageBranch, query.PublishedByMe, sortExpression,
                startRowIndex, query.PageSize, out totalCount);
        }

        private PagesReportViewModel CreateModel()
        {
            var endDate = DateTime.Now.Date.AddDays(1);
            var model = new PagesReportViewModel
            {
                LanguageBranches = _languageBranchRepository.ListEnabled(),
                StartDate = endDate.AddDays(-7).ToString("yyyy-MM-dd HH:mm"),
                EndDate = endDate.ToString("yyyy-MM-dd HH:mm")
            };
            return model;
        }

        private string GetSourceUrl(PageData page)
        {
            if (page.LinkType is not (PageShortcutType.Shortcut or PageShortcutType.External))
                return string.IsNullOrEmpty(page.GetFriendlyUrl())
                    ? PageEditing.GetEditUrl(page.ContentLink)
                    : page.GetFriendlyUrl().ToExternalUrl();
            
            var ancestors = _contentLoader
                .GetAncestors(page.ContentLink)
                .Where(i => i is PageData and (PublicContentPage or PlaceholderPage) and not StartPage);

            var startPagePath = UrlHelpers.GetFriendlyUrl(SiteDefinition.Current.StartPage);
                
            var ancestorPath = string.Join("/", ancestors.Reverse().Select(i => (i as PageData).URLSegment));

            var currentPagePath = $"{startPagePath}/{ancestorPath}/{page.URLSegment}";
                
            var externalUrl = currentPagePath.Replace("//", "/").ToExternalUrl();

            return string.IsNullOrEmpty(externalUrl) ? PageEditing.GetEditUrl(page.ContentLink) : externalUrl.ToExternalUrl();
        }

        private string GetRedirectedUrl(PageData page)
        {
            if (page.LinkType is not (PageShortcutType.Shortcut or PageShortcutType.External))
                return null;
            
            var redirectedUrl = string.Empty;
            
            var shortcutProperty = page.Property["PageShortcutLink"] as PropertyPageReference;
            
            var pageLinkUrl = page.Property["PageLinkURL"] as PropertyUrl;
            
            if (shortcutProperty != null && !ContentReference.IsNullOrEmpty(shortcutProperty.ContentLink))
            {
                redirectedUrl = shortcutProperty.ContentLink.GetFriendlyUrl().ToExternalUrl();
            }
            else if(pageLinkUrl is { Url: not null })
            {
                redirectedUrl = pageLinkUrl.Url.OriginalString;
            }
            
            return string.IsNullOrEmpty(redirectedUrl)
                ? PageEditing.GetEditUrl(page.ContentLink)
                : redirectedUrl;
        }
    }   
}
