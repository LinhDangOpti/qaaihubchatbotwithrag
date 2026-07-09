using AutoMapper;
using EPiServer.Framework.Localization;
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Business;

namespace Ericsson.Core.Services.Implementations
{
    public class BusinessPortalFeedService : IBusinessPortalFeedService
    {
        private readonly IHttpClientHelper<Ebiz> _httpClient;
        private readonly IWebsiteLogger _logger;
        private readonly ISettingRepository _settingRepository;
        private readonly LocalizationService _localizationService;
        private readonly IMapper _mapper;
        private readonly EbusinessConfiguration _ebizConfiguration;

        public BusinessPortalFeedService(
            IHttpClientHelper<Ebiz> httpClient,
            IWebsiteLogger logger,
            ISettingRepository settingRepository,
            LocalizationService localizationService,
            EbusinessConfiguration ebizConfiguration,
            IMapper mapper)
        {
            _httpClient = httpClient;
            _logger = logger;
            _settingRepository = settingRepository;
            _localizationService = localizationService;
            _ebizConfiguration = ebizConfiguration;
            _mapper = mapper;
        }

        public async Task<CommunitiesFeedSharepointSites> GetMyCommunitiesFeedAsync(GetMyCommunitiesFeedInput input)
        {
            var emailAddress = BusinessPortalApiHelper.EncryptForUri(input.InternalEmail, _ebizConfiguration.EncryptionKey);

            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.CommunitiesFeed);
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, emailAddress);

            var communitySites = await _httpClient.Get<IList<CommunitySiteResponseModel>>(apiConfig);
            if (communitySites?.Count > 0)
            {
                var data = new CommunitiesFeedSharepointSites
                {
                    Sites = communitySites.Select(x => new ExtranetSite
                    {
                        Id = x.Id,
                        SiteName = x.Title,
                        SiteUrl = x.WebUrl,
                        IsRead = x.IsRead
                    }).ToList(),
                };


                return data;
            }

