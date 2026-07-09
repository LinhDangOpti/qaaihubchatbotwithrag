using Ericsson.Core.Services.Interfaces.Globalization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Provide current user's market to <see cref="PublicPageControllerBase<T>"/>
    /// </summary>
    public class UserMarketActionFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var globalizationService = filterContext.HttpContext.RequestServices.GetService<IGlobalizationService>();
            globalizationService?.CacheUserMarket(filterContext.HttpContext, filterContext.HttpContext.User.Identity,
                globalizationService.GetUserMarketId(filterContext.HttpContext));
        }
    }
}