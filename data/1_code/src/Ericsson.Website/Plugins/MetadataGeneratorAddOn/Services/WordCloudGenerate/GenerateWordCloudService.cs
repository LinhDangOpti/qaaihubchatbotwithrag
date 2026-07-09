using EPiServer.Logging;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs.PopulateWordCloud;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.GstWordCloud;
using HtmlAgilityPack;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Core;
using EPiServer.DataAccess;
using Ericsson.Core;
using Ericsson.Core.Models;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;
using Ericsson.Core.Services.UpdateContentServices;
using Newtonsoft.Json;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.WordCloudGenerate
{
    [ServiceConfiguration(typeof(IGenerateWordCloudService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class GenerateWordCloudService : IGenerateWordCloudService
    {
        private readonly IGstWordCloudService _metadataGeneratorService;

        private readonly ILogger _logManager = LogManager.GetLogger(typeof(MetadataPopulateWordCloudJob));

        private readonly IHttpClientFactory _httpClientFactory;
        private HttpClient _httpClient = null!;

        public GenerateWordCloudService(IGstWordCloudService metadataGeneratorService,
            IHttpClientFactory httpClientFactory)
        {
            _metadataGeneratorService = metadataGeneratorService;
            _httpClientFactory = httpClientFactory;
            PrepareJob();
        }

        public async Task<IList<ContentUpdateMessage>> GenerateWordCloud(IList<UpdateModifiedDateInfo> pagesInfo,
            CancellationToken cancellationToken = default)
        {
            var result = new List<ContentUpdateMessage>();
            try
            {
                var pageTextList =
                    await Task.WhenAll(pagesInfo.Select(m => CreateContentRequest(m.UpdatePage, cancellationToken)));

                var gstPagesRequestData =
                    new List<(UpdateModifiedDateInfo UpdatePageInfo, WordCloudRequestDetail WordCloudRequest)>();
                var pagesInfoShortcut = pagesInfo
                    .Where(page => page.UpdatePage.LinkType != PageShortcutType.Normal).ToList();
                result.AddRange(pagesInfoShortcut.Select(ContentUpdateMessage.ShortcutPage));
                pagesInfo = pagesInfo.Except(pagesInfoShortcut).ToList();
                foreach (var modifiedDateInfo in pagesInfo)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    
                    var wordCloudRequestDetail = pageTextList.FirstOrDefault(page =>
                        page.Id == modifiedDateInfo.UpdatePage.ContentLink.ID.ToString());

                    switch (wordCloudRequestDetail?.HtmlFetchingStatus)
                    {
                        case HtmlFetchingStatus.Ok:
                            gstPagesRequestData.Add((modifiedDateInfo, wordCloudRequestDetail));

                            continue;
                        case HtmlFetchingStatus.None:
                            result.Add(ContentUpdateMessage.NoChanged(modifiedDateInfo, wordCloudRequestDetail.Message));
                            continue;
                        case HtmlFetchingStatus.Error:
                            result.Add(ContentUpdateMessage.Error(modifiedDateInfo, wordCloudRequestDetail.Message));
                            continue;
                        
                        default:
                            result.Add(ContentUpdateMessage.FetchPageError(modifiedDateInfo));
                            continue;
                    }
                }

                var gstPagesResult =
                    await GetGstWordCloudResponse(gstPagesRequestData.Select(m => m.WordCloudRequest).ToList(),
                        cancellationToken);

                foreach (var modifiedPageInfo in gstPagesRequestData.Select(m => m.UpdatePageInfo))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var correspondingGstData = gstPagesResult.FirstOrDefault(gstData =>
                        gstData.Id == modifiedPageInfo.UpdatePage.ContentLink.ID.ToString());

                    if (correspondingGstData != null)
                    {
                        var wordCloud =
                            correspondingGstData.WordsCount?.Take(10).ToList() ?? [];

                        var wordCloudString = JsonConvert.SerializeObject(wordCloud);
                        result.Add(UpdateWordCloud(modifiedPageInfo, wordCloudString));
                    }
                    else
                    {
                        result.Add(ContentUpdateMessage.GstError(modifiedPageInfo));
                    }
                }
            }
            catch (Exception e)
            {
                _logManager.Error("update word cloud error", e);
            }

            return result;
        }

        private async Task<IList<WordCloudResponseModel.WordCloudResponseDetail>> GetGstWordCloudResponse(
            IList<WordCloudRequestDetail> requestDetails, CancellationToken cancellationToken)
        {
            if (!requestDetails.Any())
            {
                return new List<WordCloudResponseModel.WordCloudResponseDetail>();
            }

            var requestLength = 0;
            var result = new List<WordCloudResponseModel.WordCloudResponseDetail>();
            var chunksGstList = new List<WordCloudRequestDetail>();
            var getGstDataJobs = new List<Task>();
            var index = 0;

            async Task GetGstData(IList<WordCloudRequestDetail> request)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!request.Any())
                {
                    return;
                }

                var gstResponseData =
                    await _metadataGeneratorService.GenerateWordCloud(request, cancellationToken);
                if (gstResponseData is IList<WordCloudResponseModel.WordCloudResponseDetail> cloudResponseDetails)
                {
                    result.AddRange(cloudResponseDetails);
                }

                await Task.Delay(200, cancellationToken);
            }

            while (index < requestDetails.Count)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var wordCloudRequestDetail = requestDetails[index];
                index++;
                if (requestLength + wordCloudRequestDetail.Fields.Content_En.Length >=
                    PopulateWordCloudConstants.RequestGstMaxLength)
                {
                    requestLength = 0;
                    getGstDataJobs.Add(GetGstData(chunksGstList.ToList()));
                    chunksGstList.Clear();
                }

                requestLength += wordCloudRequestDetail.Fields.Content_En.Length;
                chunksGstList.Add(wordCloudRequestDetail);
            }

            getGstDataJobs.Add(GetGstData(chunksGstList.ToList()));

            await Task.WhenAll(getGstDataJobs);

            return result;
        }

        private ContentUpdateMessage UpdateWordCloud(UpdateModifiedDateInfo modifiedPageInfo, string wordCloud)
        {
            try
            {
                if (modifiedPageInfo.UpdatePage.WordCloudsDataStr == wordCloud)
                {
                    return ContentUpdateMessage.NoChanged(modifiedPageInfo,
                        "The word cloud remains unchanged from the previous version.");
                }

                if (modifiedPageInfo.UpdatePageIsOutDated())
                {
                    var updateContentService = ServiceLocator.Current.GetInstance<IUpdateContentService>();
                    var updateThoughApiResult = updateContentService.SaveContentPropertiesThoughApiAsync(
                        modifiedPageInfo.UpdatePage.ContentLink,
                        new Dictionary<string, string>()
                        {
                            {nameof(PublicContentPage.WordCloudsDataStr), wordCloud}
                        }, SaveAction.Patch, true).Result;

                    return updateThoughApiResult.Successful
                        ? ContentUpdateMessage.Ok(modifiedPageInfo, "update through api successfully")
                        : ContentUpdateMessage.Error(modifiedPageInfo, "update through api fail");
                }

                var updateResult =
                    modifiedPageInfo.UpdatePage.ModifiedContent(
                        contentPage => contentPage.WordCloudsDataStr = wordCloud, out var errorMessage, true);
                return updateResult
                    ? ContentUpdateMessage.Ok(modifiedPageInfo)
                    : ContentUpdateMessage.Error(modifiedPageInfo, errorMessage);
            }
            catch (Exception e)
            {
                _logManager.Error($"Update word cloud for content {modifiedPageInfo} fail", e);
                return ContentUpdateMessage.Error(modifiedPageInfo, e.Message);
            }
        }

        public async Task<WordCloudRequestDetail> CreateContentRequest(PublicContentPage page,
            CancellationToken cancellationToken)
        {
            var emptyResult = new WordCloudRequestDetail()
            {
                Id = page.ContentLink.ID.ToString(),
                Fields = new WordCloudRequestDetail.FieldsModel()
                {
                    Content_En = string.Empty
                }
            };
            try
            {
                var pageUrl = UrlResolver.Current.GetUrl(page.ContentLink, "en", new VirtualPathArguments()
                {
                    ForceAbsolute = true
                });

                var response = await _httpClient.GetAsync($"{pageUrl}", cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode is HttpStatusCode.Moved or HttpStatusCode.Redirect)
                    {
                        return WordCloudRequestDetail.None(page, $"Page has been redirect [{response.StatusCode}]");
                    }

                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    return WordCloudRequestDetail.Error(page,
                        $"Fetching html error with status code: {response.StatusCode}-{response.ReasonPhrase}");
                }

                var pageContent = await response.Content.ReadAsStringAsync(cancellationToken);
                if (string.IsNullOrWhiteSpace(pageContent))
                {
                    return WordCloudRequestDetail.None(page, $"Page has no text");
                }

                var document = new HtmlDocument();
                document.LoadHtml(pageContent);

                PopulateWordCloudHelper.IgnoresCommonTagFromDocument(document, cancellationToken);

                var text = PopulateWordCloudHelper.GetTextBySelectedTagsFromDocument(document,
                    PopulateWordCloudConstants.SelectNodes);

                if (!string.IsNullOrWhiteSpace(text))
                {
                   return WordCloudRequestDetail.Success(page, text);
                }
            }
            catch (Exception e)
            {
                _logManager.Error($"Get page HTML {page.ContentLink.ID} fail", e);
                return WordCloudRequestDetail.Error(page, $"Get html error: {e.Message}");
            }

            return emptyResult;
        }

        private void PrepareJob()
        {
            var hostEnvironment = ServiceLocator.Current.GetInstance<IHostEnvironment>();
            _httpClient = hostEnvironment.IsDevelopment()
                ? new HttpClient(new HttpClientHandler()
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                })
                : _httpClientFactory.CreateClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                Global.EricssonDefaultAgent);
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
        }
    }
}