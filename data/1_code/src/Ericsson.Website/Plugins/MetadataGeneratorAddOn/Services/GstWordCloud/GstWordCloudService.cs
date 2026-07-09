using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using static Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.WordCloudResponseModel;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.GstWordCloud
{
    [ServiceConfiguration(typeof(IGstWordCloudService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class MetadataGeneratorService : IGstWordCloudService
    {
        private readonly HttpClient _httpClient;
        private readonly MetadataSettingModel _metadataSettingModel;

        private readonly ILogger _logger = LogManager.GetLogger(typeof(MetadataGeneratorService));

        public MetadataGeneratorService(IHttpClientFactory httpClientFactory,
            IMetadataSettingService metadataSettingService)
        {
            _httpClient = httpClientFactory.CreateClient("gst-client");
            _httpClient.Timeout = TimeSpan.FromSeconds(120);
            _metadataSettingModel = metadataSettingService.GetSettingModel() ??
                                    throw new Exception(
                                        "No Config found, Please set up your config (/metadataConfiguration/Index) ");
        }

        //request : [{"id": "myDocId","fields": {"content_en": "<html></html>"}}]
        public async Task<object> GenerateWordCloud(IList<WordCloudRequestDetail> request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (request == null)
                {
                    return null;
                }

                {
                    PrepareDefaultHeader();
                    foreach (var wordCloudRequestDetail in request)
                    {
                        wordCloudRequestDetail.Fields.Content_En =
                            FormatInput(wordCloudRequestDetail.Fields.Content_En);
                    }

                    var requestBody = new StringContent(JsonConvert.SerializeObject(request,
                        new JsonSerializerSettings()
                        {
                            ContractResolver = new CamelCasePropertyNamesContractResolver()
                        }), Encoding.UTF8, "application/json");

                    //var response = await _httpClient.PostAsJsonAsync(_metadataSettingModel.WordCloudApi, request);
                    var response = await _httpClient.PostAsync(_metadataSettingModel.WordCloudApi, requestBody,
                        cancellationToken);
                    response.EnsureSuccessStatusCode();
                    var responseString = await response.Content.ReadAsStringAsync(cancellationToken);

                    return JsonConvert.DeserializeObject<IList<WordCloudResponseDetail>>(responseString);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(
                    $"Metadata Plugin Error {string.Join(" ", request?.Select(m => m.Id) ?? new List<string>())}", ex);
                return null;
            }
        }

        private string FormatInput(string htmlText)
        {
            htmlText = htmlText.Replace("?", ".");
            var convertBytes = Encoding.Convert(Encoding.Unicode, Encoding.ASCII, Encoding.Unicode.GetBytes(htmlText));
            var stringResult = Encoding.UTF8.GetString(convertBytes);
            var words = stringResult.Split(" ").Select(m => m.Trim())
                .Where(m => !m.Contains("?")).ToList();

            if (_metadataSettingModel.MappingDictionary?.Any() != true)
            {
                return string.Join(" ", words);
            }

            var separators = new List<string>()
            {
                ".", "?", "!", ","
            };

            foreach (var mapping in _metadataSettingModel.MappingDictionary.Where(
                         m => !string.IsNullOrWhiteSpace(m.Key)))
            {
                for (var i = 0; i < words.Count; i++)
                {
                    words[i] = words[i].Replace(mapping.Key, mapping.Value, _metadataSettingModel.IgnoreUpperCase,
                        CultureInfo.InvariantCulture);
                }
            }

            return string.Join(" ", words);
        }

        private void PrepareDefaultHeader()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add(Global.ResponseHeaders.CfAccessClientId, _metadataSettingModel.ClientId);
            _httpClient.DefaultRequestHeaders.Add(Global.ResponseHeaders.CfAccessClientSecret, _metadataSettingModel.ClientSecret);
        }
    }
}