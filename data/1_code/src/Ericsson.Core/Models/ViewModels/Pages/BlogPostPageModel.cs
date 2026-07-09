using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using Ericsson.Core.Models.ViewModels.Layouts;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class BlogPostPageModel : PageViewModel<BlogPostPage>
    {
        public IEnumerable<PageViewModel<ContributorPage>> Contributors { get; set; }

        public BlogPostFooterModel FooterModel { get; set; }

        public RelatedContentsModel RelatedSection { get; set; }

        public BlogPostPageModel(BlogPostPage currentPage) : base(currentPage)
        {
        }
    }
}