            return null;
        }

        public async Task<IList<ExtranetSitesDocsResponseModel>> GetMyCommunitiesSiteDocumentsAsync(
            GetMyCommunitiesFeedSiteDocsInput input)
        {
            var documentApiData = new
            {
                SPOToken = input.SpoToken,
                SiteUrl = input.SiteUrls,
            };
            var extranetSiteDocInfoApiResponse = await _httpClient.Post<object, string>(
                BusinessPortalApiHelper.GetApiConfiguration(ApiServices.ExtranetSitesDocInfo), documentApiData);
            try
            {
                var response =
                    JsonConvert.DeserializeObject<ExtranetSitesDocInfoResponseModel>(
                        extranetSiteDocInfoApiResponse);
                var siteWithDocs =
                    JsonConvert.DeserializeObject<IList<ExtranetSitesDocsResponseModel>>(response.Message);
                return siteWithDocs;
            }
            catch (JsonReaderException)
            {
                _logger.Error($"response: {extranetSiteDocInfoApiResponse}; request body: {documentApiData}.");
                return new List<ExtranetSitesDocsResponseModel>();
            }
        }

        public async Task<List<UserPortalProfile>> GetUserPortalProfilesAsync(string userSignum)
        {
            var accounts = new List<UserPortalProfile>();
            var userProfileApiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.UserProfile);
            userProfileApiConfig.RequestUri = _ebizConfiguration.BuildAccountDetailsEndpoint(BusinessPortalApiHelper.EncryptForUri(userSignum, _ebizConfiguration.EncryptionKey));

            try
            {
                accounts = (await _httpClient.Get<List<UserPortalProfile>>(userProfileApiConfig)) ?? new List<UserPortalProfile>();
            }
            catch (Exception e)
            {
                _logger.Error($"eBusinessPortal:userProfile API is down. signum: '{userSignum}'. Message: {e.Message}");
            }

            if (accounts.Count > 0)
            {
                return accounts;
            }

            // #6884 - call another api to get user profile when account details api returns no data.
            var idmApiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.UserProfileFromIdm);
            idmApiConfig.RequestUri =
                _ebizConfiguration.BuildGetAccountDetailsForNewIDMUserOnBoardEndpoint(
                    BusinessPortalApiHelper.EncryptForUri(userSignum, _ebizConfiguration.EncryptionKey));

            try
            {
                accounts = (await _httpClient.Get<List<UserPortalProfile>>(idmApiConfig)) ?? [];
            }
            catch (Exception)
            {
                throw new ApiGatewayDownException("Having trouble contacting UserProfileFromIdm api.");
            }

            return accounts;
        }

        public async Task<EcdCustomerProfile> MapCustomerEcdCompanyAsync(string userSignum)
        {
            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.EcdUserProfile);
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, BusinessPortalApiHelper.EncryptForUri(userSignum, _ebizConfiguration.EncryptionKey));
            try
            {
                var result = await _httpClient.Get<object>(apiConfig) as JObject;
                if (result == null || result.Count == 0)
                {
                    return null;
                }

                var profile = JsonConvert.DeserializeObject<EcdCustomerProfile>(result["result"].ToString());
                return profile;
            }
            catch (Exception e)
            {
                _logger.Error($"Cannot get ECD account for user : {userSignum}. Message: {e.Message}");
                return null;
            }
        }

        public async Task<object> UpdateEcdCountryCompanyAsync(UpdateEcdCountryCompanyInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            try
            {
                var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.UpdateEcdCountryCompany);
                apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, BusinessPortalApiHelper.EncryptForUri(input.UserSignum, _ebizConfiguration.EncryptionKey));
                return await _httpClient.Get<object>(apiConfig);
            }
            catch (Exception e)
            {
                _logger.Error($"Could not update extranet ECD for user : {input.UserSignum}. Message: {e.Message}");
                return null;
            }
        }

        public async Task<InsertChatbotLogResponse> InsertChatbotLogAsync(ChatbotLogInput input)
        {
            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.InsertChatbotLog);
            try
            {
                var response = await _httpClient.Post<object, InsertChatbotLogResponse>(apiConfig, new { input.Signum });
                if (!response.Success)
                {
                    _logger.Error($"Some errors occurred when call InsertChatbotLog api: signum: {input.Signum}. Message: {response.ErrorMessage}.");
                }

                return response;
            }
            catch (Exception e)
            {
                _logger.Error(e, $"Some errors occurred when call InsertChatbotLog api: signum: {input.Signum}.");
            }

            return new InsertChatbotLogResponse { Success = false };
        }

        public async Task<GetMyToolsReadModel> GetMyToolsAsync(string signum)
        {
            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.ApplicationListFeed);
            var eBusinessEncryptionKey = _ebizConfiguration.EncryptionKey;
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, BusinessPortalApiHelper.EncryptForUri(signum, eBusinessEncryptionKey));
            var result = new GetMyToolsReadModel();
            try
            {
                var response = await _httpClient.Get<GetMyToolsResponse>(apiConfig);
                if (response != null)
                {
                    if (response.LastVisitedApplicationData != null)
                    {
                        var appNameTask = BusinessPortalApiHelper.DecryptAsync(response.LastVisitedApplicationData.ApplicationName, eBusinessEncryptionKey);
                        var appShortNameTask = BusinessPortalApiHelper.DecryptAsync(response.LastVisitedApplicationData.ApplicationShortName, eBusinessEncryptionKey);
                        var appUrlTask = BusinessPortalApiHelper.DecryptAsync(response.LastVisitedApplicationData.ApplicationUrl, eBusinessEncryptionKey);
                        response.LastVisitedApplicationData.ApplicationName = await appNameTask;
                        response.LastVisitedApplicationData.ApplicationShortName = await appShortNameTask;
                        response.LastVisitedApplicationData.ApplicationUrl = await appUrlTask;
                    }
                }
                result = _mapper.Map<GetMyToolsReadModel>(response);
            }
            catch (Exception e)
            {
                _logger.Error(
                    e,
                    $"Having trouble contacting this api: {apiConfig.RequestUri};" +
                    $"signum: {signum}.");
            }

            // Get the manage application list link and insert to top of the list
            var siteSettings = _settingRepository.SiteSettings;
            if (!string.IsNullOrWhiteSpace(siteSettings?.ManageApplicationLink))
            {
                result.ToolList.Insert(0, new MyToolReadModel
                {
                    LinkTitle = _localizationService.GetString("/topnavigation/labels/manageapplication"),
                    Link = siteSettings.ManageApplicationLink
                });
            }

            return result;
        }

        public async Task<List<Core.WebApi.Models.Service.Application>> GetAllApplicationList()
        {
            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.AllApplications);
            apiConfig.RequestUri = apiConfig.BaseAddress;
            
            var data = await _httpClient.Get<Core.WebApi.Models.Service.Application[]>(apiConfig);

            return data.ToList();
        }
    }
}
