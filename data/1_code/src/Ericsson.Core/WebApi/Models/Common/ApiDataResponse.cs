#nullable enable
using System.Collections.Generic;
using System.Net;

namespace Ericsson.Core.WebApi.Models.Common;

public class ApiDataResponse<T>
{
    public string? ErrorMessage { get; set; }
    
    public string? DevelopmentMessage { get; set; }

    public HttpStatusCode StatusCode { get; set; } =  HttpStatusCode.OK;
    
    public IList<ErrorDetail>? ErrorDetails { get; set; }

    public T? Data { get; set; }

    public bool IsSuccess { get; set; }

}