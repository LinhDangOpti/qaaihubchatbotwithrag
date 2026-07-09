#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.WebApi.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Core.WebApi.Helpers
{
    [Obsolete("Use ApiResponseHelper.cs instead")]
    public static class AppResultHelper
    {
        public static Task<JsonResult> FromSuccess<T>(T? data)
        {
            return Task.FromResult(Success(data));
        }

        public static Task<JsonResult> FromError(string errorMessage, string? developmentMessage = null,
            IList<ErrorDetail>? errorDetails = null)
        {
            return Task.FromResult(Error(errorMessage, developmentMessage, errorDetails));
        }

        public static JsonResult Success<T>(T? data)
        {
            return new JsonResult(SuccessResult(data));
        }

        public static JsonResult Error(string errorMessage, string? developmentMessage = null,
            IList<ErrorDetail>? errorDetails = null)
        {
            return new JsonResult(ErrorResult<object>(errorMessage, developmentMessage, errorDetails));
        }

        public static ApiDataResponse<T> SuccessResult<T>(T? data)
        {
            var resultData = new ApiDataResponse<T>()
            {
                Data = data,
                IsSuccess = true
            };
            return resultData;
        }

        public static ApiDataResponse<T> ErrorResult<T>(string errorMessage, string? developmentMessage = null,
            T? data = default,
            IList<ErrorDetail>? errorDetails = null)
        {
            var resultData = new ApiDataResponse<T>()
            {
                Data = data,
                IsSuccess = false,
                ErrorMessage = errorMessage,
                DevelopmentMessage = developmentMessage
            };
            return resultData;
        }
    }
}