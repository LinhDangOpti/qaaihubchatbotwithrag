using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Plugins.ChangingIndexValue.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ericsson.Website.Plugins.ChangingIndexValue.Helpers
{
    public class ChangePageIndexHelpers : IChangePageIndexHelpers
    {
        public const string TextFileExtension = "txt";
        private readonly IUrlResolver _urlResolver;
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _log;
        private readonly ICdnCacheHelpers _cdnCacheHelpers;

        public ChangePageIndexHelpers(ICdnCacheHelpers cdnCacheHelpers, IUrlResolver urlResolver, IContentRepository contentRepository, IWebsiteLogger log)
        {
            _cdnCacheHelpers = cdnCacheHelpers;
            _urlResolver = urlResolver;
            _contentRepository = contentRepository;
            _log = log;
        }

        public SelectList GetSearchEngineSelectList()
        {
            var selectListItem = new List<SelectListItem>
            {
                new SelectListItem {Text = Global.RobotConfiguration.IndexFollow, Value = Global.RobotConfiguration.IndexFollow },
                new SelectListItem {Text = Global.RobotConfiguration.NoindexNofollow, Value = Global.RobotConfiguration.NoindexNofollow},
                new SelectListItem {Text = Global.RobotConfiguration.IndexNofollow, Value = Global.RobotConfiguration.IndexNofollow},
                new SelectListItem {Text = Global.RobotConfiguration.NoindexFollow, Value = Global.RobotConfiguration.NoindexFollow}
            };

            var selectList = new SelectList(selectListItem, "Value", "Text");
            return selectList;
        }

        public void StartProcessing(string userName, string parentId, ContentReference containerReference, string fileName,
            string searchEngineVisibility, IEnumerable<LanguagePage> listIds, bool applyOnlyChild,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            // Execute the code under Service Account principal so that some event like Akamai cache purge will not fire.
            var userImpersonation = ServiceLocator.Current.GetInstance<IUserImpersonation>();
            var currentPrincipal = userImpersonation.CreatePrincipal(Global.Principals.ServiceAccount);
            Thread.CurrentPrincipal = currentPrincipal;

            var listNotChange = new List<string>();
            var listUpdatedIds = new List<string>();
            var listUpdatedPages = new List<PageData>();
            var listErrorPages = new List<ErrorPage>();
            var executeTime = DateTime.Now.ToString("yyyy-MM-dd:HH-mm-ss");

            var sw = new Stopwatch();
            sw.Start();
            foreach (var item in listIds)
            {
                var contentRef = new ContentReference(int.Parse(item.Id));
                var page = _contentRepository.Get<PublicContentPage>(contentRef, item.Culture);

                var cloned = page.CreateWritableClone() as PublicContentPage;
                if (cloned == null) continue;

                if (cloned.SearchEngineVisibility != searchEngineVisibility)
                {
                    try
                    {
                        cloned.SearchEngineVisibility = searchEngineVisibility;
                        cloned.ChangedBy = userName;
                        cancellationToken.ThrowIfCancellationRequested();
                        _contentRepository.Save(cloned, SaveAction.Patch, AccessLevel.NoAccess);
                        _log.Information(item.Id);
                        listUpdatedIds.Add(cloned.ContentLink.ID.ToString());
                        listUpdatedPages.Add(cloned);
                        Thread.Sleep(1000);
                    }
                    catch (Exception ex)
                    {
                        var errorPage = new ErrorPage
                        {
                            Page = cloned,
                            Exception = ex.Message
                        };

                        listErrorPages.Add(errorPage);
                        _log.Error(ex.Message);
                        Thread.Sleep(10000);
                    }
                }
                else
                {
                    listNotChange.Add(cloned.ContentLink.ID.ToString());
                }
            }

            // Purge cdn cache for all updated pages
            if (listUpdatedPages.Any())
                _cdnCacheHelpers.AddToPurgingQueueAsync(listUpdatedPages, null);

            sw.Stop();

            var waitTime = $"{sw.Elapsed:hh\\:mm\\:ss}";
            UploadFile(userName, parentId, containerReference, fileName, searchEngineVisibility,
                       listUpdatedIds, listErrorPages, listNotChange, waitTime, executeTime, applyOnlyChild);
        }

        public bool VerifySettings(SiteSettingsPage siteSettingsPage)
        {
            ContentFolder sitemapFolder;
            if (siteSettingsPage != null && (ContentReference.IsNullOrEmpty(siteSettingsPage.ChangeIndexValueContainer)
                                             || siteSettingsPage.ChangeIndexValueContainer == ContentReference.EmptyReference
                                             || !_contentRepository.TryGet(siteSettingsPage.SitemapsContainer, out sitemapFolder)))
            {
                return false;
            }
            return true;
        }

        public List<PublicContentPage> GetPageByRootId(string rootId, bool checkApplyOnlyChild, int startRec, int pageSize, out int totalRecords)
        {
            var parentId = int.Parse(rootId);
            var contentReference = new ContentReference(parentId);

            var listCollectPages = new List<PublicContentPage>();
            var contentTypeRepo = ServiceLocator.Current.GetInstance<IContentTypeRepository>();

            if (checkApplyOnlyChild)
            {
                var languageBranchRepo = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();
                var enabledLanguageBranch = languageBranchRepo.ListEnabled();
                foreach (var language in enabledLanguageBranch)
                {
                    var collectPages = _contentRepository.GetChildren<PublicContentPage>(contentReference, new LoaderOptions().Add(LanguageLoaderOption.Specific(language.Culture)))
                        .Where(m => m.ContentTypeID != contentTypeRepo.Load<PlaceholderPage>().ID
                                    && m.ContentTypeID != contentTypeRepo.Load<MarketTagPage>().ID
                                    && m.ContentTypeID != contentTypeRepo.Load<MenuItemPage>().ID
                                    && m.ContentTypeID != contentTypeRepo.Load<MenuSubItemPage>().ID
                                    && m.ContentTypeID != contentTypeRepo.Load<SystemTagPage>().ID)
                        .ToList();

                    listCollectPages.AddRange(collectPages);
                }
            }
            else
            {
                var languageBranchesNodePageAvailable = _contentRepository.GetLanguageBranches<SitePageData>(contentReference)
                    .Where(m => m.ContentTypeID != contentTypeRepo.Load<PlaceholderPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MarketTagPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MenuItemPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MenuSubItemPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<SystemTagPage>().ID).ToList();

                if (languageBranchesNodePageAvailable.Any())
                {
                    var languageBranchesNodePublicContentPage = new List<PublicContentPage>();
                    foreach (var item in languageBranchesNodePageAvailable)
                    {
                        var itemPublicContentPage = item as PublicContentPage;
                        if (itemPublicContentPage != null)
                            languageBranchesNodePublicContentPage.Add(itemPublicContentPage);
                    }

                    if (languageBranchesNodePublicContentPage.Any())
                        listCollectPages.AddRange(languageBranchesNodePublicContentPage);
                }

                var listCollectPagesDes = GetDescendentContentsInLanguages<PublicContentPage>(contentReference)
                      .Where(m => m.ContentTypeID != contentTypeRepo.Load<PlaceholderPage>().ID
                                  && m.ContentTypeID != contentTypeRepo.Load<MarketTagPage>().ID
                                  && m.ContentTypeID != contentTypeRepo.Load<MenuItemPage>().ID
                                  && m.ContentTypeID != contentTypeRepo.Load<MenuSubItemPage>().ID
                                  && m.ContentTypeID != contentTypeRepo.Load<SystemTagPage>().ID)
                      .ToList();

                listCollectPages.AddRange(listCollectPagesDes);
            }

            totalRecords = listCollectPages.Count;
            var listPages = listCollectPages.Skip(startRec).Take(pageSize).ToList();
            return listPages;
        }

        public IEnumerable<LanguagePage> GetAllLanguagePages(string rootId, bool checkApplyOnlyChild)
        {
            var parentId = int.Parse(rootId);
            var contentReference = new ContentReference(parentId);
            var listCollectPageIds = new List<LanguagePage>();
            var contentTypeRepo = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            var languageBranchRepo = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();
            var enabledLanguageBranch = languageBranchRepo.ListEnabled();

            if (checkApplyOnlyChild)
            {
                foreach (var language in enabledLanguageBranch)
                {
                    var collectPageIds = _contentRepository.GetChildren<PublicContentPage>(contentReference, new LoaderOptions().Add(LanguageLoaderOption.Specific(language.Culture)))
                           .Where(m => m.ContentTypeID != contentTypeRepo.Load<PlaceholderPage>().ID
                                       && m.ContentTypeID != contentTypeRepo.Load<MarketTagPage>().ID
                                       && m.ContentTypeID != contentTypeRepo.Load<MenuItemPage>().ID
                                       && m.ContentTypeID != contentTypeRepo.Load<MenuSubItemPage>().ID
                                       && m.ContentTypeID != contentTypeRepo.Load<SystemTagPage>().ID)
                           .Select(n => new LanguagePage
                           {
                               Id = n.ContentLink.ID.ToString(),
                               Culture = n.Language
                           }).ToList();

                    listCollectPageIds.AddRange(collectPageIds);
                }
            }
            else
            {
                listCollectPageIds = GetDescendentContentsInLanguages<PublicContentPage>(contentReference)
                    .Where(m => m.ContentTypeID != contentTypeRepo.Load<PlaceholderPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MarketTagPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MenuItemPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MenuSubItemPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<SystemTagPage>().ID)
                    .Select(n => new LanguagePage
                    {
                        Id = n.ContentLink.ID.ToString(),
                        Culture = n.Language
                    }).ToList();


                var languageBranchesNodePageAvailable = _contentRepository
                    .GetLanguageBranches<SitePageData>(contentReference)
                    .Where(m => m.ContentTypeID != contentTypeRepo.Load<PlaceholderPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MarketTagPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MenuItemPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<MenuSubItemPage>().ID
                                && m.ContentTypeID != contentTypeRepo.Load<SystemTagPage>().ID);

                if (!languageBranchesNodePageAvailable.Any()) return listCollectPageIds;

                var languageBranchesNodeLanguagePage = new List<LanguagePage>();
                foreach (var item in languageBranchesNodePageAvailable)
                {
                    var itemPublicContentPage = item as PublicContentPage;
                    if (itemPublicContentPage != null)
                    {
                        languageBranchesNodeLanguagePage.Add(new LanguagePage
                        {
                            Id = itemPublicContentPage.ContentLink.ID.ToString(),
                            Culture = itemPublicContentPage.Language
                        });
                    }
                }
                if (languageBranchesNodeLanguagePage.Any())
                    listCollectPageIds.AddRange(languageBranchesNodeLanguagePage);
            }
            return listCollectPageIds;
        }

        /// <summary>
        /// Get descendent contents with it all available language branches from a root
        /// </summary>
        public IEnumerable<T> GetDescendentContentsInLanguages<T>(ContentReference rootLink, Func<T, bool> filter = null) where T : IContentData
        {
            var descendLinks = _contentRepository.GetDescendents(rootLink);
            T testContent;
            foreach (var lnk in descendLinks)
            {
                // load to check the content first
                if (_contentRepository.TryGet(lnk, out testContent))
                {
                    var contentBranches = _contentRepository.GetLanguageBranches<T>(lnk);
                    foreach (var content in contentBranches)
                    {
                        if (filter == null || filter.Invoke(content))
                            yield return content;
                    }
                }
            }
        }

        private void UploadFile(string userName, string parentId, ContentReference contentLink, string fileName, string searchEngineVisibility,
                                List<string> updatedIds, List<ErrorPage> errorPages, List<string> notChangedIds,
                                string waitTime, string executeTime, bool applyOnlyChild)
        {
            try
            {
                var blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();

                //Get a new empty file data
                var file = _contentRepository.GetDefault<GenericMedia>(contentLink);
                file.Name = fileName;

                //Create a blob in the binary container
                var blob = blobFactory.CreateBlob(file.BinaryDataContainer, $".{TextFileExtension}");
                using (var s = blob.OpenWrite())
                {
                    var idParent = int.Parse(parentId);
                    var contentRef = new ContentReference(idParent);
                    var parentLink = _urlResolver.GetUrl(contentRef);
                    var pageName = _contentRepository.Get<SitePageData>(contentRef).Name;
                    var totalPages = updatedIds.Count + errorPages.Count + notChangedIds.Count;
                    var applyOnlyChildText = applyOnlyChild ? "Yes" : "No";
                    var w = new StreamWriter(s);
                    w.WriteLine("ParentId: " + parentId + ", Page name: " + pageName + ", Link: " + parentLink + "\n");
                    w.WriteLine("Run by: " + userName + "\n");
                    w.WriteLine("Apply only child pages: " + applyOnlyChildText + "\n");
                    w.WriteLine("Execute time: " + executeTime + "\n");
                    w.WriteLine("Wait time: " + waitTime + "\n");
                    w.WriteLine("Search engine visibility: " + searchEngineVisibility + "\n");
                    w.WriteLine("Total pages: " + totalPages + "\n");
                    w.WriteLine("Total pages changed: " + updatedIds.Count + "\n");
                    w.WriteLine("Total pages failed: " + errorPages.Count + "\n");
                    w.WriteLine("Total pages not changed: " + notChangedIds.Count + "\n");

                    if (errorPages.Any())
                    {
                        w.WriteLine("List error pages below:\n");
                        foreach (var item in errorPages)
                        {
                            var link = _urlResolver.GetUrl(item.Page.ContentLink);
                            w.WriteLine(item.Page.ContentLink.ID + ": " + link + ", Exception: " + item.Exception + ", updated: " + item.Page.Changed.ToString("yyyy-MM-dd hh:mm:ss") + "\n");
                        }
                    }

                    if (updatedIds.Any())
                    {
                        w.WriteLine("List pages updated succesfullly below:\n");
                        foreach (var id in updatedIds)
                        {
                            w.WriteLine(id + "\n");
                        }
                    }

                    if (notChangedIds.Any())
                    {
                        w.WriteLine("List pages not changed below:\n");
                        foreach (var id in notChangedIds)
                        {
                            w.WriteLine(id + "\n");
                        }
                    }
                    w.Flush();
                }

                //Assign to file and publish changes
                file.BinaryData = blob;
                _contentRepository.Save(file, SaveAction.Publish, AccessLevel.NoAccess);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Cannot upload text file to container.");
            }
        }
    }
}