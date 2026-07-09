using EPiServer.Core;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    /// <summary>
    /// View model for Mini content journey page.
    /// </summary>
    /// <seealso cref="Ericsson.Core.Models.ViewModels.Pages.PageViewModel{Ericsson.Core.Models.Pages.MiniContentJourneyPage}" />
    public class MiniContentJourneyPageModel : PageViewModel<MiniContentJourneyPage>
    {
        public IEnumerable<MiniContentJourneyCardModel> Cards { get; set; }

        /// <summary>
        /// Gets or sets the current content (the content being displayed in the journey page).
        /// </summary>
        /// <value>
        /// The current content.
        /// </value>
        public IContent CurrentContent { get; set; }

        /// <summary>
        /// Gets or sets the current content card in the journey.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public MiniContentJourneyCardModel CurrentCard { get; set; }

        /// <summary>
        /// Gets or sets the current content view model (if the current content is a public content page).
        /// </summary>
        /// <value>
        /// The current content view model.
        /// </value>
        public IPageViewModel<PublicContentPage> CurrentContentViewModel { get; set; }

        /// <summary>
        /// Gets or sets the next content card in the journey.
        /// </summary>
        /// <value>
        /// The next card.
        /// </value>
        public MiniContentJourneyCardModel NextCard { get; set; }

        public MiniContentJourneyPageModel(MiniContentJourneyPage currentPage) : base(currentPage)
        {
        }
    }

    public class MiniContentJourneyCardModel
    {
        public string Heading { get; set; }

        public string Url { get; set; }

        public string AnchorLink { get; set; }

        public ContentReference TargetContent { get; set; }

        /// <summary>
        /// Gets or sets the type of the content (PDF = 1, Web page = 0, Video = 2).
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public int Type { get; set; }

        /// <summary>
        /// Gets or sets the page (for PDF file).
        /// </summary>
        /// <value>
        /// The page.
        /// </value>
        public int Page { get; set; }
    }
}