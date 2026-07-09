using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EPiServer.DataAbstraction;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Report;
using Ericsson.Website.Reports.AssetPublish.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Reports.AssetPublish;

[Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
[Route("[controller]")]
public class AssetPublishController : Controller
{
    private readonly ILanguageBranchRepository _languageBranchRepository;
    private readonly IQbankAssetService _qbankAssetService;
    private readonly IWebsiteLogger _logger;

    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public AssetPublishController(ILanguageBranchRepository languageBranchRepository,
        IQbankAssetService qbankAssetService, IWebsiteLogger logger)
    {
        _languageBranchRepository = languageBranchRepository;
        _qbankAssetService = qbankAssetService;
        _logger = logger;
    }

    [Route("[action]")]
    public IActionResult Index()
    {
        var model = CreateModel();
        return View("~/Reports/AssetPublish/Views/Index.cshtml", model);
    }

    [HttpGet]
    [Route("[action]")]
    public JsonResult GetQbankMedias(AssetPublishReportQueryModel query)
    {
        string userName = null;
        if (query.PublishedByMe)
        {
            userName = User.Identity?.Name;
        }

        var qbankContentWithReferenceResult = _qbankAssetService.GetQbankMediaWithContentRef(
            query.StartDate, query.EndDate, query.RootPage, userName, query.LanguageBranch, query.PageNumber,
            query.PageSize);

        var responseModel = new AssetPublishResponseModel()
        {
            PageNumber = query.PageNumber,
            Total = qbankContentWithReferenceResult.TotalCount,
            PageSize = query.PageSize,
            Success = true,
            Data = new List<AssetPublishModel>()
        };

        if (!qbankContentWithReferenceResult.QbankContentWithReferences.Any())
        {
            return Json(responseModel);
        }

        responseModel.Data = qbankContentWithReferenceResult.QbankContentWithReferences.Select(media =>
            new AssetPublishModel()
            {
                QbankId = media.QbankId,
                LastChanged = media.LastChanged.ToShortDateString(),
                ChangedBy = media.ChangedBy,
                Language = media.Language,
                SourceUrl = media.SourceUrl,
                QbankUrl = media.QbankUrl,
                TypeName = media.TypeName
            }).ToList();

        return Json(responseModel);
    }

    [HttpGet]
    [Route("[action]")]
    public FileResult ExportQbankMedias(AssetPublishReportQueryModel query)
    {
        // Generate current protocol & host
        var linkPrefix = Request.GetAuthorityPart();
        
        string userName = null;
        if (query.PublishedByMe)
        {
            userName = User.Identity?.Name;
        }

        //set to max value because we want to get all data
        query.PageSize = Int32.MaxValue;

        var qbankContentWithReferenceResult = _qbankAssetService.GetQbankMediaWithContentRef(
            query.StartDate, query.EndDate, query.RootPage, userName, query.LanguageBranch, query.PageNumber,
            query.PageSize).QbankContentWithReferences.ToList();

        // Prepare Data table for csv export
        var exportTable = new DataTable();

        exportTable.Columns.Add("Qbank ID");
        exportTable.Columns.Add("Qbank URL");
        exportTable.Columns.Add("Edit URL");
        exportTable.Columns.Add("Last Changed");
        exportTable.Columns.Add("Changed By");
        exportTable.Columns.Add("Language");
        exportTable.Columns.Add("Content Type");

        // Prepare data rows
        if (qbankContentWithReferenceResult.Any())
        {
            foreach (var qbankResult in qbankContentWithReferenceResult)
            {
                try
                {
                    var row = new object[]
                    {
                        qbankResult.QbankId,
                        !string.IsNullOrWhiteSpace(linkPrefix) ? $"{linkPrefix}{qbankResult.QbankUrl}" : qbankResult.QbankUrl,
                        !string.IsNullOrWhiteSpace(linkPrefix) ? $"{linkPrefix}{qbankResult.SourceUrl}" : qbankResult.SourceUrl,
                        qbankResult.LastChanged.ToShortDateString(),
                        qbankResult.ChangedBy,
                        qbankResult.Language,
                        qbankResult.TypeName
                    };

                    exportTable.Rows.Add(row);
                }
                catch (Exception e)
                {
                    _logger.Error(e,
                        $"Unable to export Qbank media with Id: {qbankResult.QbankId} to Qbank Medias report");
                }
            }
        }

        var csvString = CsvHelper.ConvertDataTableToCsvString(exportTable);
        var bytes = new System.Text.UTF8Encoding().GetBytes(csvString);

        return new FileContentResult(bytes, "text/csv") {FileDownloadName = "QbankMedias.csv"};
    }

    private AssetPublishViewModel CreateModel()
    {
        var endDate = DateTime.Now.Date.AddDays(1);
        var model = new AssetPublishViewModel()
        {
            LanguageBranches = _languageBranchRepository.ListEnabled(),
            StartDate = endDate.AddDays(-7).ToString(DateFormat),
            EndDate = endDate.ToString(DateFormat)
        };
        return model;
    }
}