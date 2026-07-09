#nullable enable
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Ericsson.Core.WebApi.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Core.WebApi.Helpers
{
    public static class ApiResponseHelper
    {
        public static Task<JsonResult> FromSuccess<T>(T? data, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            return Task.FromResult(Success(data, statusCode));
        }

        public static Task<JsonResult> FromError(string errorMessage, string? developmentMessage = null,
            IList<ErrorDetail>? errorDetails = null,
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            return Task.FromResult(Error(errorMessage, developmentMessage, errorDetails, statusCode));
        }

        public static JsonResult Success<T>(T? data, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            return new JsonResult(SuccessResult(data, statusCode));
        }

        public static JsonResult Error(string errorMessage, string? developmentMessage = null,
            IList<ErrorDetail>? errorDetails = null,
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            return new JsonResult(ErrorResult<object>(errorMessage, developmentMessage, null, errorDetails, statusCode))
            {
                StatusCode = (int) statusCode
            };
        }

        public static ApiDataResponse<T> SuccessResult<T>(T? data, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            var resultData = new ApiDataResponse<T>()
            {
                Data = data,
                IsSuccess = true,
                StatusCode = statusCode
            };
            return resultData;
        }

        public static ApiDataResponse<T> ErrorResult<T>(string errorMessage, string? developmentMessage = null,
            T? data = default,
            IList<ErrorDetail>? errorDetails = null,
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            var resultData = new ApiDataResponse<T>
            {
                Data = data,
                IsSuccess = false,
                ErrorMessage = errorMessage,
                DevelopmentMessage = developmentMessage,
                StatusCode = statusCode
            };
            return resultData;
        }
    }
}