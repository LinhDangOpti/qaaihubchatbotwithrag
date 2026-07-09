using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Web.Mvc.Html;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    public class EtrStartPageController : PublicPageControllerBase<EtrStartPage>
    {
        private readonly IContentLoader _contentLoader;

        public EtrStartPageController(IContentLoader contentLoader)
        {
            _contentLoader = contentLoader;
        }

        [CacheControlFilter]
        public IActionResult Index(EtrStartPage currentPage)
        {
            var model = new EtrStartPageModel(currentPage);

            if (!ContentReference.IsNullOrEmpty(currentPage.HeroImage))
            {
                model.HeroImageUrl = Url.ContentUrl(currentPage.HeroImage);
            }

            if (currentPage.HeroContentArea?.FilteredItems != null && currentPage.HeroContentArea.FilteredItems.Any())
            {
                model.StartHeroContentList = new List<PublicContentPage>();

                foreach (var content in currentPage.HeroContentArea.FilteredItems)
                {
                    if (_contentLoader.TryGet(content.ContentLink, out PublicContentPage publicContentPage))
                    {
                        model.StartHeroContentList.Add(publicContentPage);
                    }
                }
            }

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}
