using EPiServer.Core;
using EPiServer.Filters;
using EPiServer.Security;
using EPiServer.Security.Internal;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using Ericsson.Application.Contracts.User;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Add appropriate response header to guide CDN to exclude pages contain forms and some visitor groups.
    /// </summary>
    public class CacheControlFilterAttribute : Attribute, IActionFilter
    {
        private readonly Injected<IUserService> _userService;
        public void OnActionExecuted(ActionExecutedContext context)
        {
            IContent routedContent = ServiceLocator.Current.GetInstance<IContentRouteHelper>()?.Content;
            if (routedContent is not PublicContentPage routedPage)
            {
                return;
            }

            bool isPublicPage = FilterAccess.QueryDistinctAccessEdit(routedPage, AccessLevel.Read, FallbackPrincipal.AnonymousPrincipal);

            if (routedPage.HasForm
                || !ListHelper.CheckAllAreCacheableVisitorGroup(routedPage.AddedVisitorGroups)
                || !isPublicPage
                || _userService.Service.IsCmsUser())
            {
                context.HttpContext.SetResponseNocacheNostore();
            }
            else
            {
                context.HttpContext.SetResponseCacheControl("public, max-age=1");
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Do nothing here. We care about OnActionExecuted only.
        }
    }
}