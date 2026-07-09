using Azure.Core;
using EPiServer.Core;
using EPiServer.Web;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations.Caching
{
    public sealed class CfCacheService : ICfCacheService
    {
        private const string ExceptionErrorMessage = "Error when contacting CF api.";
        private const int URL_PER_API_LIMIT = 500;
        private const int API_PER_MINUTE_LIMIT = 1200;

        private readonly CloudflareConfiguration _configuration;
        private readonly IWebsiteLogger _logger;
        private readonly ICdnImageResizer _cdnImageResizer;
        private readonly ISiteDefinitionResolver _siteDefinitionResolver;
        private readonly IMarketTagPageRepository _marketTagPageRepository;
        private readonly IHttpClientFactory _httpClientFactory;

        public CfCacheService(
            CloudflareConfiguration configuration,
            IWebsiteLogger logger,
            ICdnImageResizer cdnImageResizer,
            ISiteDefinitionResolver siteDefinitionResolver,
            IMarketTagPageRepository marketTagPageRepository, 
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _logger = logger;
            _cdnImageResizer = cdnImageResizer;
            _siteDefinitionResolver = siteDefinitionResolver;
            _marketTagPageRepository = marketTagPageRepository;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<CfCachePurgeResult> PurgeAsync(ISet<string> valueSet, CachedContentType cachedContentType)
        {
            if (valueSet == null || valueSet.Count == 0)
            {
                return new CfCachePurgeResult { Success = true };
            }

            List<Task<CfCachePurgeResult>> tasks = new();
            object requestBody = null;

            switch (cachedContentType)
            {
                case CachedContentType.Hosts: requestBody = new { hosts = valueSet }; break;
                case CachedContentType.Tags: requestBody = new { tags = valueSet }; break;
                case CachedContentType.Prefixes: requestBody = new { prefixes = valueSet }; break;
            }

            foreach (var zone in _configuration.Zones)
            {
                Task<CfCachePurgeResult> sendRequestTask = SendPurgeRequestAsync(CreatePurgeRequest(zone.Value, requestBody));
                tasks.Add(sendRequestTask);
            }

            CfCachePurgeResult[] apiResults;
            try
            {
                apiResults = await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ExceptionErrorMessage);
                return ExceptionResult();
            }

            CfCachePurgeResult result = new()
            {
                Success = apiResults.All(x => x.Success),
                Errors = apiResults.Aggregate(new List<CfCachePurgeError>(), (prev, curr) =>
                {
                    prev.AddRange(curr.Errors);
                    return prev;
                }),
            };

            if (!result.Success)
            {
                _logger.Error(JsonConvert.SerializeObject(result.Errors));
            }

            return result;
        }

        private static CfCachePurgeResult ExceptionResult()
        {
            return new CfCachePurgeResult
            {
                Success = false,
                Errors = new List<CfCachePurgeError> {
                    new CfCachePurgeError { Code = -111, Message = ExceptionErrorMessage },
                },
            };
        }

        public async Task<CfCachePurgeResult> PurgeUrlsAsync(ISet<CfUri> absoluteUrls)
        {
            if (absoluteUrls?.Any() != true)
            {
                return new CfCachePurgeResult { Success = true };
            }

            _logger.Information($"About to delete {absoluteUrls.Count} urls");
            List<Task<CfCachePurgeResult>> sendPurgeRequestTasks = new();
            Dictionary<string, List<string>> urlGrouppedByHostnames = absoluteUrls
                .GroupBy(x => x.Uri.Host)
                .ToDictionary(g => g.Key, g => g.Select(x => _cdnImageResizer.GetOriginalUri(x).AbsoluteUri).ToList());
            foreach (var cfZone in _configuration.Zones)
            {
                string hostname = cfZone.Key;
                if (!urlGrouppedByHostnames.ContainsKey(hostname))
                {
                    _logger.Information($"No urls found for current zone: {hostname}.");
                    continue;
                }


                List<string> urlsOfThisHost = urlGrouppedByHostnames[hostname];
                _logger.Information($"Processing cf zone: {hostname}. Number of urls in this zone: {urlsOfThisHost.Count}.");

                // Get markets that need to be purged
                SiteDefinition siteDefinitionOfThisHost = _siteDefinitionResolver.GetByHostname(hostname, true);
                List<ContentReference> marketTagPageRefs = _marketTagPageRepository.GetAllMarketsByStartPage(siteDefinitionOfThisHost.StartPage)
                    .Select(x => x.ContentLink)
                    .ToList();
                ContentReference siteSpecificMarket = _marketTagPageRepository.GetSiteSpecificMarket(siteDefinitionOfThisHost.StartPage);
                if (!ContentReference.IsNullOrEmpty(siteSpecificMarket))
                {
                    marketTagPageRefs.Add(siteSpecificMarket);
                }
                _logger.Information($"Current zone: {hostname}. Market count: {marketTagPageRefs.Count}.");

                List<object> purgeRecords = new();
                foreach (string url in urlsOfThisHost)
                {
                    // purge version with no UserMarket cookie
                    purgeRecords.Add(new { url });

                    // purge versions with UserMarket cookie
                    foreach (ContentReference marketTagPageRef in marketTagPageRefs)
                    {
                        purgeRecords.Add(new { url, headers = new { cookie = $"UserMarket={marketTagPageRef.ID}" } });
                    }
                }

                // Split purge url array into smaller chunks because of CF's limitation
                foreach (object[] chunk in purgeRecords.Chunk(URL_PER_API_LIMIT))
                {
                    Task<CfCachePurgeResult> sendRequestTask = SendPurgeRequestAsync(CreatePurgeRequest(cfZone.Value, new
                    {
                        files = chunk,
                    }));
                    sendPurgeRequestTasks.Add(sendRequestTask);
                }
            }

            CfCachePurgeResult[] apiResults;
            try
            {
                _logger.Information($"Chunk count: {sendPurgeRequestTasks.Count}.");
                apiResults = await Task.WhenAll(sendPurgeRequestTasks);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ExceptionErrorMessage);
                return ExceptionResult();
            }

            CfCachePurgeResult result = new()
            {
                Success = apiResults.All(x => x.Success),
                Errors = apiResults.Aggregate(new List<CfCachePurgeError>(), (prev, curr) =>
                {
                    prev.AddRange(curr.Errors);
                    return prev;
                }),
            };

            if (!result.Success)
            {
                _logger.Error(JsonConvert.SerializeObject(result.Errors));
            }

            return result;
        }

        public async Task<CfCachePurgeResult> PurgeEverythingAsync()
        {
            List<Task<CfCachePurgeResult>> tasks = new();
            foreach (var zone in _configuration.Zones)
            {
                var sendRequestTask = SendPurgeRequestAsync(CreatePurgeRequest(zone.Value, new { purge_everything = true }));
                tasks.Add(sendRequestTask);
            }

            CfCachePurgeResult[] apiResults;
            try
            {
                apiResults = await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ExceptionErrorMessage);
                return ExceptionResult();
            }

            CfCachePurgeResult result = new()
            {
                Success = apiResults.All(x => x.Success),
                Errors = apiResults.Aggregate(new List<CfCachePurgeError>(), (prev, curr) =>
                {
                    prev.AddRange(curr.Errors);
                    return prev;
                }),
            };

            if (!result.Success)
            {
                _logger.Error(JsonConvert.SerializeObject(result.Errors));
            }

            return result;
        }

        /// <summary>
        /// Create a new instance of <see cref="HttpRequestMessage"/> with required settings.
        /// </summary>
        /// <returns></returns>
        private HttpRequestMessage CreatePurgeRequest(string zoneId, object requestBody)
        {
            HttpRequestMessage request = new(HttpMethod.Post, new Uri($"https://api.cloudflare.com/client/v4/zones/{zoneId}/purge_cache"))
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json"),
            };
            request.Headers.Add(HttpHeader.Names.Authorization, "Bearer " + _configuration.Token);
            return request;
        }

        /// <summary>
        /// Send request to cf and normalize response.
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private async Task<CfCachePurgeResult> SendPurgeRequestAsync(HttpRequestMessage message)
        {
            CfCachePurgeResult result = new() { Success = true };
            using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
            HttpResponseMessage response = await httpClient.SendAsync(message);
            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add(new CfCachePurgeError { Code = -112, Message = $"Cf did not process this request. '{await response.RequestMessage.Content.ReadAsStringAsync()}'." });
                result.Success = false;
            }

            CfCachePurgeApiResult apiResult = await response.Content.ReadAsync<CfCachePurgeApiResult>();
            if (!apiResult.Success)
            {
                result.Errors.AddRange(apiResult.Errors);
                result.Success = false;
            }

            return result;
        }
    }
}
