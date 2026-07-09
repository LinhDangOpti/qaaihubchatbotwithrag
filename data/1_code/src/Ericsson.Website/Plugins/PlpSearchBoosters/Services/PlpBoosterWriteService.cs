#nullable enable
using EPiServer;
using EPiServer.Web.Routing;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Website.Plugins.PlpSearchBoosters.Services
{
    public class PlpBoosterWriteService
    {
        private readonly IPlpBoosterReadWriteRepository _readWriteRepository;
        private readonly ILogger<PlpBoosterWriteService> _logger;
        private readonly IUrlResolver _urlResolver;

        public PlpBoosterWriteService(
            IPlpBoosterReadWriteRepository readWriteRepository,
            ILogger<PlpBoosterWriteService> logger,
            IUrlResolver urlResolver)
        {
            _readWriteRepository = readWriteRepository;
            _logger = logger;
            _urlResolver = urlResolver;
        }

        public Task<bool> SaveExcelToDbAsync(IFormFile excelFile)
        {
            HashSet<ContentReferenceWithLanguageBranch> contents = new();
            try
            {
                using var stream = excelFile.OpenReadStream();
                stream.Position = 0;
                using var workbook = SpreadsheetDocument.Open(stream, false);
                var wordBookPart = workbook.WorkbookPart;
                var worksheetPart = wordBookPart.WorksheetParts.First();
                var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                var sheetRows = sheetData.Elements<Row>().ToList();
                
                // read Excel file from 2nd row onward
                foreach (var row in sheetRows.Skip(1))
                {
                    var cells = row.Elements<Cell>().ToList();

                    foreach (var t in cells)
                    {
                        var cellValue = t.CellValue;
                        
                        if(cellValue == null)
                            continue;
                        
                        var cellText = ExcelHelper.GetCellValue(workbook, t);
                        
                        if (!cellText.StartsWith("http", StringComparison.InvariantCultureIgnoreCase))
                        {
                            cellText = $"http://{cellText}";
                        }
                        
                        var content = _urlResolver.Route(new UrlBuilder(cellText));
                        if (content is not PublicContentPage publicContentPage)
                        {
                            continue;
                        }
                        
                        contents.Add(new ContentReferenceWithLanguageBranch
                        {
                            ContentId = content.ContentLink.ID,
                            CultureInfo = publicContentPage.Language,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Couldn't convert excel file to List<ContentReferenceWithLanguageBranch>. ex.Message: {Message}", ex.Message);
                return Task.FromResult(false);
            }

            return _readWriteRepository.SaveNewUploadedRecordsAsync(contents);
        }
    }
}