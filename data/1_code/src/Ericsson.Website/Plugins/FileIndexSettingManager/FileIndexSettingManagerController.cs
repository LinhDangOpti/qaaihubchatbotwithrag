using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Website.Plugins.FileIndexSettingManager.Models;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading;

namespace Ericsson.Website.Plugins.FileIndexSettingManager
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]")]
    public class FileIndexSettingManagerController : Controller
    {
        private readonly IFileIndexSettingService _fileIndexSettingService;

        public FileIndexSettingManagerController(IFileIndexSettingService fileIndexSettingService)
        {
            _fileIndexSettingService = fileIndexSettingService;
        }

        [Route("[action]")]
        public IActionResult Index()
        {
            return View("~/Plugins/FileIndexSettingManager/Views/Index.cshtml");
        }

        [HttpGet]
        [Route("[action]")]
        public JsonResult GetAssetInfo(GetAssetInfoRequestModel model)
        {
            var responseModel = new GenericResponseModel<IEnumerable<AssetInfoReadModel>>();
            List<AssetInfoReadModel> assets = _fileIndexSettingService.GetAssetInfo(model);
            if (assets.Count > Global.FileIndexSetting.MaxSearchFileCount)
            {
                assets = new List<AssetInfoReadModel>();
                responseModel.IsSuccess = false;
                responseModel.Message = "TOO_MANY_FILES";
            }

            responseModel.Data = assets;
            return Json(responseModel);
        }

        [HttpPost]
        [Route("[action]")]
        public JsonResult UpdateIndexValue([FromBody] UpdateFileIndexValueRequestModel model)
        {
            if (User.Identity != null) model.UpdatedBy = User.Identity.Name;
            _fileIndexSettingService.UpdateIndexValue(model);
            var responseModel = new GenericResponseModel<object>();
            return Json(responseModel);
        }

        [HttpGet]
        [Route("[action]")]
        public ActionResult DownloadReport(Uri blobId)
        {
            Stream readStream = _fileIndexSettingService.DownloadReport(blobId);
            if (readStream == null)
            {
                return NotFound();
            }

            return File(readStream, @"text/csv");
        }

        [HttpGet]
        [Route("[action]")]
        public ActionResult ExportAll()
        {
            ClaimsIdentity currentIdentity = User.Identity.ToClaimsIdentity();
            BackgroundJob.Enqueue<IFileIndexSettingService>((x) => x.ExportAllIndexableAssetsAsync(CancellationToken.None, new ActionRequesterInfo
            {
                Email = currentIdentity.GetEmail(),
                DisplayName = currentIdentity.GetFullName(),
                RequestFromHost = HttpContext.Request.Host.Value,
            }));

            return Json(new GenericResponseModel<object>());
        }

        [HttpDelete]
        [Route("[action]")]
        public ActionResult CleanUpExportResults()
        {
            _fileIndexSettingService.DeleteAllReports();
            return Json(new GenericResponseModel<object>());
        }

        [HttpPut]
        [Route("[action]")]
        public ActionResult UpdateAllAssetsWithNoIndexSetting()
        {
            ClaimsIdentity currentIdentity = User.Identity.ToClaimsIdentity();
            BackgroundJob.Enqueue<IFileIndexSettingService>((x) => x.UpdateAllAssetsWithEmptyIndexSettingAsync(CancellationToken.None, new ActionRequesterInfo
            {
                Email = currentIdentity.GetEmail(),
                DisplayName = currentIdentity.GetFullName(),
                RequestFromHost = HttpContext.Request.Host.Value,
                Signum = User.Identity.Name,
            }));

            return Json(new GenericResponseModel<object>());
        }
    }
}
