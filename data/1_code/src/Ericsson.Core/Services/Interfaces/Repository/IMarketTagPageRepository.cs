using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface IMarketTagPageRepository
    {
        /// <summary>
        /// Get all market under a start page of current site.
        /// </summary>
        /// <returns></returns>
        public List<MarketTagPage> GetAllMarketsOfCurrentSite();
        /// <summary>
        /// Get all market under a start page.
        /// </summary>
        /// <param name="startPageRef"></param>
        /// <returns></returns>
        public List<MarketTagPage> GetAllMarketsByStartPage(ContentReference startPageRef);

        public ContentReference GetSiteSpecificMarket(ContentReference startPageRef);
    }
}
