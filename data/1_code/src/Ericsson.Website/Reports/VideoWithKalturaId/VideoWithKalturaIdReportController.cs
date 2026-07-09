using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AutoMapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Application.Contracts.DatabaseExecutor.KalturaVideo;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Website.Reports.VideoWithKalturaId.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Reports.VideoWithKalturaId;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
[Route("[controller]")]
public class VideoWithKalturaIdReportController : Controller
{
    private readonly IWebsiteCache _cache;
    private readonly IDatabaseExecutorService _databaseExecutorService;
    private readonly IMapper _mapper;
    
    public VideoWithKalturaIdReportController(
	    ICachingProviderFactory cachingProviderFactory, 
	    IDatabaseExecutorService databaseExecutorService, 
	    IMapper mapper)
    {
	    _databaseExecutorService = databaseExecutorService;
	    _mapper = mapper;
	    _cache = cachingProviderFactory.Create(true);
    }

    [Route("[action]")]
    public ActionResult Index()
    {
        return View("~/Reports/VideoWithKalturaId/Views/Index.cshtml");
    }

    [Route("[action]")]
    public ActionResult LoadData()
    {
        // Initialization.
        JsonResult result;

        try
        {
            // Initialization.
            string draw = Request.Form["draw"];
            int startRec = Convert.ToInt32(Request.Form["start"]);
            int pageSize = Convert.ToInt32(Request.Form["length"]);

            var allVideos = GetAll();
            
            result = Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = allVideos.Count,
                recordsFiltered = allVideos.Count,
                data = allVideos.Skip(startRec).Take(pageSize)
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

	    ids.RemoveAll(string.IsNullOrEmpty);
	    
	    var allKalturaIds = GetAll();

	    var notExistingList = ids.Where(i => !allKalturaIds.Any(j => j.KalturaId.Contains(i, StringComparison.OrdinalIgnoreCase))).ToList();
		var existingList = allKalturaIds.Where(i => ids.Any(j => i.KalturaId.Contains(j, StringComparison.OrdinalIgnoreCase))).ToList();
		
	    return Json(new
	    {
		    existingList,
		    notExistingList,
	    });
    }

    [Route("[action]")]
    public ActionResult Export()
    {
	    var result = GetAll();
	    
	    // Prepare Data table for csv export
	    var exportTable = new DataTable();
	    
	    // Prepare Column
	    exportTable.Columns.Add("Content ID");
	    exportTable.Columns.Add("Content Type");
	    exportTable.Columns.Add("Kaltura ID");

	    if (result is not null && result.Count != 0)
	    {
		    foreach (var media in result)
		    {
			    var row = new object[]
			    {
				    media.ContentId,
				    media.ContentTypeName,
				    media.KalturaId
			    };
			    
			    exportTable.Rows.Add(row);
		    }
	    }
	    
	    var csvString = CsvHelper.ConvertDataTableToCsvString(exportTable);
	    var bytes = new System.Text.UTF8Encoding().GetBytes(csvString);
	    
	    return new FileContentResult(bytes, "text/csv"){ FileDownloadName = "video-with-kaltura-id-list.csv"};
    }

    private List<VideoWithKaltura> GetAll()
    {
	    var cacheKey = "All_Video_With_KalturaId";

	    if (_cache.Get(cacheKey) is List<VideoWithKaltura> result)
	    {
		    return result;
	    }

	    var response = _databaseExecutorService.GetAllKalturaVideos();

	    result = _mapper.Map<List<KalturaVideoDto>, List<VideoWithKaltura>>(response);
	    
		_cache.Insert(cacheKey, result, _cache.GetCacheEvictionPolicy());
	    
	    return result;
    }
}