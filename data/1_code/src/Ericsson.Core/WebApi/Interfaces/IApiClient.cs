#nullable enable
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Models;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Core.WebApi.Models.Dds;

namespace Ericsson.Core.WebApi.Interfaces
{
    /// <summary>
    /// Api client to call api and handle authenticated api 
    /// </summary>
    public interface IApiClient<in T> where T: BaseClientType
    {
        /// <summary>Configures the http request message before sending. This method will add the Authorization &amp; Accept headers.</summary>
        /// <param name="message">The message.</param>
        /// <param name="apiConfig">The API configuration.</param>
        /// <param name="accept">The accept.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        Task<HttpRequestMessage> ConfigureMessage(HttpRequestMessage message, ApiConfiguration apiConfig, string? accept = null);

        /// <summary>
        /// Perform the API token request & cache the token in DB & server memory.
        /// </summary>
        /// <param name="apiConfig">The API configuration.</param>
        /// <returns></returns>
        Task<string> GetToken(ApiConfiguration apiConfig);

        Task<ApiAccessToken?> GenerateTokenNoError(ApiConfiguration apiConfig,
            CancellationToken cancellationToken = default);
        
        Task<ApiAccessToken?> GenerateToken(ApiConfiguration apiConfig,
            CancellationToken cancellationToken = default);
    }
}
