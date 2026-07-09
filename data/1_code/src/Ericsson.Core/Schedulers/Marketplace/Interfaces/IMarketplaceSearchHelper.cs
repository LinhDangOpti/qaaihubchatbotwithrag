using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface IMarketplaceSearchHelper
    {
        /// <summary>
        /// get list of company page under container by partner id
        /// </summary>
        /// <param name="container"></param>
        /// <param name="partnerId"></param>
        /// <returns></returns>
        List<CompanyPage> GetCompanyPagesById(ContentReference container, string partnerId);

        CompanyPage GetCompanyPageById(string partnerId);

        /// <summary>
        /// get specific marketplace product page under container by id
        /// </summary>
        /// <param name="container"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        List<MarketplaceProductPage> GetProductPagesById(ContentReference container, string id);
        
        MarketplaceProductPage GetProductPageById(string productId);
        
        List<MarketplaceProductPage> GetProductPagesByIds(IEnumerable<string> ids);
    }
}