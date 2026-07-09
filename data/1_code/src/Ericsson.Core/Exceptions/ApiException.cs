using System;
using System.Net;

namespace Ericsson.Core.Exceptions;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; set; }

    public ApiException(string message, HttpStatusCode statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public ApiException(string message) : base(message)
    {
    }

    public ApiException()
    {
    }
}