using Ericsson.Core.Services.Interfaces.Remote;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Ericsson.Core;

namespace Ericsson.Infrastructure.Remote
{
    /// <summary>
    /// Implementation of IRequestSender.
    /// </summary>
    /// <seealso cref="IRequestSender" />
    public class HttpRequestSender : IRequestSender
    {
        private readonly IHttpClientFactory _clientFactory;

        public HttpRequestSender(IHttpClientFactory httpClientFactory)
        {
            _clientFactory = httpClientFactory;
        }

        public async Task<string> SendRequest(Uri requestUri)
        {
            using var client = _clientFactory.CreateClient(Global.GlobalHttpClientName);
            return await client.GetStringAsync(requestUri);
        }

        public async Task<string> SendRequest(HttpRequestMessage request)
        {
            using var client = _clientFactory.CreateClient(Global.GlobalHttpClientName);
            var result = await client.SendAsync(request);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadAsStringAsync();
            }

            return null;
        }

        public async Task<string> SendRequest(string requestUrl)
        {
            if (string.IsNullOrWhiteSpace(requestUrl))
            {
                throw new ArgumentNullException("requestUrl", "Invalid request Url.");
            }

            using var client = _clientFactory.CreateClient(Global.GlobalHttpClientName);
            return await client.GetStringAsync(requestUrl);
        }
    }
}