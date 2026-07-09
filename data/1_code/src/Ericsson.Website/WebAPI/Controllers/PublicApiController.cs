using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Api;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using EPiServer.Find.Helpers.Text;
using Ericsson.Configuration;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Ericsson.Core.WebApi.Models.Cookies;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// These APIs are public and used by external team.
    /// </summary>
    public class PublicApiController : BaseApiController
    {
        /// <summary>
        /// The find helper instance
        /// </summary>
        private readonly IFindHelper _findHelper;

        private readonly IContentRepository _contentRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;
        private readonly IHttpClientHelper<CookieManager> _httpClientHelper;
        private readonly GeneralConfiguration _generalConfiguration;

        /// <summary>
        /// The website cache instance
        /// </summary>
        private readonly IWebsiteCache _websiteCache;

        public PublicApiController(
            IFindHelper findHelper,
            IContentRepository contentRepository,
            ISettingRepository settingRepository,
            IContentLanguageAccessor contentLanguageAccessor,
            ICachingProviderFactory cachingProviderFactory,
            IHttpClientHelper<CookieManager> httpClientHelper,
            GeneralConfiguration generalConfiguration)
        {
            _findHelper = findHelper;
            _contentRepository = contentRepository;
            _settingRepository = settingRepository;
            _contentLanguageAccessor = contentLanguageAccessor;
            _httpClientHelper = httpClientHelper;
            _generalConfiguration = generalConfiguration;
            _websiteCache = cachingProviderFactory.Create();
        }


        /// <summary>
        /// List all categories
        /// </summary>
        /// <returns></returns>
        [Route("api/categories")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetCategories()
        {
            var cacheKey = "GenericListingController.GetCategories";

            var categoryTagContainer = _settingRepository.SiteSettings.CategoryTagContainer;

            List<TagModel> result = new List<TagModel>();

            if (_websiteCache.Get(cacheKey) is List<TagModel> model)
            {
                result = model;
            }
            else
            {
                if (categoryTagContainer != null)
                {
                    var tagPages = _contentRepository.GetChildren<TagPage>(categoryTagContainer);

                    foreach (var page in tagPages)
                    {
                        result.Add(new TagModel
                        {
                            Id = page.ContentLink.ID,
                            Name = page.Name,
                            LastUpdatedDate = page.Changed.ToString("G"),
                            VisibleToMarket = _contentRepository.GetMetaLocation(_settingRepository, page)
                        });
                    }

                    // Insert value back to the cache with default expiry (on master cache key)
                    _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
                }
            }

            return Ok(result);
        }

        /// <summary>
        /// List generic content by parameters
        /// </summary>
        /// <param name="contentTypes">Id of content types, separated by comma (ex: 14,18)</param>
        /// <param name="categories">Id of categories, separated by comma (ex: 14,18)</param>
        /// <param name="locations">Id of markets, separated by comma (ex: 14,18)</param>
        /// <param name="internalTags">Id of internal tags, separated by comma (ex: 14,18)</param>
        /// <param name="fromModifiedDate">last modified content from specific date</param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="lang"></param>
        /// <param name="size"></param>
        /// <param name="page"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        [Route("api/generic_content")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetGenericContent([FromQuery] string contentTypes = "", [FromQuery] string categories = "",
            [FromQuery] string locations = "", [FromQuery] string internalTags = "",
            [FromQuery] string fromModifiedDate = "",
            [FromQuery] string fromDate = "", [FromQuery] string toDate = "", [FromQuery] string lang = "",
            [FromQuery] int size = 10, [FromQuery] int page = 1, [FromQuery] string sortOrder = "desc")
        {
            // Construct the cache key
            var cacheKey = $"ContentListingController.GetGenericContent_language:{lang}_pageSize:{size}_pageNum:{page}";

            if (!string.IsNullOrWhiteSpace(contentTypes))
            {
                cacheKey = $"{cacheKey}_contentTypes:{contentTypes}";
            }

            if (!string.IsNullOrWhiteSpace(categories))
            {
                cacheKey = $"{cacheKey}_categories:{categories}";
            }

            if (!string.IsNullOrWhiteSpace(locations))
            {
                cacheKey = $"{cacheKey}_market:{locations}";
            }

            if (!string.IsNullOrWhiteSpace(internalTags))
            {
                cacheKey = $"{cacheKey}_internalTags:{internalTags}";
            }

            if (!string.IsNullOrWhiteSpace(fromModifiedDate))
            {
                cacheKey = $"{cacheKey}_fromModifiedDate:{fromModifiedDate}";
            }

            if (!string.IsNullOrWhiteSpace(fromDate))
            {
                cacheKey = $"{cacheKey}_fromDate:{fromDate}";
            }

            if (!string.IsNullOrWhiteSpace(toDate))
            {
                cacheKey = $"{cacheKey}_toDate:{toDate}";
            }

            if (!string.IsNullOrWhiteSpace(sortOrder))
            {
                cacheKey = $"{cacheKey}_sortOrder:{sortOrder}";
            }

            ListWithPagingModel<PublicContentModel> apiPageModel;

            if (_websiteCache.Get(cacheKey) is ListWithPagingModel<PublicContentModel> model)
            {
                apiPageModel = model;
            }
            else
            {
                var marketTagPageRepository = ServiceLocator.Current.GetInstance<IMarketTagPageRepository>();
                List<MarketTagPage> marketList =
                    marketTagPageRepository.GetAllMarketsByStartPage(SiteDefinition.Current.StartPage);

                List<MarketTagPage> selectedMarkets = null;
                if (!string.IsNullOrEmpty(locations))
                {
                    var inputList = locations.Split(',').ToList();

                    selectedMarkets = marketList.Where(i =>
                            inputList.Exists(j => j.Equals(i.MarketIdentifier, StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }

                CultureInfo cultureInfo = _contentLanguageAccessor.SetPreferredCulture(lang);
                var contentTypeIds = contentTypes.ParseIdList().Where(i => i > 0).ToList();
                var categoryIds = categories.ParseIdList().Where(i => i > 0).ToList();
                var marketIds = selectedMarkets?.Select(i => i.ContentLink.ID).ToList();
                var internalTagIds = internalTags.ParseIdList().Where(i => i > 0).ToList();

                // Parse datetime strings
                var fromModifiedDateParam =
                    StringHelpers.ParseDateTime(fromModifiedDate, Global.DateTimeFormats.DateFilterFormat);
                var fromDateParam = StringHelpers.ParseDateTime(fromDate, Global.DateTimeFormats.DateFilterFormat);
                var toDateParam = StringHelpers.ParseDateTime(toDate, Global.DateTimeFormats.DateFilterFormat);

                // Correct the range of From Date & To Date (From Date must be exactly the beginning of the day & To Date must be 1 second before the start of new day)
                fromDateParam = fromDateParam?.Date;
                toDateParam = toDateParam?.AddDays(1).Date;

                var sortOrderParam = sortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase)
                    ? SortOrder.Ascending
                    : SortOrder.Descending;


                var result = _findHelper.GetGenericPagesForPublishApi(contentTypeIds, categoryIds, marketIds,
                    internalTagIds, cultureInfo, sortOrderParam, size, page, fromDateParam, toDateParam,
                    fromModifiedDateParam);

                apiPageModel = result.ToApiModel(ModelConversionHelper.ConvertPublicContentPageForPublicApi);
                apiPageModel.PageNum = apiPageModel.PageNum <= 0 ? 1 : apiPageModel.PageNum;
                apiPageModel.Result = true;

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, apiPageModel, _websiteCache.GetCacheEvictionPolicy());
            }

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Get and display ICP for visitor come from China
        /// </summary>
        /// <returns></returns>
        [Route("api/getChinaFooter")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetChinaFooter()
        {
            var cacheKey = "ContentListingApiController.GetChinaFooter_SiteSettings";

            var chinaFooterText = "";

            if (_websiteCache.Get(cacheKey) is string model)
            {
                chinaFooterText = model;
            }
            else
            {
                var settingsPage = _settingRepository.SiteSettings;

                chinaFooterText = settingsPage.ChinaIcpFooterText;

                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, chinaFooterText, _websiteCache.GetCacheEvictionPolicy());
            }

            return Content(chinaFooterText, "text/plain");
        }

        [Route("delivery/cookieinfo")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public async Task<IActionResult> GetCookieInfo()
        {
            var cacheKey = "PublicApiController.GetCookieInfo";

            string result;

            if (_websiteCache.Get(cacheKey) is string data)
            {
                result = data;
            }
            else
            {
                var cookiePurposeSettings = _settingRepository.SiteSettings.CookiePurposes;
                
                var cookieListApiConfig = new ApiConfiguration
                {
                    RequestUri = string.Format(_generalConfiguration.CookieListInfoApi, _settingRepository.SiteSettings.ConsentManagerId)
                };

                var cookieList = await _httpClientHelper.Get<List<CookieInfo>>(cookieListApiConfig);

                var purposeList = new List<Purpose>();

                var unclassifiedPurposeName = "Unclassified";

                if (cookieList != null && cookieList.Any())
                {
                    foreach (var cookie in cookieList)
                    {
                        var purposeName = string.IsNullOrEmpty(cookie.Type) || cookie.Type.Contains("unknown", StringComparison.OrdinalIgnoreCase) ? 
                            unclassifiedPurposeName : 
                            cookie.Type;

                        // Update purpose name from Consent Manager by name in site settings
                        var purposeSetting = cookiePurposeSettings.FirstOrDefault(i => !string.IsNullOrEmpty(i.Name) &&
                            i.Name.Equals(purposeName, StringComparison.OrdinalIgnoreCase));

                        if (purposeSetting != null && !string.IsNullOrEmpty(purposeSetting.DisplayName))
                        {
                            purposeName = purposeSetting.DisplayName;
                        }
                        
                        var existingPurpose = purposeList.FirstOrDefault(i => !string.IsNullOrEmpty(i.Name) &&
                            i.Name.Equals(purposeName, StringComparison.OrdinalIgnoreCase));

                        if (existingPurpose != null)
                        {
                            existingPurpose.Cookies.Add(cookie);
                        }
                        else
                        {
                            existingPurpose = new Purpose
                            {
                                Name = purposeName,
                                Description = "",
                                Cookies = new List<CookieInfo> { cookie },
                                Order = 999
                            };

                            purposeList.Add(existingPurpose);
                        }
                    }
                }
                
                var cookieTable = GenerateCookieResult(purposeList);

                result = $"var d = document.getElementById(\"ericsson-cookie-info\");d.innerHTML = \"{cookieTable}\"";
                
                // Insert value back to the cache with default expiry (on master cache key)
                _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
            }
            return new JavaScriptResult(result);
        }

        private string GenerateCookieListTable(List<Purpose> purposes)
        {
            var cookieTableHtml = "";

            if (purposes != null && purposes.Any())
            {
                var cookiePurposeSettings = _settingRepository.SiteSettings.CookiePurposes;
                
                foreach (var purpose in purposes)
                {
                    cookieTableHtml += $"<div class='ericsson-cookie-info__purpose'><p class='ericsson-cookie-info__heading'>{purpose.Name} ({purpose.Cookies.Count})</p>";

                    //get purpose description from site setting as fallback data
                    var purposeDesc = cookiePurposeSettings?.FirstOrDefault(i => 
                                                                          (!string.IsNullOrEmpty(i.Name) || !string.IsNullOrEmpty(i.DisplayName)) && 
                                                                          !string.IsNullOrEmpty(purpose.Name) && 
                                                                          string.IsNullOrEmpty(i.DisplayName) ? i.Name.Equals(purpose.Name, StringComparison.OrdinalIgnoreCase) : i.DisplayName.Equals(purpose.Name, StringComparison.OrdinalIgnoreCase))?.Description;

                    if (string.IsNullOrEmpty(purposeDesc))
                        purposeDesc = string.Empty;

                    if (!string.IsNullOrEmpty(purpose.Name))
                    {
                        cookieTableHtml += $"<p class='ericsson-cookie-info__description' id='cookie-purpose_{purpose.Name.ToLower()}'>{purposeDesc}</p>";    
                    }

                    if (purpose.Cookies != null && purpose.Cookies.Any())
                    {
                        cookieTableHtml += "<table class='eds-table'>";
                        cookieTableHtml += "<colgroup>" +
                                           "<col style='width: 20%'>" +
                                           "<col style='width: 80%'>" +
                                           "</colgroup>";

                        cookieTableHtml += "<thead>" +
                                           "<tr>" +
                                           "<th scope='col' dir='ltr'>Name</th>" +
                                           "<th scope='col' dir='ltr'>Purpose/Domain/Expiry</th>" +
                                           "</tr>" +
                                           "</thead>";

                        cookieTableHtml += "<tbody>";

                        var providerList = purpose.Cookies
                            .GroupBy(i => i.IsUnknownVendor() ? i.Domain : i.VendorName,
                            (key, group) => new { VendorName = key, CookieList = group.ToList() });

                        foreach (var provider in providerList)
                        {
                            if(provider.CookieList == null || !provider.CookieList.Any())
                                continue;

                            var theFirstCookie = provider.CookieList.FirstOrDefault();

                            if (theFirstCookie == null) continue;
                                
                            var vendorGroupHeader = theFirstCookie.IsUnknownVendor() 
                                ? theFirstCookie.Domain
                                    : theFirstCookie.VendorName;

                            var vendorGroupUrl = theFirstCookie.IsUnknownVendor()
                                ? theFirstCookie.GetPrivacyUrl()
                                : theFirstCookie.VendorUrl;
                            
                            cookieTableHtml += "<tr>" +
                                               $"<td colspan='2'><a target='_blank' rel='noopener noreferrer nofollow' href='{vendorGroupUrl}' title='{vendorGroupHeader} privacy policy'>{vendorGroupHeader}</a></td>" +
                                               "</tr>";
                            
                            foreach (var cookie in provider.CookieList)
                            {
                                var vendor = cookie.IsUnknownVendor() ? cookie.Domain : cookie.VendorName;

                                var cleanDescr = cookie.Descr.StripHtml();
                                
                                cookieTableHtml += "<tr>" +
                                                   $"<td>{cookie.CookieName}</td>" +
                                                   $"<td>{cleanDescr}{(string.IsNullOrEmpty(cleanDescr) ? "" : "<br/>")}{vendor}</br>{cookie.Expire}</td>" +
                                                   "</tr>";
                            }
                        }
                        
                        cookieTableHtml += "</tbody>";
                        cookieTableHtml += "</table></div>";
                    }
                }
            }

            return cookieTableHtml;
        }

        private string GenerateCookieResult(List<Purpose> purposes)
        {
            var purposeOrderShouldBe = new List<string> {"Necessary", "Functional", "Statistics", "Marketing", "Unclassified"};

            for (var i = 0; i < purposeOrderShouldBe.Count; i++)
            {
                var purpose = purposes.FirstOrDefault(j => !string.IsNullOrEmpty(j.Name) &&
                    j.Name.Equals(purposeOrderShouldBe[i], StringComparison.OrdinalIgnoreCase));

                if (purpose != null)
                    purpose.Order = i;
            }
            
            return GenerateCookieListTable(purposes.OrderBy(i => i.Order).ToList());
        }
    }
}