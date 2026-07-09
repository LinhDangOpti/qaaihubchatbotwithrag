using System;
using System.Net;
using EPiServer.ServiceLocation;
using Ericsson.Core.Exceptions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Website.WebAPI.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Method)]
public class ApiExceptionFilterAttribute : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        if (context.Exception is ApiException apiException)
        {
            statusCode  = apiException.StatusCode;
        }

        context.Result =
            ApiResponseHelper.Error(context.Exception.Message, context.Exception.Message, statusCode: statusCode);
        context.ExceptionHandled = true;
        var websiteLogger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        websiteLogger.Error(context.Exception, "Un handle error");
    }
}