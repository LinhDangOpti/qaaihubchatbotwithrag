using System.Collections.Generic;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Links;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class PodcastPageModel : PageViewModel<PodcastPage>
    {
        public IList<PodcastAttendeeDataModel> Attendees { get; set; }

        public RelatedContentsModel RelatedSection { get; set; }

        public List<ListItemModel> Links { get; set; }

        public PodcastPageModel(PodcastPage currentPage) : base(currentPage)
        {
        }
    }
}