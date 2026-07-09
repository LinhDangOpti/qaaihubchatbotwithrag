using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Links;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    /// <summary>
    /// MVC view model for Press Release page
    /// </summary>
    /// <seealso cref="Ericsson.Core.Models.ViewModels.Pages.PageViewModel{Ericsson.Core.Models.Pages.PressReleasePage}" />
    public class PressReleasePageModel : PageViewModel<PressReleasePage>
    {
        /// <summary>
        /// Gets or sets the related links.
        /// </summary>
        /// <value>
        /// The related links.
        /// </value>
        public LinkItemsModel RelatedLinks { get; set; }

        /// <summary>
        /// Gets or sets the related files.
        /// </summary>
        /// <value>
        /// The related files.
        /// </value>
        public LinkItemsModel RelatedFiles { get; set; }

        /// <summary>
        /// Gets or sets the related contents section.
        /// </summary>
        /// <value>
        /// The related contents section.
        /// </value>
        public RelatedContentsModel RelatedSection { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PressReleasePageModel"/> class.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        public PressReleasePageModel(PressReleasePage currentPage) : base(currentPage)
        {

        }
    }
}