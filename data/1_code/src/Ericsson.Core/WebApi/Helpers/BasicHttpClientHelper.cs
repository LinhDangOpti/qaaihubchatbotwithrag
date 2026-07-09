using Ericsson.Core.Exceptions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.WebApi.Helpers
{
    public class BasicHttpClientHelper : IHttpClientHelper<EriDoc>
    {
        private readonly IWebsiteLogger _logger;

        private readonly IHttpClientFactory _httpClientFactory; 
            
        public BasicHttpClientHelper(IWebsiteLogger logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<T> Get<T>(ApiConfiguration config)
        {
            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            ConfigureAuthorization(config, httpClient);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, config.RequestUri);

            // Add cloudflare authentication
            if(!string.IsNullOrEmpty(config.CloudFlareAccessClientId))
                httpRequestMessage.Headers.Add(Global.ResponseHeaders.CfAccessClientId, config.CloudFlareAccessClientId);
            if(!string.IsNullOrEmpty(config.CloudFlareAccessClientSecret))
                httpRequestMessage.Headers.Add(Global.ResponseHeaders.CfAccessClientSecret, config.CloudFlareAccessClientSecret);

            var response = await httpClient.SendAsync(httpRequestMessage);

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<T>(jsonData);
                return result;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public Task<T> Post<T>(ApiConfiguration config, T data)
        {
            throw new System.NotImplementedException();
        }

        public Task<string> PostAsXml<T>(ApiConfiguration config, string xmlText)
        {
            throw new System.NotImplementedException();
        }

        public Task<string> PostAsJson<T>(ApiConfiguration config, string jsonText)
        {
            throw new System.NotImplementedException();
        }

        public Task<TOutput> Post<TInput, TOutput>(ApiConfiguration config, TInput data)
        {
            throw new System.NotImplementedException();
        }

        public Task<T> Put<T>(ApiConfiguration config, T data)
        {
            throw new System.NotImplementedException();
        }

        public Task Delete(ApiConfiguration config)
        {
            throw new System.NotImplementedException();
        }

        public async Task<FileInfo> Download(ApiConfiguration config, FileInfo fileInfo)
        {
            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            ConfigureAuthorization(config, httpClient);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, config.RequestUri);
            
            // Add cloudflare authentication
            if (!string.IsNullOrEmpty(config.CloudFlareAccessClientId))
                httpRequestMessage.Headers.Add(Global.ResponseHeaders.CfAccessClientId, config.CloudFlareAccessClientId);
            if (!string.IsNullOrEmpty(config.CloudFlareAccessClientSecret))
                httpRequestMessage.Headers.Add(Global.ResponseHeaders.CfAccessClientSecret, config.CloudFlareAccessClientSecret);

            var response = await httpClient.SendAsync(httpRequestMessage);

            if (response.IsSuccessStatusCode)
            {
                using (var fileStream = new FileStream(fileInfo.FullName, FileMode.CreateNew))
                {
                    await response.Content.CopyToAsync(fileStream);
                    return new FileInfo(fileInfo.FullName);
                }
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        #region Private methods

        /// <summary>Handles the exception.</summary>
        /// <param name="response">The response.</param>
        /// <param name="config">The configuration.</param>
        /// <exception cref="NotFoundException">Resource not found for: {config.RequestUri}</exception>
        private void HandleException(HttpResponseMessage response, ApiConfiguration config)
        {
            _logger.Error($"StatusCode: {response.StatusCode}" +
                          $" - ReasonPhrase: {response.ReasonPhrase}] - Could not get data.\n Response: '{response.Content}' - Url: {config.RequestUri}.");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new NotFoundException($"Resource not found for: {config.RequestUri}");
            }
        }

        private void ConfigureAuthorization(ApiConfiguration config, HttpClient httpClient)
        {
            var byteArray = Encoding.ASCII.GetBytes($"{config.Username}:{config.Password}");
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
        }

        #endregion
    }
}