using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages;
namespace Ericsson.Core.Models.ViewModels.PageCards
{
    public class EventTopicPageCardItemModel : CardItemModel
    {
        public EventTopicPage CurrentEventTopicPage { get; set; }
        public ExtendedImageReference ListingImageData { get; set; }
    }
}