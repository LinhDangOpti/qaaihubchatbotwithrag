using Ericsson.Core.Exceptions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Newtonsoft.Json;
using Polly;
using Polly.Registry;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Ericsson.Configuration;

namespace Ericsson.Core.WebApi.Helpers
{
    public class HttpClientHelper<TClientType> : IHttpClientHelper<TClientType> where TClientType : BaseClientType
    {
        private readonly IApiClient<TClientType> _apiClient;
        private readonly IWebsiteLogger _logger;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _defaultApiGatewayPolicy;
        private readonly IHttpClientFactory _httpClientFactory; 
        private readonly GeneralConfiguration _generalConfiguration;

        public HttpClientHelper(IApiClient<TClientType> apiClient, IWebsiteLogger logger,
            IReadOnlyPolicyRegistry<string> policyRegistry, IHttpClientFactory httpClientFactory, 
            GeneralConfiguration generalConfiguration)
        {
            _apiClient = apiClient;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _generalConfiguration = generalConfiguration;

            _defaultApiGatewayPolicy = policyRegistry.Get<AsyncRetryPolicy<HttpResponseMessage>>(Global.PollyStrategies.ApiGatewayResilienceStrategy);
        }

        public async Task<TResult> Get<TResult>(ApiConfiguration config)
        {
            var context = CreatePollyContext(nameof(Get), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, config.RequestUri);
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, "application/json");

                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<TResult>(jsonData);
                return result;
            }
            else if (response.StatusCode == HttpStatusCode.NotFound && config.Allow404)
            {
                return default(TResult);
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task<T> Post<T>(ApiConfiguration config, T data)
        {
            var context = CreatePollyContext(nameof(Post), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, config.RequestUri) { Content = content };
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, "application/json");
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<T>(jsonData);
                return result;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task<string> PostAsXml<T>(ApiConfiguration config, string xmlText)
        {
            var context = CreatePollyContext(nameof(PostAsXml), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var mediaType = string.IsNullOrEmpty(config.MediaType) ? "application/xml" : config.MediaType;

                var httpContent = new StringContent(xmlText, Encoding.UTF8, mediaType);
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, config.RequestUri) { Content = httpContent };

                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, mediaType);
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task<string> PostAsJson<T>(ApiConfiguration config, string jsonText)
        {
            var context = CreatePollyContext(nameof(PostAsJson), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var content = new StringContent(jsonText, Encoding.UTF8, "application/json");
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, config.RequestUri) { Content = content };
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, "application/json");
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task<TOutput> Post<TInput, TOutput>(ApiConfiguration config, TInput data)
        {
            var context = CreatePollyContext(nameof(Post), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var settings = new JsonSerializerSettings 
                { 
                    NullValueHandling = NullValueHandling.Ignore 
                };
                var json = JsonConvert.SerializeObject(data, settings);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, config.RequestUri) { Content = content };
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, "application/json");
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<TOutput>(jsonData);
                return result;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task<T> Put<T>(ApiConfiguration config, T data)
        {
            var context = CreatePollyContext(nameof(Put), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);

            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Put, config.RequestUri) { Content = content };
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, "application/json");
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<T>(jsonData);
                return result;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task Delete(ApiConfiguration config)
        {
            var context = CreatePollyContext(nameof(Delete), config);

            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, config.RequestUri);
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config, "application/json");
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                return;
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        public async Task<FileInfo> Download(ApiConfiguration config, FileInfo fileInfo)
        {
            var context = CreatePollyContext(nameof(Download), config);
            
            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            
            var response = await _defaultApiGatewayPolicy.ExecuteAsync(async ctx =>
            {
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, config.RequestUri);
                httpRequestMessage = await _apiClient.ConfigureMessage(httpRequestMessage, config);
                return await httpClient.SendAsync(httpRequestMessage);
            }, context);

            if (response.IsSuccessStatusCode)
            {
                using (var fileStream = new FileStream(fileInfo.FullName, FileMode.CreateNew))
                {
                    await response.Content.CopyToAsync(fileStream);
                    return fileInfo;
                }
            }

            HandleException(response, config);
            throw new Exception($"{response.StatusCode} - {response.ReasonPhrase}");
        }

        /// <summary>Handles the exception.</summary>
        /// <param name="response">The response.</param>
        /// <param name="config">The configuration.</param>
        /// <exception cref="NotFoundException">Resource not found for: {config.RequestUri}</exception>
        private void HandleException(HttpResponseMessage response, ApiConfiguration config)
        {
            _logger.Error($"Provider: {_apiClient.GetType().Name} - StatusCode: {response.StatusCode}" +
                          $" - ReasonPhrase: {response.ReasonPhrase}] - Could not get data.\n{response.Content} - Url: {config.RequestUri}");
            switch (response.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    throw new UnauthorizedAccessException($"[{(int)response.StatusCode}-{response.ReasonPhrase}]Invalid identity detected. Please verify your configuration.");
                case HttpStatusCode.NotFound:
                    throw new NotFoundException($"Resource not found for: {config.RequestUri}");
            }
        }

        /// <summary>Creates the polly context.</summary>
        /// <param name="method">The method.</param>
        /// <param name="config">The configuration.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        private Context CreatePollyContext(string method, ApiConfiguration config)
        {
            var context = new Context($"{GetType().Name}.{method}-{Guid.NewGuid()}",
                new Dictionary<string, object>
                {
                    { PollyConstants.ApiClient, _apiClient },
                    { PollyConstants.ApiConfiguration, config },
                    { PollyConstants.Logger, _logger }
                });
            return context;
        }
    }
}
