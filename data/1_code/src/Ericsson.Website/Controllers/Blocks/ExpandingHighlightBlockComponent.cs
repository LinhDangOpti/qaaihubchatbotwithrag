using System.Threading.Tasks;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks
{
    public class ExpandingHighlightBlockComponent : AsyncBlockComponentBase<ExpandingHighlightBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(ExpandingHighlightBlock currentContent)
        {
            var viewModel = new ExpandingHighlightBlockViewModel(currentContent)
            {
                Items = []
            };
            var curtainItems = currentContent.ExpandingHighlightItems ?? [];

            if (curtainItems.Count <= 0)
            {
                return base.ViewComponentResultAsync(currentContent, viewModel);
            }

            for (var index = 0; index < curtainItems.Count; index++)
            {
                var item = curtainItems[index];
                var result = new ExpandingHighlightItemViewModel()
                {
                    Title = item.Title,
                    SubTitle = item.SubTitle,
                    Description = item.Description,
                    ImageUrl = item.Image.GetFriendlyUrl(),
                    LinkItem = item.Link,
                    ImageAltText = item.ImageAltText,
                };

                viewModel.Items.Add(result);
            }

            viewModel.ActiveIndex = currentContent.ActiveIndex;

            return base.ViewComponentResultAsync(currentContent, viewModel);
        }
    }
}