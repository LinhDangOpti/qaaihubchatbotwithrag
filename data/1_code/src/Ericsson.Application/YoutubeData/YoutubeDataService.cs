using EPiServer.Web;
using Ericsson.Application.Contracts.YoutubeData;
using Ericsson.Configuration;
using Ericsson.Core;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.WebUtilities;
using System.Configuration;
using System.Text.Json;
namespace Ericsson.Application.YoutubeData
{
    public class YoutubeDataService(YoutubeApiSection youtubeApiSection, IHttpClientFactory httpClientFactory, IWebsiteLogger logger) : IYoutubeDataService
    {
        private const int NumberOfVideosPerRequest = 50;
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public async Task<YoutubeVideoDataResult> FetchVideoMetadataAsync(List<string> youtubeIds)
        {
            try
            {
                ValidateConfiguration();
                var result = new YoutubeVideoDataResult();
                if (youtubeIds.Count == 0)
                {
                    logger.Error("No YouTube IDs provided for fetching metadata");
                    return result;
                }
                var client = httpClientFactory.CreateClient(Global.GlobalHttpClientName);
                client.DefaultRequestHeaders.Referrer = new Uri("https://www.ericsson.com/");

                foreach (var batch in youtubeIds.Chunk(NumberOfVideosPerRequest))
                {
                    var videoIds = string.Join(",", batch);

                    var response = await FetchVideoResponseAsync(client, videoIds);

                    if (response?.Items == null || response.Items.Count == 0)
                    {
                        continue;
                    }

                    result.SuccessfulResults.AddRange(response.Items);
                }
                return result;
            }
            catch (ConfigurationErrorsException e)
            {
                logger.Error(e.Message);
                return new YoutubeVideoDataResult();
            }
            catch (Exception e)
            {
                logger.Error(e, "An error occurred while fetching YouTube metadata");
                return new YoutubeVideoDataResult()    
                {
                    FailedVideoIds = youtubeIds
                };
            }       
            //Local Functions
            void ValidateConfiguration()
            {
                if (string.IsNullOrEmpty(youtubeApiSection?.ApiKey) ||
                    string.IsNullOrEmpty(youtubeApiSection?.Endpoint) ||
                    string.IsNullOrEmpty(youtubeApiSection?.Part))
                {
                    throw new ConfigurationErrorsException("YouTube API configuration is missing");
                }
            }
        }

        private async Task<YoutubeApiResponse> FetchVideoResponseAsync(HttpClient client, string videoIds)
        {
            var url = BuildApiUrl(videoIds);
            var response = await client.GetAsync(url);

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            
            if (string.IsNullOrEmpty(content))
            {
                logger.Error($"Empty response content from YouTube API for video IDs: {videoIds}");
                return null;
            }
            
            try
            {
                return JsonSerializer.Deserialize<YoutubeApiResponse>(content, JsonOptions);
            }
            catch (JsonException ex)
            {
                logger.Error($"Failed to deserialize YouTube API response for video IDs: {videoIds}. Error: {ex.Message}");
                return null;
            }
            
            //Local functions
            string BuildApiUrl(string ids)
            {
                var baseUrl = youtubeApiSection.Endpoint;

                var queryParams = new Dictionary<string, string>
                {
                    {
                        "id", ids
                    },
                    {
                        "key", youtubeApiSection.ApiKey
                    },
                    {
                        "part", youtubeApiSection.Part
                    }
                };

                return QueryHelpers.AddQueryString(baseUrl, queryParams);
            }
        }
    }
}