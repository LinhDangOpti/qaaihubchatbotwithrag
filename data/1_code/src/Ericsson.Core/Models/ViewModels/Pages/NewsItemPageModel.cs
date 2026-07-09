using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Links;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class NewsItemPageModel : PageViewModel<NewsItemPage>
    {
        public LinkItemsModel RelatedLinks { get; set; }

        /// <summary>
        /// Gets or sets the related contents section.
        /// </summary>
        /// <value>
        /// The related contents section.
        /// </value>
        public RelatedContentsModel RelatedSection { get; set; }

        public NewsItemPageModel(NewsItemPage currentPage) : base(currentPage)
        {
        }
    }
}