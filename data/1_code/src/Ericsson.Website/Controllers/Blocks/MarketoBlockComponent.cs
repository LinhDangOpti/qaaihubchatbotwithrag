using System.Threading.Tasks;
using Ericsson.Core.Models.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks;

public class MarketoBlockComponent : AsyncBlockComponentBase<MarketoBlock>
{
    protected override Task<IViewComponentResult> InvokeComponentAsync(MarketoBlock currentContent)
    {
        // Change the default referrer policy for just marketo block
        HttpContext.Response.Headers["Referrer-Policy"] = "no-referrer-when-downgrade";
        return base.ViewComponentResultAsync(currentContent);
    }
}