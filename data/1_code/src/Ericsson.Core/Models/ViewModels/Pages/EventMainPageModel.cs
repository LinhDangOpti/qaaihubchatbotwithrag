using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class EventMainPageModel : PageViewModel<EventMainPage>
    {
        public PublicContentPage FeaturedEvent { get; set; }

        public EventMainPageModel(EventMainPage currentPage) : base(currentPage)
        {
        }

    }
}
