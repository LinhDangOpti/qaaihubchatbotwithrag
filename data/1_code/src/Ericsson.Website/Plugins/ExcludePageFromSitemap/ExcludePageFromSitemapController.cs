using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Framework.Localization;
using EPiServer.Security;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Plugins.ExcludePageFromSitemap.Helpers;
using Ericsson.Website.Plugins.ExcludePageFromSitemap.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.ExcludePageFromSitemap
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]")]
    public class ExcludePageFromSitemapController : Controller
    {
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _log;
        private readonly IExcludePageFromSitemapHelper _helper;
        private readonly IUserImpersonation _userImpersonation;

        public ExcludePageFromSitemapController(IContentRepository contentRepository, IWebsiteLogger log, IUserImpersonation userImpersonation, IExcludePageFromSitemapHelper excludePageFromSitemapHelper)
        {
            _contentRepository = contentRepository;
            _log = log;
            _userImpersonation = userImpersonation;
            _helper = excludePageFromSitemapHelper;
        }

        [Route("[action]")]
        public ActionResult Index()
        {
            return View("~/Plugins/ExcludePageFromSitemap/Views/Index.cshtml");
        }

        [Route("[action]")]
        [HttpPost]
        public JsonResult ExcludeDescendents(string parentId, bool isExcluded)
        {
            var listLanguagePage = _helper.GetAllLanguagePages(parentId);

            var currentUser = HttpContext.User.Identity.Name;

            Hangfire.BackgroundJob.Enqueue(() =>
                Process(int.Parse(parentId), listLanguagePage, currentUser, isExcluded, CancellationToken.None));

            return Json(new
            {
                message = LocalizationService.Current.GetString("/plugins/excludepagefromsitemap/message")
            });
        }


        public void Process(int rootPageId, IEnumerable<LanguagePage> listIds, string updatedBy, bool isExcluded, CancellationToken cancellationToken = default(CancellationToken))
        {
            // Execute the code under Service Account principal so that some event like Akamai cache purge will not fire.
            Thread.CurrentPrincipal = _userImpersonation.CreatePrincipal(Core.Global.Principals.ServiceAccount);

            var listNotChange = new List<string>();
            var listUpdatedIds = new List<string>();
            var listErrorPages = new List<ErrorPage>();
            var excutedTime = DateTime.Now.ToString("dddd, dd MMMM yyyy");

            var stopwatch = new Stopwatch();

            stopwatch.Start();

            foreach (var item in listIds)
            {
                var contentRef = new ContentReference(int.Parse(item.Id));

                var page = _contentRepository.Get<SitePageData>(contentRef, item.Culture);

                var updatedPage = page.CreateWritableClone() as SitePageData;

                if (updatedPage.ExcludeFromSiteMap != isExcluded)
                {
                    try
                    {
                        updatedPage.ExcludeFromSiteMap = isExcluded;
                        updatedPage.ChangedBy = updatedBy;

                        cancellationToken.ThrowIfCancellationRequested();

                        _contentRepository.Save(updatedPage, SaveAction.Patch, AccessLevel.NoAccess);
                        _log.Information(item.Id);
                        listUpdatedIds.Add(updatedPage.ContentLink.ID.ToString());
                        Thread.Sleep(1000);
                    }
                    catch (Exception ex)
                    {
                        var errorPage = new ErrorPage
                        {
                            Page = updatedPage,
                            Exception = ex.Message
                        };

                        listErrorPages.Add(errorPage);
                        _log.Error(ex.Message);
                        Thread.Sleep(10000);
                    }
                }
                else
                {
                    listNotChange.Add(updatedPage.ContentLink.ID.ToString());
                }
            }
            stopwatch.Stop();

            var waitingTime = $"{stopwatch.Elapsed:hh\\:mm\\:ss}";

            _helper.Log(rootPageId, updatedBy, isExcluded, listUpdatedIds, listErrorPages, listNotChange, waitingTime, excutedTime);
        }
    }
}