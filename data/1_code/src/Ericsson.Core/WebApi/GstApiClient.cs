using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;

namespace Ericsson.Core.WebApi;

public class GstApiClient : ApiClient, IApiClient<Gst>
{
    protected override string AccessTokenCacheKey => "gst_AccessToken";
}