using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Website.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Search;

namespace Ericsson.Website.Controllers.Pages
{
    public class BlogPostPageController : RelatedContentControllerBase<BlogPostPage>
    {
        private readonly ContentLocator _contentLocator;

        public BlogPostPageController(ContentLocator contentLocator)
        {
            _contentLocator = contentLocator;
        }

        [CacheControlFilter]
        public ActionResult Index(BlogPostPage currentPage)
        {
            var model = new BlogPostPageModel(currentPage);

            model.Contributors = currentPage.ContributorTags != null && currentPage.ContributorTags.Any() ?
                _contentLocator.GetPages<ContributorPage>(currentPage.ContributorTags).Select(p => new ContributorPageModel(p))
                : Enumerable.Empty<ContributorPageModel>();

            var blogStartPage = _contentLocator.GetNearestAncestorPage<BlogStartPage>(currentPage);

            model.FooterModel = ViewModelHelpers.RetrieveBlogFooter(blogStartPage);
            model.RelatedSection = ViewModelHelpers.GetRelatedContentsModel(currentPage, 3, blogStartPage?.ContentLink);
            model.RelatedSection.BrightEdgeContent = ModelConversionHelper.ConvertBrightEdgeContent(ViewData[Global.BrightEdgeViewData]);

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }
    }
}