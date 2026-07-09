#nullable enable
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EPiServer;
using EPiServer.Core;
using EPiServer.Editor;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.EpiQueries;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.PageQueries;
using Ericsson.Website.Reports.ContentMailOwner.Models.Request;
using Ericsson.Website.Reports.ContentMailOwner.Models.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Ericsson.Website.Reports.ContentMailOwner.Services;

[ServiceConfiguration(typeof(IContentMailReportService))]
public class ContentMailReportService : IContentMailReportService
{
    private readonly IMailOwnerReportQueryService _pageQueryService;
    private readonly IHttpContextAccessor _contextAccessor;

    public ContentMailReportService(IMailOwnerReportQueryService pageQueryService, IHttpContextAccessor contextAccessor)
    {
        _pageQueryService = pageQueryService;
        _contextAccessor = contextAccessor;
    }


    private readonly List<HeaderConfig> _headerConfigs = new()
    {
        new("ID", Width:10),
        new("Language", Width: 5),
        new("Name", Width: 50),
        new("Url", Width: 8),
        new("Email", Width: 30),
        new("Changed", Width: 20),
        new("Version Language", Width: 5),
        new("Version Name", Width: 50),
        new("Version Url", Width: 8),
        new("Version Email", Width: 30),
        new("Version Changed", Width : 20),

    };

    public MailOwnerReportResponse GetReports(MailOwnerSearchRequest query)
    {

        var pagesData = SearchPages(query, out var total);

        var itemsResponse = pagesData.Select(_ =>
        {
            var item = CreateReportDetail(_);
            return item;
        });
        var response = new MailOwnerReportResponse
        {
            PageSize = query.PageSize,
            PageNumber = query.PageNumber,
            Total = total,
            Items = itemsResponse
        };

        return response;
    }

    public ICollection<PageData> SearchPages(MailOwnerSearchRequest query, out int total)
    {
        return _pageQueryService.GetPages(new MasterPageQuery()
        {
            PageVersionFilter = PageVersionFilter.HasOutDateVersion,
            PageSize = query.PageSize,
            PageNumber = query.PageNumber,
            StartDate = query.StartDate,
            StopDate = query.StopDate,
            SortDirection = query.SortDirection,
            Root = query.Root,
            SortColumn = (PageQuerySortColumn)query.OrderBy,
            //Enum.TryParse(query.SortColumn, out PageQuerySortColumn sortColumn) ? sortColumn : PageQuerySortColumn.Saved
        }, out total);
    }

    public MemoryStream ExportAll(MailOwnerSearchRequest query)
    {
        // using content scope because this service fetching many items in cms, we should free them after the service excute successfully
        using var contentCacheScope = new ContentCacheScope()
        {
            SlidingExpiration = TimeSpan.FromMinutes(2)
        };
        UInt32Value fromRow = 1;

        query.PageNumber = 1;
        query.PageSize = 100000;
        var masterItemsDetail = new List<MailOwnerReportDetail>();
        // due to page size of database, we need to loop to getting all item in database
        while (true)
        {
            var currentData = SearchPages(query, out var total);
            masterItemsDetail.AddRange(currentData.Select(CreateReportDetail));

            if (query.PageNumber * query.PageSize >= total)
            {
                break;
            }
            query.PageNumber++;
        }

        var memoryStream = new MemoryStream();
        using var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook);
        CreateCommonDocument(spreadsheetDocument, out var sheetData);
        PopulateSheetData(masterItemsDetail, sheetData, ref fromRow);

        spreadsheetDocument.Dispose();
        memoryStream.Seek(0, SeekOrigin.Begin);

