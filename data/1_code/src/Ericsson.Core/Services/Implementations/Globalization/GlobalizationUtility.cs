using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.RedisCache;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.Services.Interfaces.Search;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations.Globalization
{
    public class GlobalizationService : IGlobalizationService
    {
        /// <summary>
        /// Setting repository instance
        /// </summary>
        private readonly ISettingRepository _settingRepository;

        private readonly IFindHelper _findHelper;

        private readonly IContentRepository _contentRepo;

        private readonly ICustomerRepository _customerRepository;

        public GlobalizationService(ISettingRepository settingRepository, IFindHelper findHelper,
            IContentRepository contentRepository, ICustomerRepository customerRepository)
        {
            _settingRepository = settingRepository;
            _findHelper = findHelper;
            _contentRepo = contentRepository;
            _customerRepository = customerRepository;
        }

        /// <summary>
        /// Determines whether the user of a HTTP context is from a specified market ID.
        /// </summary>
        /// <param name="context">The Http context.</param>
        /// <param name="marketId">The market identifier.</param>
        /// <returns>
        ///   <c>true</c> if the user is from the specified market; otherwise, <c>false</c>.
        /// </returns>
        public bool IsUserInMarket(HttpContext context, int marketId)
        {
            var userMarket = GetUserMarketId(context);
            return userMarket != 0 && marketId == userMarket;
        }

        /// <summary>
        /// Gets the user market ID (globalization) from a specified Http context.
        /// </summary>
        /// <param name="httpContext">The context.</param>
        /// <returns></returns>
        public int GetUserMarketId(HttpContext httpContext)
        {
            var settingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
            var siteMarket = settingRepository.SiteSettings?.CurrentMarketTag?.ID;
            if (siteMarket > 0)
            {
                // Some sites enforces a specified market (eg: Canada)
                return siteMarket.Value;
            }

            // First, try to get the market Id stored in Redis cache if user is authenticated.
            if (httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated && httpContext.User.Identity.HasEBizAccess())
            {
                Customer customer = Task.Run(async () =>
                {
                    if (httpContext.User.Identity.Name != null)
                        return await _customerRepository.GetCustomerInfoAsync(httpContext.User.Identity.Name.ToLower());
                    return null;
                }).GetAwaiter().GetResult();

                if (!string.IsNullOrWhiteSpace(customer?.CustomerProfile?.MarketId))
                {
                    if (int.TryParse(customer.CustomerProfile?.MarketId, out var savedMarketId))
                        return savedMarketId;
                }
            }

            string userMarketFromCookie = httpContext.Items[Global.MarketCookieName]?.ToString() ?? CookieHelper.GetCookieValue(httpContext, Global.MarketCookieName);
            if (userMarketFromCookie != null && int.TryParse(userMarketFromCookie, out var parsedValue))
            {
                return parsedValue;
            }

            string headerCountryCode = httpContext.Request.GetCountryFromHeader();
            string adCountryCode = httpContext.User.Identity.GetCountry();
            return GetMarketIdByTwoCharactersMarketIdentifier(adCountryCode)
                ?? GetMarketIdByTwoCharactersMarketIdentifier(headerCountryCode)
                ?? GetMarketIdByMarketIdentifier(headerCountryCode)
                ?? GetGlobalMarketId()
                ?? 0;
        }

        /// <summary>Gets the market ID by two characters market identifier.</summary>
        /// <param name="twoCharsId">The two characters market identifier (LanguageCode field in Market Tag Page).</param>
        /// <returns>Market ID if found, otherwise null.</returns>
        public int? GetMarketIdByTwoCharactersMarketIdentifier(string twoCharsId)
        {
            if (!string.IsNullOrWhiteSpace(twoCharsId))
            {
                var allMarkets = _findHelper.GetAllMarkets();
                if (allMarkets != null)
                {
                    var market = allMarkets.FirstOrDefault(t => string.Equals(t.LanguageCode, twoCharsId, StringComparison.InvariantCultureIgnoreCase));
                    return market?.ContentLink?.ID;
                }
            }

            return null;
        }

        /// <summary>Gets the market ID by market identifier.</summary>
        /// <param name="marketIdentifier">Market identifier (<see cref="MarketTagPage.MarketIdentifier"></see>).</param>
        /// <returns>Market ID if found, otherwise null.</returns>
        public int? GetMarketIdByMarketIdentifier(string marketIdentifier)
        {
            if (!string.IsNullOrWhiteSpace(marketIdentifier))
            {
                var allMarkets = _findHelper.GetAllMarkets();
                if (allMarkets != null)
                {
                    var market = allMarkets.FirstOrDefault(t => string.Equals(t.MarketIdentifier, marketIdentifier, StringComparison.InvariantCultureIgnoreCase));
                    return market?.ContentLink?.ID;
                }
            }

            return null;
        }

        public MarketTagPage GetUserMarketTagPage(HttpContext context)
        {
            var userMarketId = GetUserMarketId(context);
            if (userMarketId != 0)
            {
                // Note: Cannot use FindHelper.GetAllMarkets here because this method can be called from Canadian site, and need
                // to get the market under market tag container in global site.
                if (_contentRepo.TryGet<MarketTagPage>(new ContentReference(userMarketId), out var marketTagPage) && !marketTagPage.IsDeleted)
                {
                    return marketTagPage;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the name of the user market.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns></returns>
        public string GetUserMarketName(HttpContext context)
        {
            var userMarket = GetUserMarketTagPage(context);
            if (userMarket != null)
                return userMarket.MarketName;

            return string.Empty;
        }

        /// <summary>
        /// Gets the short code of the user market.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns></returns>
        public string GetUserMarketShortCode(HttpContext context)
        {
            var userMarket = GetUserMarketTagPage(context);

            // If market is global market, return empty string
            if (_settingRepository.SiteSettings != null && _settingRepository.SiteSettings.GlobalMarketTagPage != null
                    && !ContentReference.IsNullOrEmpty(_settingRepository.SiteSettings.GlobalMarketTagPage)
                    && userMarket?.ContentLink.ID == _settingRepository.SiteSettings.GlobalMarketTagPage.ID)
                return string.Empty;

            return GetUserMarketShortCode(userMarket);
        }

        /// <summary>
        /// Gets the user market's two characters market identifier.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns></returns>
        public string GetUserMarketTwoCharactersMarketIdentifier(HttpContext context)
        {
            var userMarket = GetUserMarketTagPage(context);
            return userMarket?.LanguageCode;
        }

        /// <summary>
        /// Gets the short code of the market tag page.
        /// </summary>
        /// <param name="marketTagPage">The market tag page.</param>
        /// <returns></returns>
        public string GetUserMarketShortCode(MarketTagPage marketTagPage)
        {
            if (marketTagPage != null)
            {
                if (!string.IsNullOrWhiteSpace(marketTagPage.MarketIdentifier))
                    return marketTagPage.MarketIdentifier.ToUpper();
                // If market identifier is null, return the first three letters of market name
                if (!string.IsNullOrWhiteSpace(marketTagPage.MarketName))
                {
                    if (marketTagPage.MarketName.Trim().Length <= 3)
                        return marketTagPage.MarketName.Trim().ToUpper();
                    return marketTagPage.MarketName.Trim().Substring(0, 3).ToUpper();
                }
            }

            return string.Empty;
        }


        /// <summary>
        /// Gets the market location page reference.
        /// </summary>
        /// <param name="marketId">The market identifier.</param>
        /// <returns></returns>
        public ContentReference GetMarketLocationPageReference(int marketId)
        {
            // If market is global market, return null
            if (_settingRepository.SiteSettings != null && _settingRepository.SiteSettings.GlobalMarketTagPage != null
                    && !ContentReference.IsNullOrEmpty(_settingRepository.SiteSettings.GlobalMarketTagPage)
                    && marketId == _settingRepository.SiteSettings.GlobalMarketTagPage.ID)
                return null;

            var allMarkets = _findHelper.GetAllMarkets();
            var userMarket = allMarkets.FirstOrDefault(t => t.ContentLink.ID == marketId);
            return userMarket?.LocationPage;
        }

        /// <summary>
        /// Sets the user market id to the specified Http context.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="identity">This need to be passed explicitly because when this method is called, HttpContext.Current.User is still null.</param>
        /// <param name="marketId">The market identifier.</param>
        public void CacheUserMarket(HttpContext context, IIdentity identity, int marketId)
        {
            if (marketId == 0)
            {
                return;
            }

            var marketIdString = marketId.ToString();
            CookieHelper.AddOrUpdate(context, Global.MarketCookieName, marketIdString, DateTime.Now.AddYears(1));
            // Set the market Id to current HTTP context in case we need to retrieve it in the same request,
            // when the cookie has not been available
            context.Items[Global.MarketCookieName] = marketId;

            // Must update market Id stored in redis cache for the current user.
            if (identity != null && identity.IsAuthenticated && identity.HasEBizAccess())
            {
                var userName = identity.Name?.ToLower();
                if (string.IsNullOrEmpty(userName))
                    return;
                var browser = context.Request.Browser().Name;
                Task.Run(() => CacheUserMarketToRedisAsync(marketIdString, userName, browser));
            }
        }

        /// <summary>
        /// Add new cache object to redis if there's none or update the existing cache object if marketId is changed.
        /// </summary>
        /// <param name="marketId"></param>
        /// <param name="userName"></param>
        /// <param name="browser"></param>
        /// <returns></returns>
        public async Task CacheUserMarketToRedisAsync(string marketId, string userName, string browser)
        {
            try
            {
                var existingCustomer = await _customerRepository.GetCustomerInfoAsync(userName);
                if (existingCustomer == null)
                {
                    var customer = new Customer
                    {
                        Signum = userName,
                        Browser = browser,
                        CustomerProfile = new CustomerProfile(string.Empty, null, marketId, LastModifiedBy.Dotcom, DateTime.Now)
                    };
                    await _customerRepository.SetCustomerInfoAsync(userName, customer, TimeSpan.FromDays(1));
                }
                else
                {
                    // only update redis cache if marketId is changed
                    if (existingCustomer.CustomerProfile == null || marketId != existingCustomer.CustomerProfile.MarketId)
                    {
                        if (existingCustomer.CustomerProfile != null)
                        {
                            existingCustomer.CustomerProfile.MarketId = marketId;
                            existingCustomer.CustomerProfile.LastModifiedBy = LastModifiedBy.Dotcom;
                            existingCustomer.CustomerProfile.TimeSpan = DateTime.Now;
                        }

                        await _customerRepository.SetCustomerInfoAsync(userName, existingCustomer, TimeSpan.FromDays(1));
                    }
                }
            }
            catch (Exception e)
            {
                var log = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
                log.Error(e, $"CacheUserMarketToRedisAsync Background Task fail {e.Message}");
            }
        }

        /// <summary>
        /// Gets all markets from the site.
        /// </summary>
        /// <returns></returns>
        public List<SelectListItem> GetAllMarkets()
        {
            var allMarkets = _findHelper.GetAllMarkets();

            return allMarkets.Select(t => new SelectListItem()
            {
                Text = t.MarketName,
                Value = t.ContentLink.ID.ToString()
            }).ToList();
        }

        public int? GetGlobalMarketId()
        {
            return _settingRepository?.SiteSettings?.GlobalMarketTagPage?.ID;
        }

        /// <summary>
        /// Parses the user market parameter from web API before sending to Find Helper.
        /// This method is used in API controller actions with globalization requirement.
        /// </summary>
        /// <param name="userMarket">The user market.</param>
        /// <returns></returns>
        public List<int> ParseWebApiUserMarketParameter(string userMarket)
        {
            // Added user selected globalization market
            var marketList = new List<int>();
            if (!string.IsNullOrWhiteSpace(userMarket))
            {
                if (int.TryParse(userMarket, out var selectedMarketId))
                {
                    marketList.Add(selectedMarketId);
                }
            }

            // Add global market configured in site settings.
            var siteSettings = _settingRepository.SiteSettings;
            if (siteSettings != null && siteSettings.GlobalMarketTagPage != null && !ContentReference.IsNullOrEmpty(siteSettings.GlobalMarketTagPage))
                marketList.Add(siteSettings.GlobalMarketTagPage.ID);

            return marketList;
        }

        /// <summary>
        /// Parses the user market parameter from web API before sending to Find Helper.
        /// This method is used in page controller actions with globalization requirement.
        /// </summary>
        /// <param name="userMarket">The user market.</param>
        /// <returns></returns>
        public List<int> ParseWebApiUserMarketParameter(int userMarket)
        {
            var locations = new List<int>();

            var siteSettings = _settingRepository.SiteSettings;

            // If Global market is not null, add global market ID
            if (siteSettings != null && siteSettings.GlobalMarketTagPage != null && !ContentReference.IsNullOrEmpty(siteSettings.GlobalMarketTagPage))
                locations.Add(siteSettings.GlobalMarketTagPage.ID);

            if (userMarket != 0 && !locations.Contains(userMarket))
                locations.Add(userMarket);

            return locations;
        }

        public List<int> PopulateAutoLocationIfNeeded(ICollection<int> queryStringLocs, int? userMarket = null)
        {
            if (queryStringLocs.Any())
            {
                return queryStringLocs.ToList();
            }

            var context = ServiceLocator.Current.GetInstance<IHttpContextAccessor>()?.HttpContext;
            if (context != null && context.Request.Query.TryGetValue(Global.ListingQueryStrings.DisableLocationDetect, out var disableLocationDetect)
                && bool.TryParse(disableLocationDetect, out var disable) && disable)
            {
                queryStringLocs.Add(Global.DefaultLocationId);
                return queryStringLocs.ToList();
            }
            var userSelectedMarket = userMarket ?? GetUserMarketId(context);
            var locationTagIds = ParseWebApiUserMarketParameter(userSelectedMarket);
            queryStringLocs.AddRange(locationTagIds);
            return locationTagIds;
        }
    }
}