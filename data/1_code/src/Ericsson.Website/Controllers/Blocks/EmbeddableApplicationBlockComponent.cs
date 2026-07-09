using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ericsson.Website.Controllers.Blocks
{
    /// <summary>
    /// Controller for embeddable application block
    /// </summary>
    public class EmbeddableApplicationBlockComponent : AsyncBlockComponentBase<EmbeddableApplicationBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(EmbeddableApplicationBlock currentContent)
        {
            var model = new EmbeddableApplicationBlockViewModel(currentContent);
            return base.ViewComponentResultAsync(currentContent, model);
        }
    }
}