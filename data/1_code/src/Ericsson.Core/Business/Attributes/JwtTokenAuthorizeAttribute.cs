using System;
using System.Threading.Tasks;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.UpdateContentServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Core.Business.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public class JwtTokenAuthorizeAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
{
    public JwtTokenAuthorizeAttribute()
    {
        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme;
    }
    public const string TokenKey = "token-key";

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var updateContentService = ServiceLocator.Current.GetInstance<IUpdateContentService>();
        var request = context.HttpContext.Request;
        if (!request.Headers.TryGetValue(TokenKey, out var tokenKey) || string.IsNullOrWhiteSpace(tokenKey))
        {
            context.HttpContext.Response.WriteAsJsonAsync(new {error = "token is not present"});
            context.HttpContext.Response.StatusCode = 401;
            return;
        }

        var tokenInDb = updateContentService.GetOrGenerateToken();
        if (tokenKey != tokenInDb.Token)
        {
            context.HttpContext.Response.WriteAsJsonAsync(new {error = "token is invalid"});
            context.HttpContext.Response.StatusCode = 401;
        }
    }

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        return Task.CompletedTask;
    }
}