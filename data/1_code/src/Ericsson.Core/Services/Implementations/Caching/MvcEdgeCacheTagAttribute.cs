using Ericsson.Core.Business.Extensions;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace Ericsson.Core.Services.Implementations.Caching
{
    /// <summary>
    /// Attribute to set Edge-Cache-Tag header for outgoing response (applied for MVC controllers - pages and blocks).
    /// </summary>
    /// <seealso cref="ActionFilterAttribute" />
    [AttributeUsage(AttributeTargets.Method)]
    [Obsolete("Edge cache tag is not using anymore")]
    public class MvcEdgeCacheTagAttribute : ActionFilterAttribute
    {
        public MvcEdgeCacheTagAttribute(string tag)
        {
            Tag = tag;
        }

        public string Tag { get; set; }

        public override void OnActionExecuted(ActionExecutedContext actionContext)
        {
            actionContext.HttpContext.SetResponseEdgeCacheTag(Tag);
        }
    }
}