using System.Threading.Tasks;
using Ericsson.Core.Models.Blocks;
using Ericsson.Website.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks
{
    public class HighlightedTextBlockComponent : AsyncBlockComponentBase<HighlightedTextBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(HighlightedTextBlock currentContent)
        {
            currentContent.IsInXhtmlString = !ViewData.IsItemInContentArea();
            return base.ViewComponentResultAsync(currentContent);
        }
    }
}