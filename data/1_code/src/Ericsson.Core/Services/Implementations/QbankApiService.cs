#nullable enable
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.QbankApiServices;
using Newtonsoft.Json;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Interfaces;
using QBankApi.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations
{
    public class QbankApiService : IQbankApiService
    {
        private readonly IWebsiteLogger _logger;
        private readonly IApi _qbankApi;
        private readonly QbankApiServiceConfiguration _configuration;

        public QbankApiService(
            IWebsiteLogger logger,
            IApi qbankApi,
            QbankApiServiceConfiguration configuration)
        {
            this._logger = logger;
            this._qbankApi = qbankApi;
            this._configuration = configuration;
        }

        /// <summary>
        /// Get geometries information from qbank api. This method never returns null.
        /// </summary>
        /// <param name="qbankMediaId"></param>
        /// <returns></returns>
        public async Task<List<GeometryInfoResponse>> GetGeometriesAsync(int qbankMediaId)
        {
            try
            {
                var response = await _qbankApi.QbankApi.Client.ExecuteAsync(
                    new RestSharp.RestRequest(
                        new Uri(string.Format(_configuration.GeometriesEndpoint, qbankMediaId),
                        UriKind.RelativeOrAbsolute)));
                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    _logger.Warning($"StatusCode: {response.StatusCode} - ReasonPhrase: {response.ErrorMessage}] - Could not get geometries for qbank media id '{qbankMediaId}'.\n{response.Content}");
                    return new List<GeometryInfoResponse>();
                }

                List<GeometryInfoResponse>? qbankGeometries = JsonConvert.DeserializeObject<List<GeometryInfoResponse>>(response.Content);
                if (qbankGeometries == null)
                {
                    return new List<GeometryInfoResponse>();
                }

                foreach (GeometryInfoResponse geometry in qbankGeometries)
                {
                    List<GeometryDefinitionMediaResponse> medias = geometry.Definitions.Medias
                        .Select(x => JsonConvert.DeserializeObject<GeometryDefinitionMediaResponse>(x))
                        .OfType<GeometryDefinitionMediaResponse>()
                        .ToList();

                    HashSet<string> imageUrls = new();
                    foreach (GeometryDefinitionMediaResponse hotspotMediaInfo in medias)
                    {
                        switch (hotspotMediaInfo.Class)
                        {
                            case MediaType.Image:
                                {
                                    // Get public url of the qbank media which is used inside hotspots
                                    MediaResponse? media = GetQbankMedia(hotspotMediaInfo.MediaId);
                                    if (media != null)
                                    {
                                        string? publicUrl = GetPublicUrl(media);
                                        if (!string.IsNullOrEmpty(publicUrl))
                                        {
                                            imageUrls.Add(publicUrl);
                                        }
                                    }

                                    break;
                                }

                            case MediaType.Video:
                                {
                                    MediaResponse? media = GetQbankMedia(hotspotMediaInfo.MediaId);
                                    if (media != null)
                                    {
                                        geometry.Definitions.KalturaVideoId = media.GetKalturaInfo()?.KalturaId;
                                    }

                                    break;
                                }

                            default:
                                _logger.Error($"Unhandled media type:'{hotspotMediaInfo.Class}'.");
                                break;
                        }
                    }

                    // assign it to Medias prop
                    geometry.Definitions.Medias = imageUrls;
                }

                return qbankGeometries;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Could not get geometries info for qbank media id '{qbankMediaId}'.");
                return new List<GeometryInfoResponse>();
            }
        }

        public string? GetPublicUrl(MediaResponse media)
        {
            DeploymentFile remoteFile = media.GetRemoteFile();
            if (remoteFile == null)
            {
                return null;
            }

            DeploymentSiteResponse? remoteServer = _qbankApi.QbankApi.Deployment
                .ListSites()
                .Where(x => x.Id == remoteFile.DeploymentSiteId)
                .FirstOrDefault();
            if (remoteServer == null)
            {
                return null;
            }

            return remoteServer.Viewserver?.TrimEnd('/') + '/' + remoteServer.Viewpath?.TrimStart('/') + remoteFile.RemoteFile;
        }

        public MediaResponse? GetQbankMedia(int qbankMediaId)
        {
            try
            {
                MediaResponse mediaResponse = _qbankApi.QbankApi.Media.RetrieveMedia(qbankMediaId);
                return mediaResponse;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Could not get media for this qbank media id: '{qbankMediaId}'.");
                return null;
            }
        }
    }
}
