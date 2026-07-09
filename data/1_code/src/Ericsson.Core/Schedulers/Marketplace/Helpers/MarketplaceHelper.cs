using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Security;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.Marketplace.Models.DataModels;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.Marketplace.Helpers
{
    public class MarketplaceHelper : IMarketplaceHelper
    {
        private readonly IHttpClientHelper<WebApi.ClientTypes.Marketplace> _httpClientHelper;
        private readonly IContentRepository _contentRepository;
        private readonly MarketplaceConfiguration _marketplaceConfiguration;

        public MarketplaceHelper(IHttpClientHelper<WebApi.ClientTypes.Marketplace> httpClientHelper, 
            IContentRepository contentRepository,
            MarketplaceConfiguration marketplaceConfiguration)
        {
            _httpClientHelper = httpClientHelper;
            _contentRepository = contentRepository;
            _marketplaceConfiguration = marketplaceConfiguration;
        }

        #region Public methods

        public async Task<PartnerListResponse> ReadPartnerList(DateTime updatedFrom, int currentPage, int itemsPerPage)
        {
            var apiConfig = GetApiConfiguration(ApiServices.MarketplacePartnerListApi);
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, updatedFrom.ToString("s") + "Z", currentPage, itemsPerPage);
            return await _httpClientHelper.Get<PartnerListResponse>(apiConfig);
        }

        public async Task<MarketplaceProductListResponse> ReadProductList(DateTime updatedFrom, int currentPage, int itemsPerPage)
        {
            var apiConfig = GetApiConfiguration(ApiServices.MarketplaceProductListApi);
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, updatedFrom.ToString("s"), currentPage, itemsPerPage);
            return await _httpClientHelper.Get<MarketplaceProductListResponse>(apiConfig);
        }

        public async Task<MarketplaceCategoryListResponse> ReadCategoryList(DateTime updatedFrom, int currentPage, int itemsPerPage)
        {
            var apiConfig = GetApiConfiguration(ApiServices.MarketplaceCategoryListApi);
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, updatedFrom.ToString("s"), currentPage, itemsPerPage);
            return await _httpClientHelper.Get<MarketplaceCategoryListResponse>(apiConfig);
        }

        public async Task<MarketplaceRequestQuoteOutput> SendRequestQuoteAsync(MarketplaceRequestQuoteInput input)
        {
            var apiConfiguration = GetApiConfiguration(ApiServices.MarketplaceSendRequestQuoteApi);
            apiConfiguration.RequestUri = apiConfiguration.BaseAddress;
            var response = await _httpClientHelper.PostAsJson<MarketplaceRequestQuoteOutput>(apiConfiguration, JsonConvert.SerializeObject(input));
            
            return !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<MarketplaceRequestQuoteOutput>(response) : null;
        }

        public string CreateChecksumFromObject<T>(T obj)
        {
            var hash = string.Empty;

            using (var md5 = MD5.Create())
            {
                var inputString = JsonConvert.SerializeObject(obj);
                hash = BitConverter.ToString(
                    md5.ComputeHash(Encoding.UTF8.GetBytes(inputString))
                ).Replace("-", string.Empty);
            }

            return hash;
        }

        public ContentReference CreatePlaceholderContainerPage(PageReference parentPage, string pageName)
        {
            var placeholderPages = _contentRepository.GetChildren<PlaceholderPage>(parentPage).ToList();

            if (placeholderPages.Exists(i => i.Name.Equals(pageName)))
            {
                return placeholderPages.FirstOrDefault(i => i.Name.Equals(pageName))?.ContentLink;
            }

            var placeHolderPage = _contentRepository.GetDefault<PlaceholderPage>(parentPage);

            var writablePage = placeHolderPage.CreateWritableClone();

            writablePage.PageName = writablePage.Name = pageName;
            writablePage["PageCreated"] = DateTime.Now;
            writablePage["PageStartPublish"] = DateTime.Now;
            writablePage["PageSaved"] = DateTime.Now;
            writablePage["PageChanged"] = DateTime.Now;
            writablePage.SetChangedOnPublish = true;

            return _contentRepository.Save(writablePage, SaveAction.Publish | SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);
        }

        public ApiConfiguration GetApiConfiguration(ApiServices serviceType)
        {
            var config = new ApiConfiguration
            {
                TokenCacheKey = Global.TokenCacheKeys.Marketplace,
                ApiService = serviceType.ToString(),
                ClientId = _marketplaceConfiguration.MarketplaceClientId,
                ClientSecret = _marketplaceConfiguration.MarketplaceClientSecret,
                Scope = _marketplaceConfiguration.MarketplaceScope,
                ApiKey = _marketplaceConfiguration.MarketplaceTokenUrl
            };

            switch (serviceType)
            {
                case ApiServices.MarketplacePartnerListApi:
                    config.BaseAddress = _marketplaceConfiguration.MarketplacePartnerListFeed;
                    break;
                case ApiServices.MarketplaceProductListApi:
                    config.BaseAddress = _marketplaceConfiguration.MarketplaceProductListFeed;
                    break;
                case ApiServices.MarketplaceCategoryListApi:
                    config.BaseAddress = _marketplaceConfiguration.MarketplaceCategoryListFeed;
                    break;
                case ApiServices.MarketplaceSendRequestQuoteApi:
                    config.BaseAddress = _marketplaceConfiguration.MarketplaceSendRequestQuote;
                    break;
                default:
                    config.BaseAddress = string.Empty;
                    break;
            }

            return config;
        }
        
        #endregion
    }
}