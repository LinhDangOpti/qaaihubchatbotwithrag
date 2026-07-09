using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Shell;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.ChangingIndexValue.Helpers;
using Ericsson.Website.Plugins.ChangingIndexValue.ViewModels;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting.Internal;
using Newtonsoft.Json;

namespace Ericsson.Website.Plugins.ChangingIndexValue
{
    /// <summary>
    /// The controller class for change index value admin tool
    /// </summary>
    /// <seealso cref="Controller" />
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]")]
    public class ChangingIndexValueController : Controller
    {
        private const string TextFileExtension = "txt";
        private readonly IContentRepository _contentRepository;
        private readonly IChangePageIndexHelpers _helpers;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChangingIndexValueController(IChangePageIndexHelpers helpers, IContentRepository contentRepository, IHttpContextAccessor httpContextAccessor)
        {
            _helpers = helpers;
            _contentRepository = contentRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [Route("[action]")]
        public ActionResult Index()
        {
            var viewModel = new IndexViewModel
            {
                SearchEngineSelectList = _helpers.GetSearchEngineSelectList()
            };

            return View("~/Plugins/ChangingIndexValue/Views/Index.cshtml", viewModel);
        }

        [HttpPost]
        [Route("[action]")]
        public JsonResult ChangeIndex(string parentId, string searchEngineVisible, bool applyOnlyChild)
        {
            var startPage = ContentReference.StartPage;
            var siteSettingsPage = _contentRepository.GetChildren<SiteSettingsPage>(startPage).FirstOrDefault();

            if (siteSettingsPage == null)
                return Json(new
                {
                    message = LocalizationService.Current.GetString("/plugins/changingindexvalue/nosettingpage")
                });

            var settingsAvailable = _helpers.VerifySettings(siteSettingsPage);
            if (!settingsAvailable)
                return Json(new
                {
                    message = LocalizationService.Current.GetString("/plugins/changingindexvalue/invalidfolder")
                });

            var containerReference = siteSettingsPage.ChangeIndexValueContainer;
            var fileName = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + $".{TextFileExtension}";
            var listLanguagePage = _helpers.GetAllLanguagePages(parentId, applyOnlyChild);
            var userName = _httpContextAccessor.HttpContext.User.Identity.Name;

            BackgroundJob.Enqueue(() =>
                _helpers.StartProcessing(userName, parentId, containerReference, fileName, searchEngineVisible, listLanguagePage, applyOnlyChild, CancellationToken.None));

            _contentRepository.TryGet(siteSettingsPage.ChangeIndexValueContainer, out ContentFolder contentFolder);

            return Json(new
            {
                message = string.Format(
                    LocalizationService.Current.GetString("/plugins/changingindexvalue/message"), fileName, contentFolder.Name)
            });
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<JsonResult> GetPages(string rootId, bool? applyOnlyChild)
        {
            string draw = Request.Form["draw"].ToString();
            var currentPage = Convert.ToInt32(Request.Form["start"].ToString());
            var currentPageSize = Convert.ToInt32(Request.Form["length"].ToString());
            var checkOnlyChild = applyOnlyChild is true;
            var listPage = new List<ChangingIndexValuePageModel>();
            var totalRecords = 0;

            if (!string.IsNullOrEmpty(rootId))
            {
                var publicContentPages = _helpers.GetPageByRootId(rootId, checkOnlyChild, currentPage, currentPageSize, out totalRecords);

                if (publicContentPages.Any())
                {
                    foreach (var page in publicContentPages)
                    {
                        listPage.Add(new ChangingIndexValuePageModel
                        {
                            Id = page.ContentLink.ID.ToString(),
                            Name = page.Name,
                            Language = page.Language.Name,
                            SearchEngineVisibility = page.SearchEngineVisibility,
                            ChangedBy = page.ChangedBy,
                            ChangedDate = page.Changed.ToString("yyyy-MM-dd hh:mm:ss")
                        });
                    }
                }
            }

            var result = Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                data = listPage
            });

            return result;
        }
    }
}