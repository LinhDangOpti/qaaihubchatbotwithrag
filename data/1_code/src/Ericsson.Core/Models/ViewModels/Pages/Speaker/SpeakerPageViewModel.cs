using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.MwcPages;
using System.Collections.Generic;
namespace Ericsson.Core.Models.ViewModels.Pages.Speaker
{
    public class SpeakerPageViewModel(SpeakerPage currentPage) : PageViewModel<SpeakerPage>(currentPage)
    {
        public List<SpeakerViewModel> SpeakerModels = [];
        public List<SessionViewModel> SessionModels = [];
        public List<string> TagNames = [];
        public string ViewAllSessionsLink { get; set; }
        public string ViewAllSpeakersLink { get; set; }
        public MwcPageHeroModel PageHeroModel { get; set; }
    }
}