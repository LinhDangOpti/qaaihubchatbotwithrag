using EPiServer;
using EPiServer.Core;
using EPiServer.Editor;
using EPiServer.Filters;
using EPiServer.Find.Cms;
using EPiServer.Globalization;
using EPiServer.Security;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Metadata;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.ServiceLocation;
using Ericsson.Core;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Controllers
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("metagenerator")]
    public class MetadataGeneratorController : Controller
    {
        private readonly IContentRepository _contentRepository;

        private readonly MetadataSettingModel _metadataSettingModel =
            ServiceLocator.Current.GetInstance<IMetadataSettingService>()?.GetSettingModel();
        private readonly IMetadataService _metadataService;
        private const string ViewPath = "~/Plugins/MetadataGeneratorAddOn/Views";
        private DateTime _fetchedDate = DateTime.Now;

        public MetadataGeneratorController(IContentRepository contentRepository, IMetadataService metadataService)
        {
            _contentRepository = contentRepository;
            _metadataService = metadataService;
            PopulateWordCloudHelper.CheckIfPluginState();

        }

        [Route("index")]
        public ActionResult Index(string contentLink, string date)
        {
            if (_metadataSettingModel == null)
            {
                return View($"{ViewPath}/Index.cshtml", null);
            }

            if (!DateTime.TryParse(date, out _fetchedDate))
            {
                _fetchedDate = DateTime.Now;
            }
            var content = _contentRepository.Get<IContent>(new ContentReference(contentLink));
            var model = new MetadataGeneratorModel
            {
                ModifyDate = _metadataService.GetModifiedDate().ToString("yyyy-MM-dd HH:mm:ss"),
                Settings = _metadataSettingModel,
                CurrentPageDetail = content is PublicContentPage publicContentPage ?  BuildPageDetailModel(publicContentPage) : null
            };
          

            return View($"{ViewPath}/Index.cshtml", model);
        }

        [Route("pagesInQueue")]
        public ActionResult GetInQueuePages(string contentLink)
        {
            var relatedPages = new List<PublicContentPage>();
            var content = _contentRepository.Get<IContent>(new ContentReference(contentLink));
            var pages = new List<BasePageModel>();
            switch (content)
            {
                case SiteBlockData blockData:
                {
                    relatedPages = blockData.GetPageIncludeBlock(_contentRepository)
                        .Where(m => m.Language.Equals(ContentLanguage.PreferredCulture)).ToList();
                    FilterAccessAndSiteForPages(relatedPages);

                    pages.Add(new RelatedPageModel()
                    {
                        Pages = relatedPages.Select(m => BuildPageDetailModel(m, blockData))
                            .OrderBy(m => m.OrderString),
                    });
                    break;
                }
                case PublicContentPage pageData:
                    relatedPages.Add(pageData);
                    break;
            }

            return PartialView($"{ViewPath}/PagesInQueue.cshtml", pages);
        }

        private List<PageDetailModel> GetInQueuedPages(IEnumerable<PublicContentPage> excludePages)
        {
            var pages = _metadataService.GetPagesInQueue()
                .Where(m => _metadataSettingModel.Languages.Contains(m.Language.Name))
                .Where(m => !excludePages.Contains(m, QueuedPageComparer.Comparer))
                .OrderByDescending(m => m.Changed).ToList();
            FilterAccessAndSiteForPages(pages);

            var pagesModel = pages
                .Select(m => BuildPageDetailModel(m)).OrderBy(m => m.OrderString);

            return pagesModel.ToList();
        }

        private PageDetailModel BuildPageDetailModel(PublicContentPage page, SiteBlockData currentBlock = null)
        {
            var isRelatedPage = currentBlock != null;
            var pageModel = new PageDetailModel
            {
                Language = page.Language.Name,
                PageName = page.PageName,
                IsRelatedPage = isRelatedPage,
                ContentLinkId = page.ContentLink.ToString(),
                IsNew = page.Changed > _fetchedDate,
                EditUrl = MetadataHelper.BuildMetaPreviewUrl(page, currentBlock),
                CurrentMetadata = page[MetadataConfigConstants.MetadataFieldName]?.ToString(),
                CmsViewLink = PageEditing.GetEditUrlForLanguage(page.ContentLink, page.Language.Name),
                OrderString = $"{page.PageName} {(page.Language.Name == ContentLanguage.PreferredCulture.Name ? "0" : "1")} {page.Language.Name}",
            };
            return pageModel;
        }

        private void FilterAccessAndSiteForPages<T>(IList<T> pages) where T : IContent
        {
            var contentList = pages.OfType<IContent>().ToList();
            new FilterAccess(AccessLevel.Edit).Filter(contentList);
            var currentSiteId = ContentReference.StartPage.ToReferenceWithoutVersion().ToString();
            var totalPages = pages.Count;
            for (var i = 0; i < pages.Count; i++)
            {
                if (pages[i].ContentLink.ToReferenceWithoutVersion().ToString() == currentSiteId
                    || pages[i].Ancestors().Contains(currentSiteId))
                {
                    continue;
                }
                pages.RemoveAt(i);
            }
        }
    }
}