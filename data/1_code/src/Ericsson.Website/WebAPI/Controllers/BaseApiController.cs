#nullable enable
using System.Collections.Generic;
using Ericsson.Core.WebApi.Helpers;
using Ericsson.Core.WebApi.Models.Common;
using Ericsson.Website.WebAPI.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// Base class for all API controllers of the site. The base class provides logging & request validation setup.
    /// </summary>
    [ApiController]
    [JsonPascalCase]
    public abstract class BaseApiController : ControllerBase
    {
       
        protected IActionResult Success(object data)
        {
            return AppResultHelper.Success(data);
        }

        protected IActionResult Error(string errorMessage, string? developmentMessage = null,
            IList<ErrorDetail>? errorDetails = null)
        {
            return AppResultHelper.Error(errorMessage, developmentMessage, errorDetails);
        }
    }

    [ExceptionFilter]
    public abstract class CommonApiController : BaseApiController
    {
    }
    
    
    [ApiExceptionFilter]
    public abstract class CommonBaseApiController : BaseApiController
    {
    }
}