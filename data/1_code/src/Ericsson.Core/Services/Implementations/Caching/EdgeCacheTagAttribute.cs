using Ericsson.Core.Business.Extensions;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace Ericsson.Core.Services.Implementations.Caching
{
    /// <summary>
    /// Attribute to set Edge-Cache-Tag header for outgoing response.
    /// </summary>
    /// <seealso cref="IActionFilter" />
    [AttributeUsage(AttributeTargets.Method)]
    [Obsolete("Edge cache tag is not using anymore")]
    public class EdgeCacheTagAttribute : Attribute, IActionFilter
    {
        public EdgeCacheTagAttribute(string tag)
        {
            Tag = tag;
        }

        public string Tag { get; set; }

        public void OnActionExecuting(ActionExecutingContext context)
        {
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            context.HttpContext.SetResponseEdgeCacheTag(Tag);
        }
    }
}