using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Security;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages.ProductPageComponents;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Website.Plugins.EridocDownloadManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ericsson.Website.Plugins.EridocDownloadManager
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]")]
    public class EridocDownloadManagerController : Controller
    {
        private readonly IEriDocHelper _eriDocHelper;
        private readonly IContentRepository _contentRepository;
        private readonly IEridocDownloadHistoryService _eridocDownloadHistoryService;

        public EridocDownloadManagerController(IEriDocHelper eriDocHelper,
            IEridocDownloadHistoryService eridocDownloadHistoryService,
            IContentRepository contentRepository)
        {
            _eriDocHelper = eriDocHelper;
            _eridocDownloadHistoryService = eridocDownloadHistoryService;
            _contentRepository = contentRepository;
        }

        [Route("[action]")]
        public ActionResult Index()
        {
            return View("~/Plugins/EridocDownloadManager/Views/Index.cshtml");
        }

        /// <summary>
        /// Search download history from database
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        public async Task<JsonResult> Search()
        {
            string search = Request.Form["search[value]"].ToString();
            string draw = Request.Form["draw"].ToString();
            int startRec = Convert.ToInt32(Request.Form["start"].ToString());
            int pageSize = Convert.ToInt32(Request.Form["length"].ToString());

            var searchResult = await _eridocDownloadHistoryService.GetAsync(pageSize, startRec, search);

            var result = Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = searchResult.TotalRecords,
                recordsFiltered = searchResult.FilterRecords,
                data = searchResult.Data
            });

            return result;
        }

        /// <summary>
        /// Fetch eridoc by document no
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("[action]")]
        public async Task<JsonResult> Fetch(List<string> ids)
        {
            var storageFolder = CreateStorageFolder();
            List<DocumentDetailsModel> model = new List<DocumentDetailsModel>();
            List<EriDoc> historyData = new List<EriDoc>();

            if (ids != null && ids.Any())
            {
                foreach (var documentNo in ids)
                {
                    try
                    {
                        var downloadHistory = await _eridocDownloadHistoryService.GetByDocumentNumberAsync(documentNo);

                        var response = await _eriDocHelper.FetchDocument(documentNo, downloadHistory, storageFolder);

                        if (response.Item1 != null)
                        {
                            model.Add(new DocumentDetailsModel
                            {
                                ObjectId = response.Item1.ObjectId,
                                DocumentNo = response.Item1.DocumentNumber,
                                FileName = response.Item1.FileName,
                                FileSize = StringHelpers.SizeSuffix(response.Item1.Size),
                                FriendlyUrl = Regex.Replace(response.Item1.File.GetFriendlyUrl().ToLower(), "^/\\w+/assets/", "/assets/")
                            });

                            historyData.Add(response.Item1);
                        }
                        else
                        {
                            model.Add(new DocumentDetailsModel
                            {
                                DocumentNo = documentNo,
                                Message = response.Item2
                            });
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            LogDownloadHistory(historyData);

            return Json(model);
        }

        /// <summary>
        /// Get all documents in download folder
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        public async Task<JsonResult> GetDownloadedDocuments()
        {

            var storageFolder = CreateStorageFolder();

            var existingFiles = _contentRepository.GetChildren<MediaData>(storageFolder);

            List<string> fileNameList = new List<string>();

            var downloadedDocuments = new List<EridocDownloadHistory>();

            if (existingFiles.Any())
            {
                foreach (var file in existingFiles)
                {
                    fileNameList.Add(file.Name);
                }

                var logs = await _eridocDownloadHistoryService.GetByFileNamesAsync(fileNameList);

                foreach (var file in existingFiles)
                {
                    var latestVersion = logs.Where(i => i.FileName.Equals(file.Name))
                        .OrderByDescending(i => i.CreatedAtUtc)
                        .FirstOrDefault();

                    if (latestVersion != null)
                    {
                        downloadedDocuments.Add(latestVersion);
                    }
                    else
                    {
                        downloadedDocuments.Add(new EridocDownloadHistory
                        {
                            FileName = file.Name
                        });
                    }
                }
            }

            return Json(downloadedDocuments);
        }

        #region Private Methods

        private ContentReference CreateStorageFolder()
        {
            ContentReference storageFolder;

            var allGlobalAssetFolders = _contentRepository.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder);

            //create new folder named Eridoc
            var eriDocAssetFolder = allGlobalAssetFolders.FirstOrDefault(c => c.Name.Equals("EriDoc", StringComparison.InvariantCultureIgnoreCase));

            if (eriDocAssetFolder == null)
            {
                eriDocAssetFolder = _contentRepository.GetDefault<ContentFolder>(ContentReference.GlobalBlockFolder);
                eriDocAssetFolder.Name = "EriDoc";

                _contentRepository.Save(eriDocAssetFolder, SaveAction.Publish, AccessLevel.NoAccess);
            }

            //create a new child folder under Eridoc named 
            var childFolders = _contentRepository.GetChildren<ContentFolder>(eriDocAssetFolder.ContentLink);

            var documentFolder = childFolders.FirstOrDefault(c => c.Name.Equals("Documents", StringComparison.InvariantCultureIgnoreCase));

            if (documentFolder == null)
            {
                documentFolder = _contentRepository.GetDefault<ContentFolder>(eriDocAssetFolder.ContentLink);
                documentFolder.Name = "Documents";

                storageFolder = _contentRepository.Save(documentFolder, SaveAction.Publish, AccessLevel.NoAccess);
            }
            else
            {
                storageFolder = documentFolder.ContentLink;
            }

            return storageFolder;
        }

        private void LogDownloadHistory(IEnumerable<EriDoc> eridocs)
        {
            if (eridocs == null || !eridocs.Any())
                return;

            List<EridocDownloadHistory> data = new List<EridocDownloadHistory>();

            foreach (var doc in eridocs)
            {
                data.Add(new EridocDownloadHistory
                {
                    ObjectId = doc.ObjectId,
                    DocumentNo = doc.DocumentNumber,
                    Title = doc.Title,
                    ApprovedDate = doc.ApprovedDate,
                    PreparedDate = doc.PreparedDate,
                    Revision = doc.Revision,
                    Url = Regex.Replace(doc.File.GetFriendlyUrl(), "^/\\w+/assets/", "/assets/"),
                    DownloadedBy = HttpContext.User.Identity.Name,
                    FileName = doc.FileName
                });
            }

            _eridocDownloadHistoryService.Add(data);
        }

        #endregion
    }
}