using EPiServer.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.WebApi.Models.TagPage;
using Ericsson.Website.WebAPI.Services.TagPage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using EPiServer;

namespace Ericsson.Website.Controllers.Pages
{
    public class TagPageController : PublicPageControllerBase<TagPage>
    {
        private readonly ISettingRepository _settingRepository;
        private readonly ITagPageService _tagPageService;
        private readonly IMarketTagPageRepository _marketTagPageRepository;
        private readonly IContentLoader _contentLoader;

        public TagPageController(ISettingRepository settingRepository, ITagPageService tagPageService,
            IMarketTagPageRepository marketTagPageRepository, IContentLoader contentLoader)
        {
            _settingRepository = settingRepository;
            _tagPageService = tagPageService;
            _marketTagPageRepository = marketTagPageRepository;
            _contentLoader = contentLoader;
        }

        [CacheControlFilter]
        public ActionResult Index(TagPage currentPage, [FromQuery] TagPageRequest tagPageRequest)
        {
            var model = new TagPageModel(currentPage);

            var settingsPage = _settingRepository.SiteSettings;

            if (settingsPage != null)
            {
                var locations = ContentReference.IsNullOrEmpty(settingsPage.MarketTagContainer)
                    ? Enumerable.Empty<SelectListItem>()
                    : ViewModelHelpers.ConvertToSelectItems(_marketTagPageRepository.GetAllMarketsByStartPage(ContentReference.StartPage));

                var contentTypes = Enumerable.Empty<SelectListItem>();
                if (settingsPage.TagPageContentTypeContainer is { IsEmpty: false})
                {
                    var tagPageRefs = settingsPage.TagPageContentTypeContainer!
                        .Items.Select(_ => _.ContentLink)
                        .Where(contentReference => contentReference.IsNotNullOrEmpty());
                    
                    var contentTypeTagPages = _contentLoader.GetPublishedItems<TagPage>(tagPageRefs);
                    
                    contentTypes = ViewModelHelpers.ConvertToSelectItems(contentTypeTagPages, true);
                }

                model.ContentTypes = contentTypes;
                model.Locations = locations;

                if (!ContentReference.IsNullOrEmpty(settingsPage.GlobalMarketTagPage))
                    model.GlobalMarketId = settingsPage.GlobalMarketTagPage.ID;
            }

            // Render all result on to the page during first load
            tagPageRequest.CategoryId = currentPage.ContentLink.ID;
            model.InitialList = _tagPageService.BuildApiModel(tagPageRequest);
            ViewData["IsTagOrGenericPage"] = true;

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}