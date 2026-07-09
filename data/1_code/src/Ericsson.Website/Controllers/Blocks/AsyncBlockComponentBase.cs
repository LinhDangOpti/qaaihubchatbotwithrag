using EPiBootstrapArea;
using EPiServer;
using EPiServer.Web.Mvc;
using Ericsson.Core.Models.Blocks;
using Ericsson.Website.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Threading.Tasks;

namespace Ericsson.Website.Controllers.Blocks
{
    public abstract class AsyncBlockComponentBase<T> : AsyncBlockComponent<T> where T : SiteBlockData
    {
        protected string GetDefaultDisplayOption(SiteBlockData currentBlock)
        {
            var attrDefault = currentBlock.GetOriginalType().GetCustomAttribute<DefaultDisplayOptionAttribute>();

            return attrDefault?.DisplayOption;
        }

        protected void SelfAddDisplayOption(SiteBlockData currentBlock)
        {
            if (ViewData.IsItemInXhtml())
            {
                ViewData.Add("IsInXhtml", true);
            }
        }

        protected virtual Task<IViewComponentResult> ViewComponentResultAsync(T currentContent)
        {
            return ViewComponentResultAsync(currentContent, currentContent);
        }

        protected virtual async Task<IViewComponentResult> ViewComponentResultAsync(T currentContent, object viewModel)
        {
            return await Task.FromResult(View($"~/Views/Shared/Blocks/{currentContent.GetOriginalType().Name}.cshtml", viewModel));
        }
    }
}