using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Plugins.IncludeFeedbackToPage.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Ericsson.Website.Plugins.IncludeFeedbackToPage.Helpers
{
    public class IncludeFeedbackToPageHelper : IIncludeFeedbackToPageHelper
    {
        private readonly IUrlResolver _urlResolver;
        private readonly IContentRepository _contentRepository;
        private readonly IWebsiteLogger _log;
        private readonly IBlobFactory _blobFactory;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly string _logFolderName = "Logs";
        private readonly string _logFileName = "include_feedback_to_page_logs";
        public IncludeFeedbackToPageHelper(IUrlResolver urlResolver,
                                           IContentRepository contentRepository,
                                           IWebsiteLogger log,
                                           IBlobFactory blobFactory,
                                           IContentTypeRepository contentTypeRepository)
        {
            _urlResolver = urlResolver;
            _contentRepository = contentRepository;
            _log = log;
            _blobFactory = blobFactory;
            _contentTypeRepository = contentTypeRepository;
        }
        public IEnumerable<LanguagePage> GetAllLanguagePages(string rootId)
        {
            var parentId = int.Parse(rootId);
            var contentReference = new ContentReference(parentId);
            var listCollectPageIds = new List<LanguagePage>();
            listCollectPageIds = GetDescendentContentsInLanguages<SitePageData>(contentReference)
                .Where(m => m.ContentTypeID != _contentTypeRepository.Load<MarketTagPage>().ID
                             && m.ContentTypeID != _contentTypeRepository.Load<MenuItemPage>().ID
                             && m.ContentTypeID != _contentTypeRepository.Load<MenuSubItemPage>().ID
                             && m.ContentTypeID != _contentTypeRepository.Load<SystemTagPage>().ID)
                .Select(n => new LanguagePage
                {
                    Id = n.ContentLink.ID.ToString(),
                    Culture = n.Language
                }).ToList();
            var languageBranchesNodePageAvailable = _contentRepository
                .GetLanguageBranches<SitePageData>(contentReference)
                .Where(m =>
                            m.ContentTypeID != _contentTypeRepository.Load<MarketTagPage>().ID
                            && m.ContentTypeID != _contentTypeRepository.Load<MenuItemPage>().ID
                            && m.ContentTypeID != _contentTypeRepository.Load<MenuSubItemPage>().ID
                            && m.ContentTypeID != _contentTypeRepository.Load<SystemTagPage>().ID)
                .ToList();
            if (!languageBranchesNodePageAvailable.Any())
                return listCollectPageIds;
            var languageBranchesNodeLanguagePage = new List<LanguagePage>();
            foreach (var item in languageBranchesNodePageAvailable)
            {
                languageBranchesNodeLanguagePage.Add(new LanguagePage
                {
                    Id = item.ContentLink.ID.ToString(),
                    Culture = item.Language
                });
            }
            if (languageBranchesNodeLanguagePage.Any())
                listCollectPageIds.AddRange(languageBranchesNodeLanguagePage);
            return listCollectPageIds;
        }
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
        public void Log(int rootPageId, string username, bool isExcluded, List<string> updatedIds, List<ErrorPage> errorPages,
            List<string> notChangedIds, string waitingTime, string executeTime)
        {
            try
            {
                //create logs folder
                var logFolder = AssetHelper.CreateFolder(_logFolderName);
                //Get a new empty file data
                var logFile = _contentRepository.GetChildren<GenericMedia>(logFolder.ContentLink)
                .FirstOrDefault(i => i.Name.Equals($"{_logFileName}.txt", StringComparison.InvariantCultureIgnoreCase));
                string oldContent;
                if (logFile != null)
                {
                    var existingBlob = _blobFactory.GetBlob(logFile.BinaryData.ID);
                    using (StreamReader reader = new StreamReader(existingBlob.OpenRead()))
                    {
                        oldContent = reader.ReadToEnd();
                    }
                    _blobFactory.Delete(logFile.BinaryData.ID);
                    logFile = logFile.CreateWritableClone() as GenericMedia;
                }
                else
                {
                    //create file
                    logFile = _contentRepository.GetDefault<GenericMedia>(logFolder.ContentLink);
                    logFile.Name = $"{_logFileName}.txt";
                    oldContent = "";
                }
                //Create a blob in the binary container
                var blob = _blobFactory.CreateBlob(logFile.BinaryDataContainer, ".txt");
                using (var s = blob.OpenWrite())
                {
                    var contentRef = new ContentReference(rootPageId);
                    var parentLink = _urlResolver.GetUrl(contentRef);
                    var pageName = _contentRepository.Get<SitePageData>(contentRef).Name;
                    var totalPages = updatedIds.Count + errorPages.Count + notChangedIds.Count;
                    var writer = new StreamWriter(s);
                    writer.WriteLine(oldContent);
                    writer.WriteLine("Start time: " + executeTime + "\n");
                    writer.WriteLine("Root page: " + rootPageId + ", Page name: " + pageName + ", Link: " + parentLink + "\n");
                    writer.WriteLine("Run by: " + username + "\n");
                    writer.WriteLine("Is included: " + isExcluded + "\n");
                    writer.WriteLine("Duration: " + waitingTime + "\n");
                    writer.WriteLine("Total pages: " + totalPages + "\n");
                    writer.WriteLine("Total pages changed: " + updatedIds.Count + "\n");
                    writer.WriteLine("Total pages failed: " + errorPages.Count + "\n");
                    writer.WriteLine("Total pages not changed: " + notChangedIds.Count + "\n");
                    if (errorPages.Any())
                    {
                        writer.WriteLine("List error pages below:\n");
                        foreach (var item in errorPages)
                        {
                            var link = _urlResolver.GetUrl(item.Page.ContentLink);
                            writer.WriteLine(item.Page.ContentLink.ID + ": " + link + ", Exception: " + item.Exception + ", updated: " + item.Page.Changed.ToString("yyyy-MM-dd hh:mm:ss") + "\n");
                        }
                    }
                    if (updatedIds.Any())
                    {
                        writer.WriteLine("List pages updated successfully below:\n");
                        writer.WriteLine(String.Join(",", updatedIds));
                    }
                    if (notChangedIds.Any())
                    {
                        writer.WriteLine("List pages not changed below:\n");
                        writer.WriteLine(String.Join(",", notChangedIds));
                    }
                    writer.WriteLine("========================================================");
                    writer.Flush();
                }
                //Assign to file and publish changes
                logFile.BinaryData = blob;
                _contentRepository.Save(logFile, SaveAction.Publish, AccessLevel.NoAccess);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Cannot upload text file to container.");
            }
        }
    }
}