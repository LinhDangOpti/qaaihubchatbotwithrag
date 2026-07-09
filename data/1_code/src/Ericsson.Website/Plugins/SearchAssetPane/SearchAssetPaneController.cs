using EPiServer;
using EPiServer.Core;
using EPiServer.Security;
using Ericsson.Website.Plugins.SearchAssetPane.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EPiServer.DataAbstraction;
using EPiServer.Editor;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Plugins.SearchAssetPane
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]/[action]")]
    public class SearchAssetPaneController : Controller
    {
        private readonly IContentRepository _contentRepository;
        private readonly IDatabaseExecutorService _databaseExecutorService;

        public SearchAssetPaneController(
            IContentRepository contentRepository,
            IDatabaseExecutorService databaseExecutorService)
        {
            _contentRepository = contentRepository;
            _databaseExecutorService = databaseExecutorService;
        }

        public ActionResult Index()
        {
            return View("~/Plugins/SearchAssetPane/Views/Index.cshtml");
        }

        [HttpPost]
        public IActionResult Search()
        {
            string draw = Request.Form["draw"].ToString();
            var start = Convert.ToInt32(Request.Form["start"].ToString());
            var length = Convert.ToInt32(Request.Form["length"].ToString());
            var currentPage = start/length + 1 ;
            var searchQuery = Request.Form["search[value]"].ToString();
            
            var mediaContentTypes = ServiceLocator.Current.GetInstance<IContentTypeRepository>()
                .List()
                .Where(t => t.ModelType != null && t.ModelType.IsAssignableTo(typeof(MediaData)))
                .ToList();

            var mediaTypes = $"{string.Join(",", mediaContentTypes.Select(contentType => contentType.ID))}";
            
            var unusedMediaDto = _databaseExecutorService.GetUnusedReferenceMedia(
                mediaTypes, 
                ContentReference.GlobalBlockFolder.ID, 
                searchQuery,
                currentPage,
                length);
            
            var unReferencedList = new List<MediaData>();
            
            if (unusedMediaDto.Items.Any())
            {
                var contentLinks = unusedMediaDto.Items
                    .Select(i => new ContentReference(i.ContentId))
                    .ToList();

                unReferencedList
                    .AddRange(_contentRepository.GetItems(contentLinks, CultureInfo.InvariantCulture)
                        .OfType<MediaData>());
            }

            var model = CreateViewModel(unReferencedList.ToList());
            
            var result = new
            {
                draw,
                recordsTotal = unusedMediaDto.TotalRecords,
                recordsFiltered = unusedMediaDto.TotalRecords,
                data = model.Data
            };
            
            return Json(result);
        }
        
        private string GetBreadcrumb(IContent content)
        {
            var ancestor = _contentRepository.GetAncestors(content.ContentLink).ToList();

            var path = "";

            for (int x = ancestor.Count() - 1; x >= 0; x--)
            {
                path += "\\" + ancestor[x].Name;
            }

            return (path + "\\" + content.Name).Trim("\\".ToCharArray());
        }

        public void DeleteMedia(List<string> contentReferenceList)
        {
            if (contentReferenceList != null && contentReferenceList.Any())
            {
                foreach (var contentLink in contentReferenceList)
                {
                    try
                    {
                        _contentRepository.Delete(ContentReference.Parse(contentLink), false, AccessLevel.NoAccess);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
            }
        }

        private UnReferenceMediaViewModel CreateViewModel(ICollection<MediaData> unReferencedList)
        {
            var viewModel = new UnReferenceMediaViewModel()
            {
                Data = unReferencedList.Select(CreateDetailModel).ToList(),
                Total = unReferencedList.Count
            };
            return viewModel;
        }

        private UnReferenceMediaData CreateDetailModel(MediaData mediaData)
        {
            return new UnReferenceMediaData
            {
                Id = mediaData.ContentLink.ID,
                ContentLink = mediaData.ContentLink.ToString(),
                Path = GetBreadcrumb(mediaData),
                EditUrl = !string.IsNullOrWhiteSpace(Request.GetAuthorityPart()) 
                    ? $"{Request.GetAuthorityPart()}{UIPathResolver.Instance.CombineWithUI(PageEditing.GetEditUrl(mediaData.ContentLink))}"
                    : UIPathResolver.Instance.CombineWithUI(PageEditing.GetEditUrl(mediaData.ContentLink))
            };
        }
    }
}