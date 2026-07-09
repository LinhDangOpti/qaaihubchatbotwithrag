#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPiServer.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.ContentLogger;
using Ericsson.Website.Plugins.BulkTagging.Models;
using Ericsson.Website.Plugins.BulkTagging.Controllers;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Ericsson.Website.Plugins.BulkTagging.Services;

/// <summary>
/// Parses the bulk-tagging Excel file, resolves tag names to CMS content IDs,
/// and stores the resulting job data as a JSON media asset for the scheduled job.
/// </summary>
public class BulkTaggingParserService : IBulkTaggingParserService
{
    private const int MaxRowCount = 500;

    // Expected Excel column headers (must match the template).
    private const string ColUrl = "Page URL";
    private const string ColMarket = "Visible to market";
    private const string ColContentType = "Content type";
    private const string ColCategory = "Category";
    private const string ColInternalTag = "Internal tag";
    private const string ColActionSuffix = "action";

    private readonly IContentLogService _contentLogService;

    public BulkTaggingParserService(
        IContentLogService contentLogService)
    {
        _contentLogService = contentLogService;
    }

    public async Task<BulkTaggingParseResult> ProcessAsync(IFormFile file)
    {
        // 1. Parse the Excel file.
        DataTable dataTable;
        try
        {
            await using var stream = file.OpenReadStream();
            dataTable = ExcelHelper.ImportExcelToDataTable(stream);
        }
        catch (Exception)
        {
            return Failure("The uploaded file could not be read. Please ensure it is a valid .xlsx file.");
        }

        // 2. Enforce row limit.
        if (dataTable.Rows.Count > MaxRowCount)
        {
            return Failure(
                $"The file contains {dataTable.Rows.Count} rows which exceeds the maximum of {MaxRowCount}. " +
                "Please split the file into smaller batches.");
        }

        // 3. Parse each data row.
        var rows = new List<BulkTaggingRowDto>();
        var skippedCount = 0;

        foreach (DataRow dataRow in dataTable.Rows)
        {
            var url = GetCellString(dataRow, ColUrl);
            if (string.IsNullOrWhiteSpace(url))
            {
                skippedCount++;
                continue;
            }

            rows.Add(new BulkTaggingRowDto
            {
                Url = url.Trim(),
                MarketTagNames = ResolvedTagNames(GetCellString(dataRow, ColMarket)),
                MarketTagAction = GetAction(dataRow, ColMarket),
                    
                ContentTypeTagName = GetCellString(dataRow, ColContentType),
                ContentTypeTagAction = GetAction(dataRow, ColContentType),
                    
                CategoryTagNames = ResolvedTagNames(GetCellString(dataRow, ColCategory)),
                CategoryTagAction = GetAction(dataRow, ColCategory),
                    
                InternalTagNames = ResolvedTagNames(GetCellString(dataRow, ColInternalTag)),
                InternalTagAction = GetAction(dataRow, ColInternalTag),
            });
        }

        // 4. Validate maximum 3 category tags per row (only for Add or Replace actions).
        var rowsExceedingCategoryLimit = rows
            .Where(r => r.CategoryTagAction is BulkTaggingAction.Add or BulkTaggingAction.Replace
                        && r.CategoryTagNames.Count > 3)
            .Select(r => r.Url)
            .ToList();

        if (rowsExceedingCategoryLimit.Count > 0)
        {
            return Failure(
                $"{rowsExceedingCategoryLimit.Count} row(s) exceed the maximum of 3 category tags. " +
                "Please reduce the number of category tags and upload the file again.<br />" +
                "Affected URLs:<br />" + string.Join("<br />", rowsExceedingCategoryLimit));
        }

        // 5. Detect duplicate URLs and reject the upload so the admin can fix the file.
        var duplicateUrls = rows
            .GroupBy(r => r.Url, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateUrls.Count > 0)
        {
            return Failure(
                $"The file contains {duplicateUrls.Count} duplicate URL(s). " +
                "Please remove the duplicate rows and upload the file again.<br />" +
                "Duplicates:<br />" + string.Join("<br />", duplicateUrls));
        }

        // 6. Store parsed data as JSON in the CMS media folder used by the scheduled job.
        var jobData = new BulkTaggingJobData
        {
            Rows = rows,
            TotalRows = rows.Count,
            SkippedCount = skippedCount,
            CreatedAt = DateTime.UtcNow,
        };

        try
        {
            var jobFolder = ContentReference.GlobalBlockFolder
                .GetOrCreateChildNode<ContentAssetFolder>(Shared.Constants.ScheduledJobsStorageFolderName)
                .ContentLink
                .GetOrCreateChildNode<ContentAssetFolder>(BulkTaggingController.ScheduledJobStorageFolderName);

            await _contentLogService.WriteContentLog(
                jobFolder.ContentLink,
                BulkTaggingController.JobDataFileName,
                new StringBuilder(JsonConvert.SerializeObject(jobData)));
        }
        catch (Exception)
        {
            return Failure("The file was parsed successfully but the data could not be saved. Please try again.");
        }

        return new BulkTaggingParseResult
        {
            IsSuccess = true,
            RowCount = rows.Count,
        };
    }

    private static string? GetCellString(DataRow row, string columnName)
    {
        return row.Table.Columns.Contains(columnName)
            ? row[columnName].ToString()
            : null;
    }

    private static List<string> ResolvedTagNames(string? cellValue)
    {
        if (string.IsNullOrWhiteSpace(cellValue))
            return [];

        return cellValue.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .ToList();
    }

    private static string GetActionColumnName(string columName)
    {
        return $"{columName} {ColActionSuffix}";
    }

    private static BulkTaggingAction? GetAction(DataRow row, string columName)
    {
            
        var actionColumnName = GetActionColumnName(columName);

        var rowValue = row.Table.Columns.Contains(actionColumnName)
            ? row[actionColumnName].ToString()
            : null;

        if(string.IsNullOrEmpty(rowValue))
            return null;
            
        if(Enum.TryParse(rowValue.Trim(), true , out BulkTaggingAction action))
            return action;

        return null;
    }
        
    private static BulkTaggingParseResult Failure(string message) =>
        new() { IsSuccess = false, ErrorMessage = message };
}