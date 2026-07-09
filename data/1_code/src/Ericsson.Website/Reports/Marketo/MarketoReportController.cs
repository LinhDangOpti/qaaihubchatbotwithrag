using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using EPiServer.Cms.Shell;
using EPiServer.Core;
using EPiServer.Editor;
using EPiServer.Find;
using EPiServer.Find.Cms;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Website.Reports.Marketo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Reports.Marketo;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
[Route("[controller]")]
public class MarketoReportController : Controller
{
    private readonly IWebsiteCache _cache;
    private readonly IClient _client;

    public MarketoReportController(
        ICachingProviderFactory cachingProviderFactory, 
        IClient client)
    {
        _client = client;
        _cache = cachingProviderFactory.Create(true);
    }

    [Route("[action]")]
    public ActionResult Index()
    {
        return View("~/Reports/Marketo/Views/Index.cshtml");
    }
    
    [Route("[action]")]
    public ActionResult LoadData(PagerModel input)
    {
        // Initialization.
        JsonResult result;

        try
        {
            var findResult = GetMarketoBlockList(input.Start/input.Length + 1, input.Length);
            
            result = Json(new
            {
                draw = input.Draw,
                recordsTotal = findResult.TotalMatching,
                recordsFiltered = findResult.TotalMatching,
                data = ConvertToDto(findResult.Items.ToList())
            });
        }
        catch (Exception e)
        {
            result = Json(new
            {
                draw = Convert.ToInt32(0),
                recordsTotal = 0,
                recordsFiltered = new List(),
                data = new List()
            });
        }

        return result;
    }
    
    [HttpPost]
    [Route("[action]")]
    public ActionResult Search(List<string> ids)
    {
        if (ids is not { Count: > 0 })
            return Json(null);

        //remove empty rows
        ids.RemoveAll(string.IsNullOrEmpty);
	    
        //remove duplicated ids
        ids = ids.Distinct().ToList();
        
        var allBlocks = new List<MarketoBlock>();
        IContentResult<MarketoBlock> result;
        
        var pageNo = 1;
        
        do
        {
            result = GetMarketoBlockList(pageNo, 1000, ids);
            pageNo++;

            if (result is { Items: not null } && result.Items.Any())
            {
                allBlocks.AddRange(result.Items);
            }
        } 
        while (allBlocks.Count < result.TotalMatching && result.Items != null && result.Items.Any());
        
        var notExistingList = ids.Where(i => !allBlocks.Any(j => j.FormId.Equals(i.Trim(), StringComparison.OrdinalIgnoreCase))).ToList();
        var existingList = allBlocks.Where(i => ids.Any(j => i.FormId.Equals(j.Trim(), StringComparison.OrdinalIgnoreCase))).ToList();
		
        return Json(new
        {
            existingList = ConvertToDto(existingList),
            notExistingList,
        });
    }
    
    [Route("[action]")]
    public ActionResult Export()
    {
        var allBlocks = new List<MarketoBlock>();

        IContentResult<MarketoBlock> result;

        var pageNo = 1;
        
        do
        {
            result = GetMarketoBlockList(pageNo, 1000);
            pageNo++;

            if (result is { Items: not null } && result.Items.Any())
            {
                allBlocks.AddRange(result.Items);
            }
        } 
        while (allBlocks.Count < result.TotalMatching && result.Items != null && result.Items.Any());
        
        // Prepare Data table for csv export
        var exportTable = new DataTable();
	    
        // Prepare Column
        exportTable.Columns.Add("Content ID");
        exportTable.Columns.Add("URL");
        exportTable.Columns.Add("Marketo ID");

        if (allBlocks.Count > 0)
        {
            foreach (var block in allBlocks)
            {
                var row = new object[]
                {
                    block.BlockId,
                    GetBlockEditUrl(block),
                    block.FormId
                };
			    
                exportTable.Rows.Add(row);
            }
        }
	    
        var csvString = CsvHelper.ConvertDataTableToCsvString(exportTable);
        var bytes = new System.Text.UTF8Encoding().GetBytes(csvString);
	    
        return new FileContentResult(bytes, "text/csv"){ FileDownloadName = "marketo-id-list.csv"};
    }
    
    private IContentResult<MarketoBlock> GetMarketoBlockList(int pageNo = 0, int pageSize = 10, List<string> searchIds = null)
    {
        var cacheKey = $"All_Video_With_KalturaId_PageNo={pageNo}_PageSize={pageSize}";

        if (searchIds is not null && searchIds.Any())
        {
            cacheKey += "_SearchIds=" + string.Join(",", searchIds.Order().ToList());
        }
        
        if (_cache.Get(cacheKey) is IContentResult<MarketoBlock> cachedResult)
        {
            return cachedResult;
        }

        var query = _client.Search<MarketoBlock>(Language.None);

        if (searchIds is not null && searchIds.Any())
        {
            var filter = _client.BuildFilter<MarketoBlock>();

            foreach (var id in searchIds)
            {
                filter.Or(t => t.FormId.Match(id));
            }
            
            query = query.Filter(f => filter);
        }

        var result = query
            .ExcludeDeleted()
            .FilterOnReadAccess()
            .Skip((pageNo <= 0 ? 0 : pageNo - 1) * pageSize)
            .Take(pageSize)
            .GetContentResult();
        
        _cache.Insert(cacheKey, result, _cache.GetCacheEvictionPolicy());
	    
        return result;
    }

    private List<MarketoBlockDto> ConvertToDto(List<MarketoBlock> marketoBlocks)
    {
        if (marketoBlocks is null || !marketoBlocks.Any())
            return null;
        
        var listDto = new List<MarketoBlockDto>();

        foreach (var block in marketoBlocks)
        {
            listDto.Add(new MarketoBlockDto
            {
                ContentId = block.BlockId,
                ContentEditLink = GetBlockEditUrl(block),
                MarketoFormId = block.FormId,
            });
        }
        
        return listDto;
    }

    private string GetBlockEditUrl(MarketoBlock block)
    {
        var blockReference = new ContentReference(block.BlockId);

        var editUrl = blockReference.GetAbsoluteEditDomain();

        var linkPrefix = editUrl?.Substring(0, editUrl.LastIndexOf("/", StringComparison.Ordinal));

        return $"{linkPrefix}{PageEditing.GetEditUrlForLanguage(blockReference, ((IContent)block).LanguageBranch())}";
    }
}