using EPiServer.Web.Mvc;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Components
{
    public class VideoBlockViewComponent : PartialContentComponent<VideoBlock>
    {
        protected override IViewComponentResult InvokeComponent(VideoBlock currentContent)
        {
            return View(ViewModelHelpers.BuildVideoDataForView(currentContent, ViewData));
        }
    }
}