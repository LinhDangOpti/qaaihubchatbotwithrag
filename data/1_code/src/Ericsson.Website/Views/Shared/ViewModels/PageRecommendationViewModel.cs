using System.Collections.Generic;
namespace Ericsson.Website.Views.Shared.ViewModels
{
    public class PageRecommendationViewModel
    {
        public bool CanShowRecommendationPopup { get; set; }
        public int ShowPopupInSeconds { get; set; }
        public IEnumerable<int> ContentTagIds { get; set; }
        public int ContentId { get; set; }
    }
}