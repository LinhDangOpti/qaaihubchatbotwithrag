using System.Threading.Tasks;
using EPiServer;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks
{
    public class CurtainBlockComponent : AsyncBlockComponentBase<CurtainBlock>
    {
        private readonly IContentRepository _contentRepository;

        public CurtainBlockComponent(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        protected override Task<IViewComponentResult> InvokeComponentAsync(CurtainBlock currentContent)
        {
            var viewModel = new CurtainBlockViewModel(currentContent)
            {
                Items = []
            };
            var curtainItems = currentContent.CurtainDetailItems ?? [];

            if (curtainItems.Count <= 0)
            {
                return base.ViewComponentResultAsync(currentContent, viewModel);
            }

            for (var index = 0; index < curtainItems.Count; index++)
            {
                var item = curtainItems[index];
                var result = new CurtainDetailViewModel
                {
                    Heading = item.Heading,
                    SubHeading = item.SubHeading,
                    Preamble = item.Preamble,
                    ImageReference = item.Image,
                    ImageAltText = item.ImageAltText,
                    LinkItem = item.Link,
                    IsActive = currentContent.ActiveIndex == index + 1
                };

                viewModel.Items.Add(result);
            }

            return base.ViewComponentResultAsync(currentContent, viewModel);
        }
    }
}