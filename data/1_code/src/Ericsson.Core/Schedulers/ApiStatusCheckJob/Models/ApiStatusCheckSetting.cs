using System.Collections.Generic;
using Ericsson.Core.Business;

namespace Ericsson.Core.Schedulers.ApiStatusCheckJob.Models;

public class ApiStatusCheckSetting
{
    public string ServiceName { get; set; }
    public ApiStatusCheckCategory Category { get; set; }
    public ApiServices FeedType { get; set; }
    public bool IsEnable { get; set; }
    public ApiStatusCheckRequestMethod Method { get; set; }
    public List<ApiStatusCheckEndpoint> Endpoints { get; set; }
}

public class ApiStatusCheckEndpoint
{
    public ApiStatusCheckRequest Request { get; set; }

    public ApiStatusCheckExpectedResponse ExpectedResponse { get; set; }
}

public class ApiStatusCheckRequest
{
    public string Url { get; set; }
    public string Body { get; set; }
}

public class ApiStatusCheckExpectedResponse
{
    public string Body { get; set; }

    public ApiStatusCheckType CheckType { get; set; }
}

public enum ApiStatusCheckType
{
    Body,
    NotNull,
    NotEmpty,
}

public enum ApiStatusCheckCategory
{
    EBusiness,
    Marketplace,
    Eridoc,
    Portfolio
}

public enum ApiStatusCheckRequestMethod
{
    Get,
    Post,
    Download
}