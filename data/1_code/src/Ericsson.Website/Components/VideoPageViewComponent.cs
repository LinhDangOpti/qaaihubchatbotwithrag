using EPiServer.Web.Mvc;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Components
{
    public class VideoPageViewComponent : PartialContentComponent<VideoPage>
{
        protected override IViewComponentResult InvokeComponent(VideoPage currentContent)
        {
            return View(ViewModelHelpers.BuildVideoDataForView(currentContent, ViewData));
        }
    }
}
