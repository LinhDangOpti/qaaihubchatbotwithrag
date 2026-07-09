using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Security.Principal;

namespace Ericsson.Core.Services.Interfaces.Globalization
{
    public interface IGlobalizationService
    {
        /// <summary>
        /// Determines whether the user of a HTTP context is from a specified market ID.
        /// </summary>
        /// <param name="contextBase">The Http context.</param>
        /// <param name="marketId">The market identifier.</param>
        /// <returns>
        ///   <c>true</c> if the user is from the specified market; otherwise, <c>false</c>.
        /// </returns>
        bool IsUserInMarket(HttpContext context, int marketId);

        /// <summary>
        /// Gets the user market ID (globalization) from a specified Http context.
        /// </summary>
        /// <param name="httpContext">The context.</param>
        /// <returns></returns>
        int GetUserMarketId(HttpContext httpContext);

        /// <summary>Gets the market ID by two characters market identifier.</summary>
        /// <param name="twoCharsId">The two characters market identifier (LanguageCode field in Market Tag Page).</param>
        /// <returns>Market ID if found, otherwise null.</returns>
        int? GetMarketIdByTwoCharactersMarketIdentifier(string twoCharsId);

        /// <summary>Gets the market ID by market identifier.</summary>
        /// <param name="marketIdentifier">Market identifier (<see cref="MarketTagPage.MarketIdentifier"></see>).</param>
        /// <returns>Market ID if found, otherwise null.</returns>
        int? GetMarketIdByMarketIdentifier(string marketIdentifier);

        MarketTagPage GetUserMarketTagPage(HttpContext context);

        /// <summary>
        /// Gets the name of the user market.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns></returns>
        string GetUserMarketName(HttpContext context);

        /// <summary>
        /// Gets the short code of the user market.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns></returns>
        string GetUserMarketShortCode(HttpContext context);

        /// <summary>
        /// Gets the user market's two characters market identifier.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns></returns>
        string GetUserMarketTwoCharactersMarketIdentifier(HttpContext context);

        /// <summary>
        /// Gets the short code of the market tag page.
        /// </summary>
        /// <param name="context">The market tag page.</param>
        /// <returns></returns>
        string GetUserMarketShortCode(MarketTagPage marketTagPage);

        /// <summary>
        /// Gets the market location page reference.
        /// </summary>
        /// <param name="marketId">The market identifier.</param>
        /// <returns></returns>
        ContentReference GetMarketLocationPageReference(int marketId);

        /// <summary>
        /// Sets the user market id to the specified Http context.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="identity">This need to be passed explicitly because when this method is called, HttpContext.Current.User is still null.</param>
        /// <param name="marketId">The market identifier.</param>
        void CacheUserMarket(HttpContext context, IIdentity identity, int marketId);

        /// <summary>
        /// Gets all markets from the site.
        /// </summary>
        /// <returns></returns>
        List<SelectListItem> GetAllMarkets();

        int? GetGlobalMarketId();

        /// <summary>
        /// Parses the user market parameter from web API before sending to Find Helper.
        /// This method is used in API controller actions with globalization requirement.
        /// </summary>
        /// <param name="userMarket">The user market.</param>
        /// <returns></returns>
        List<int> ParseWebApiUserMarketParameter(string userMarket);

        /// <summary>
        /// Parses the user market parameter from web API before sending to Find Helper.
        /// This method is used in page controller actions with globalization requirement.
        /// </summary>
        /// <param name="userMarket">The user market.</param>
        /// <returns></returns>
        List<int> ParseWebApiUserMarketParameter(int userMarket);

        public List<int> PopulateAutoLocationIfNeeded(ICollection<int> queryStringLocs, int? userMarket = null);
    }
}
