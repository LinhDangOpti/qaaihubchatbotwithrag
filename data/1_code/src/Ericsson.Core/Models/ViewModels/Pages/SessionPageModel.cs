using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Models.ViewModels.PageCards;
using Ericsson.Core.Models.ViewModels.Pages.MwcPages;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class SessionPageModel : PageViewModel<SessionPage>
    {
        public SessionPageModel(SessionPage currentPage) : base(currentPage)
        {
        }
        
        public List<SpeakerDetailItem> Speakers { get; set; }

        public string SpeakerHeading { get; set; }

        public string DateString { get; set; }
        
        public string SpeakerLinkText { get; set; }
        
        public string Introduction { get; set; }
        public MwcPageHeroModel PageHeroModel { get; set; }
    }

    public class SpeakerDetailItem
    {
        public string Heading { get; set; }
        
        public string Title { get; set; }
        
        public string About { get; set; }
        
        public string ImageUrl { get; set; }
        
        public string ImageAltText { get; set; }
        
        public ResponsiveImageData ResponsiveImageData { get; set; }
        
        public ContentReference ImageReference { get; set; }
        
        public List<TagModel> Tags { get; set; }
        
        public ListItemModel LinkItem { get; set; }
        
    }
    
}