using Ericsson.Core.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ericsson.Website.Components
{
    public class VideoPartialViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(VideoDataModel videoModel)
        {
            return View(videoModel);
        }
    }
}