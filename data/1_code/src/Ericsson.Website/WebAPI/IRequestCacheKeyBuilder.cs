using Ericsson.Core.WebApi.Models;

namespace Ericsson.Website.WebAPI
{
    public interface IRequestCacheKeyBuilder<in T> where T : BaseListingQuery
    {
        string PopulateAndCreateCacheKeyFromRequest(T requestData);
    }
}
