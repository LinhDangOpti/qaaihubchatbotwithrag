using Ericsson.Core.Business;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using System.Threading.Tasks;
using System.Web;
using Ericsson.Configuration;
using Microsoft.Extensions.Configuration;

namespace Ericsson.Core.Schedulers.ProductCatalog.Helper
{
    /// <summary>
    /// Helper for getting product from API
    /// </summary>
    public class ProductReaderHelper : IProductReaderHelper
    {
        private readonly IHttpClientHelper<Pcat> _httpClientHelper;
        private readonly PcatConfiguration _pcatConfiguration;

        public ProductReaderHelper(IHttpClientHelper<Pcat> httpClientHelper, 
            PcatConfiguration pcatConfiguration)
        {
            _httpClientHelper = httpClientHelper;
            _pcatConfiguration = pcatConfiguration;
        }

        public async Task<ProductStructureResponse> ReadProductStructure()
        {
            var apiConfig = GetApiConfiguration(ApiServices.PcatStructureApi);
            apiConfig.RequestUri = apiConfig.BaseAddress;
            return await _httpClientHelper.Get<ProductStructureResponse>(apiConfig);
        }

        public async Task<ProductDetailsResponse> ReadProductDetails(string productCode)
        {
            var apiConfig = GetApiConfiguration(ApiServices.PcatDetailApi);
            apiConfig.RequestUri = string.Concat(apiConfig.BaseAddress, HttpUtility.UrlEncode(productCode));

            return new ProductDetailsResponse
            {
                Product = await _httpClientHelper.Get<Product>(apiConfig)
            };
        }

        public ApiConfiguration GetApiConfiguration(ApiServices serviceType)
        {
            var config = new ApiConfiguration
            {
                TokenCacheKey = Global.TokenCacheKeys.ProductCatalog,
                ApiService = serviceType.ToString(),
                ClientSecret = _pcatConfiguration.PcatClientSecret,
                ClientId = _pcatConfiguration.PcatClientId,
                ApiKey = _pcatConfiguration.PcatApiKey
            };

            switch (serviceType)
            {
                case ApiServices.PcatStructureApi:
                    config.BaseAddress = _pcatConfiguration.PcatStructureApi;
                    break;
                case ApiServices.PcatDetailApi:
                    config.BaseAddress = _pcatConfiguration.PcatDetailApi;
                    break;
                default:
                    config.BaseAddress = string.Empty;
                    break;
            }

            return config;
        }

    }
}