        return memoryStream;
    }

    private WorksheetPart CreateCommonDocument(SpreadsheetDocument spreadsheetDocument, out SheetData sheetData)
    {

        // Add a WorkbookPart to the document.
        var addWorkbookPart = spreadsheetDocument.AddWorkbookPart();
        addWorkbookPart.Workbook = new Workbook();

        var stylesheet = new Stylesheet()
        {
            Fills = new Fills(
                new Fill(new PatternFill
                {
                    PatternType = PatternValues.None,
                }))

        };
        var stylePart = addWorkbookPart.AddNewPart<WorkbookStylesPart>();
        stylePart.Stylesheet = stylesheet;

        stylePart.Stylesheet.Save();
        // Add a WorksheetPart to the WorkbookPart.
        var worksheetPart = addWorkbookPart.AddNewPart<WorksheetPart>();
        var worksheet = new Worksheet()
        {
            MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" }
        };
        worksheet.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
        worksheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
        worksheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

        worksheetPart.Worksheet = worksheet;
        // Prepare the columns for the worksheet
        var columns = new Columns();
        for (var i = 0; i < _headerConfigs.Count; i++)
        {
            var headerConfig = _headerConfigs[i];
            var colData = UInt32Value.FromUInt32(uint.Parse((i + 1).ToString()));
            columns.Append(new Column
            {
                CustomWidth = true,
                Width = headerConfig.Width,

                BestFit = true,
                Min = colData,
                Max = colData
            });
        }

        worksheetPart.Worksheet.Append(columns);
        // Add Sheets to the Workbook.
        var sheets = addWorkbookPart.Workbook.AppendChild(new Sheets());

        // Append a new worksheet and associate it with the workbook.
        var sheet = new Sheet()
        {
            Id = spreadsheetDocument.WorkbookPart!.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Content_Mail_Owner_Report"
        };
        sheets.Append(sheet);

        sheetData = new SheetData();
        worksheetPart.Worksheet.Append(sheetData);
        // create header row
        var headerRow = new Row
        {
            RowIndex = 1,
            Height = 20,
            CustomHeight = true,
        };
        sheetData.AppendChild(headerRow);

        // add header row to sheet
        var headers = _headerConfigs.Select(header => CreateCell(header.HeaderName, cellValuesType: CellValues.String))
            .ToList();
        headerRow.Append(headers);

        var mergeCells = new MergeCells();

        if (mergeCells.Any())
        {
            worksheetPart.Worksheet.InsertAfter(mergeCells,
                worksheetPart.Worksheet.Elements<SheetData>().First());
        }

        return worksheetPart;

    }
    private record HeaderConfig(string HeaderName, CellValues Type = CellValues.String, int Width = 30, int Height = 20, string ColumnName = "A");
    private void PopulateSheetData(IEnumerable<MailOwnerReportDetail> masterPages, SheetData sheetData, ref UInt32Value fromRowIndex)
    {
        IEnumerable<Cell> CreateMasterCells(MailOwnerReportDetail pageModel)
        {
            return new List<Cell>
            {
                CreateCell(pageModel.Id, cellValuesType: CellValues.Number),
                CreateCell(pageModel.Language),
                CreatePageNameCell(pageModel),
                CreatePageUrlCell(pageModel),
                CreateCell(pageModel.MailOwner),
                CreateCell(pageModel.LastChangedFullFormat, cellValuesType: CellValues.String)
            };
        }

        foreach (var masterPage in masterPages)
        {
            fromRowIndex++;
            var itemRow = new Row { RowIndex = fromRowIndex };
            sheetData.AppendChild(itemRow);
            var cells = CreateMasterCells(masterPage);
            itemRow.Append(cells);

            var pageVersionCount = masterPage.PagesVersion.Count();
            if (pageVersionCount <= 0)
            {
                continue;
            }

            var firstPageVersion = masterPage.PagesVersion.First();
            AddPageVersionCell(firstPageVersion, itemRow, fromRowIndex);
            // need to merge cell if page version > 1

            var pageVersionRowIndex = fromRowIndex;
            foreach (var pageVer in masterPage.PagesVersion.Skip(1))
            {
                // add page version info to new row then using for merge rows
                pageVersionRowIndex++;
                var newRow = new Row
                {
                    RowIndex = pageVersionRowIndex,

                };
                var versionCells = CreateMasterCells(masterPage);
                newRow.Append(versionCells);

                AddPageVersionCell(pageVer, newRow, pageVersionRowIndex);
                sheetData.AppendChild(newRow);
            }

            fromRowIndex = pageVersionRowIndex;
        }

    }

    private Cell CreateCell(string text, string? column = null, CellValues cellValuesType = CellValues.String)
    {
        var cell = new Cell
        {
            //StyleIndex = 1U,
            DataType = cellValuesType,
            CellValue = new CellValue(text),
        };
        if (!string.IsNullOrWhiteSpace(column))
        {
            cell.CellReference = new StringValue(column);
        }

        return cell;
    }

    private string GetPageNameInfo(MailOwnerReportDetail pageDetail)
    {
        // to escape excel character
        return $@"{pageDetail.PageName.Replace("\"", "\"\"")}";
    }

    // create detail rows
    private Cell CreatePageNameCell(MailOwnerReportDetail pageDetail)
    {
        var nameInfo = GetPageNameInfo(pageDetail);
        return CreateLinkCell(nameInfo,
            $"{_contextAccessor.HttpContext?.Request.Scheme}://{_contextAccessor.HttpContext?.Request.Host}{pageDetail.EditUrl}");
    }

    private Cell CreatePageUrlCell(MailOwnerReportDetail pageDetail)
    {
        var publicLink =
            $"{_contextAccessor.HttpContext?.Request.Scheme}://{_contextAccessor.HttpContext?.Request.Host}{pageDetail.ViewUrl}";
        return CreateLinkCell(publicLink, publicLink);
    }

    private Cell CreateLinkCell(string text, string link)
    {
        return new Cell
        {
            CellValue = new CellValue(text),
            DataType = CellValues.String,
            CellFormula =
                new CellFormula(
                    $"HyperLink(\"{link}\",\"{text}\")")
        };
    }

    private void AddPageVersionCell(MailOwnerReportDetail pageVersion, OpenXmlElement addedRow, UInt32Value rowIndex)
    {
        addedRow.AppendChild(CreateCell(pageVersion.Language, $"G{rowIndex}"));

        var versionCellName = CreatePageNameCell(pageVersion);
        versionCellName.CellReference = new StringValue($"H{rowIndex}");
        addedRow.AppendChild(versionCellName);

        var versionUrlCell = CreatePageUrlCell(pageVersion);
        versionUrlCell.CellReference = new StringValue($"I{rowIndex}");
        addedRow.AppendChild(versionUrlCell);

        addedRow.AppendChild(CreateCell(pageVersion.MailOwner, $"J{rowIndex}"));
        addedRow.AppendChild(CreateCell(pageVersion.LastChangedFullFormat, $"K{rowIndex}", cellValuesType: CellValues.String));
    }

    private bool IsOutDatePageVersion(PageData pageVersion, PageData masterPage)
    {
        return masterPage.Saved > pageVersion.Saved;
    }

    private ICollection<MailOwnerReportDetail> GetPagesVersion(PageData page)
    {
        var results = new List<MailOwnerReportDetail>();

        if (!page.IsMasterLanguageBranch)
        {
            return results;
        }

        foreach (var pageExistingLanguage in page.ExistingLanguages.Where(_ => !_.Equals(page.Language)))
        {
            var pageInLang = page.GetPageLanguage(pageExistingLanguage.Name);
            // only get page version updated before master page changed
            if (!IsOutDatePageVersion(pageInLang, page))
            {
                continue;
            }
            results.Add(CreateReportDetail(pageInLang));
        }

        return results;
    }

    private MailOwnerReportDetail CreateReportDetail(PageData page)
    {
        return new MailOwnerReportDetail
        {
            ContentReference = page.ContentLink,
            Saved = page.Saved,
            MailOwner =
                page is PublicContentPage publicContentPage ? publicContentPage.ContentOwnerEmail : string.Empty,
            PageName = page.Name,
            EditUrl = PageEditing.GetEditUrlForLanguage(page.ContentLink, page.Language.Name),
            ViewUrl = UrlResolver.Current.GetUrl(page),
            Language = page.Language.Name,
            PagesVersion = GetPagesVersion(page)
        };
    }
}