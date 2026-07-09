using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Website.Views.Shared.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
namespace Ericsson.Website.Components
{
    public class ContentRecommendationViewComponent(ISettingRepository settingRepository) : ViewComponent
    {
        public IViewComponentResult Invoke(int contentTypeId,
            IEnumerable<int> contentTagIds, int contentId)
        {
            var viewModel = new PageRecommendationViewModel()
            {
                ContentId = contentId,
                ContentTagIds = contentTagIds,
                ShowPopupInSeconds = settingRepository.SiteSettings.ShowPopupInSeconds,
                CanShowRecommendationPopup = settingRepository.SiteSettings.ShowRecommendPopupContentTypes?
                    .Select(x => x.SelectedContentType)
                    .Contains(contentTypeId) ?? false
            };
            return View(viewModel);
        }
    }
}



