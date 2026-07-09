using EPiServer;
using EPiServer.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Website.Controllers.Blocks
{
    public abstract class AsyncPageComponentBase<T> : AsyncPartialContentComponent<T> where T : PublicContentPage
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(T currentContent)
        {
           return ViewComponentResultAsync(currentContent);
        }

        protected virtual Task<IViewComponentResult> ViewComponentResultAsync(T currentContent)
        {
            return ViewComponentResultAsync(currentContent, currentContent);
        }

        protected virtual async Task<IViewComponentResult> ViewComponentResultAsync(T currentContent, object viewModel)
        {
            return await Task.FromResult(View($"~/Views/Shared/Pages/{currentContent.GetOriginalType().Name}Partial.cshtml", viewModel));
        }
    }
}