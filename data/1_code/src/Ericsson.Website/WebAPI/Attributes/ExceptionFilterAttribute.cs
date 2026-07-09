using System;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Website.WebAPI.Attributes;

[Obsolete("Use ApiExceptionFilterAttribute.cs instead")]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Method)]
public class ExceptionFilterAttribute : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        context.Result = AppResultHelper.Error(context.Exception.Message, context.Exception.Message);
        var websiteLogger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        websiteLogger.Error(context.Exception, "Un handle error");
    }
}