using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.MwcPages;
namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class EventTopicPageViewModel(EventTopicPage currentPage) : PageViewModel<EventTopicPage>(currentPage)
    {
        public MwcPageHeroModel PageHeroModel { get; set; }
    }
}