using Microsoft.Graph;

namespace Ericsson.Core.WebApi.Graph.Extensions
{
    public static class GraphQueryExtensions
    {
        /// <summary>
        /// Adds the specified search value to the request.
        /// </summary>
        /// <param name="sitesCollectionRequest">The site collection request.</param>
        /// <param name="value">The search value.</param>
        /// <returns>
        /// The request object to send.
        /// </returns>
        public static ISiteSitesCollectionRequest Search(this ISiteSitesCollectionRequest sitesCollectionRequest, string value)
        {
            sitesCollectionRequest.QueryOptions.Add(new QueryOption("search", value));
            return sitesCollectionRequest;
        }

        /// <summary>
        /// Adds the specified filter value to the request.
        /// </summary>
        /// <param name="userMemberOfCollectionRequest">The user member of collection request.</param>
        /// <param name="value">The filter value.</param>
        /// <returns>
        /// The request object to send.
        /// </returns>
        public static IDirectoryObjectWithReferenceRequest Filter(this IDirectoryObjectWithReferenceRequest userMemberOfCollectionRequest, string value)
        {
            userMemberOfCollectionRequest.QueryOptions.Add(new QueryOption("$filter", value));
            return userMemberOfCollectionRequest;
        }
    }
}
