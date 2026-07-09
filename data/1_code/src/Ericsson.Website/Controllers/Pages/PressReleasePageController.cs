using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Website.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    public class PressReleasePageController : RelatedContentControllerBase<PressReleasePage>
    {
        [CacheControlFilter]
        public ActionResult Index(PressReleasePage currentPage)
        {
            var model = CreateModel(currentPage);
            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        public override IPageViewModel<PressReleasePage> CreateModel(PressReleasePage currentPage)
        {
            var model = new PressReleasePageModel(currentPage)
            {
                RelatedLinks = new LinkItemsModel
                {
                    Heading = currentPage.RelatedLinksHeadline,
                    Items = currentPage.RelatedLinks
                },
                RelatedFiles = new LinkItemsModel
                {
                    Heading = LocalizationService.GetString("/pressReleasePage/relatedFiles"),
                    Items = currentPage.Files

                },
                RelatedSection = ViewModelHelpers.GetRelatedContentsModel(currentPage, 3,
                    null, currentPage.GetType().BaseType?.BaseType)
            };

            model.RelatedSection.BrightEdgeContent = ModelConversionHelper.ConvertBrightEdgeContent(ViewData[Global.BrightEdgeViewData]);
            return model;
        }
    }
}