using EPiServer.Core;
using Ericsson.Configuration.Search;
using Ericsson.Core;
using Ericsson.Core.Models.Search;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.GstSearch.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Ericsson.Core.Business;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Ericsson.GstSearch.Models.Api;

namespace Ericsson.GstSearch
{
    public class GstSearchProvider : IGstSearchProvider
    {
        private const int MaximumHit = 10000;
        private readonly IWebsiteLogger _log;
        private readonly GstSection _config;
        private readonly IGlobalizationService _globalizationService;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IMarketTagPageRepository _marketTagPageRepository;
        private const string InternalUser = "EMP_INTERNAL";
        private readonly IHttpClientHelper<Gst> _httpClientHelper;

        public GstSearchProvider(IWebsiteLogger websiteLogger, 
            GstSection gstConfiguration, 
            IGlobalizationService globalizationService, 
            IHttpContextAccessor contextAccessor, 
            IMarketTagPageRepository marketTagPageRepository, 
            IHttpClientHelper<Gst> httpClientHelper)
        {
            _log = websiteLogger;
            _config = gstConfiguration;
            _globalizationService = globalizationService;
            _contextAccessor = contextAccessor;
            _marketTagPageRepository = marketTagPageRepository;
            _httpClientHelper = httpClientHelper;
        }

        public async Task<IGstSearchResult> Search(IGstSearchRequest request)
        {
            var searchResult = new GstSearchResult
            {
                Request = request,
                TotalHits = 0,
                Hits = Enumerable.Empty<IWebsiteSearchHit>().ToList()
            };

            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return searchResult;
            }

            if (string.IsNullOrWhiteSpace(_config.SearchUrl) || string.IsNullOrWhiteSpace(_config.HeaderToken) || string.IsNullOrWhiteSpace(_config.QueryToken))
            {
                _log.Error("Either searchUrl or token is empty.");
                return searchResult;
            }

            if (request.ScrollSize * (request.Page - 1) + request.PerPage > MaximumHit)
            {
                request.Page = (MaximumHit - request.PerPage) / request.ScrollSize;
            }

            SearchResponse searchRes;
            
            try
            {
                var content = BuildSearchApiRequest(request);
                
                var apiConfig = GetApiConfiguration(ApiServices.GstSearchApi);
                
                searchRes = await _httpClientHelper.Post<SearchApiRequest, SearchResponse>(apiConfig, content);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Error sending search request.");
                if (ex.InnerException != null)
                {
                    _log.Error(ex.InnerException, "Inner exception:");
                }
                throw;
            }

            if (searchRes == null) return searchResult;
            
            var docList = searchRes.DocumentList;
            var quickLinks = searchRes.Quicklinks;

            if (docList == null && quickLinks == null)
            {
                _log.Information("Search returns no document.");
                HandleGstErrors(searchRes.ErrorMessages, searchRes.ToString());
            }

            searchResult.TotalHits = searchRes.Stats == null ? 0 :
                searchRes.Stats.TotalHits > MaximumHit ? MaximumHit : searchRes.Stats.TotalHits;
            if (request.Page <= 1 && quickLinks != null)
                searchResult.TotalHits += quickLinks.NumberOfHits;

            var hitList = Enumerable.Empty<WebsiteSearchHit>().ToList();
            // only add the quick links onto the 1st page
            if (request.Page <= 1 && quickLinks != null)
            {
                hitList.AddRange(quickLinks.Documents.Select(d =>
                {
                    // Check if the result is CPI document. CPI document need different handling
                    var isCpi = string.Equals(d.Source, Consts.ProductInformation,
                        StringComparison.OrdinalIgnoreCase);
                    var url = isCpi ? d.CpiUri : d.Url;
                    var clickUrl = $"/{Consts.ClickSegment}?target={url}";
                    var linkList = GetOtherLanguages(url, d.Links);

                    return new WebsiteSearchHit
                    {
                        Title = d.Title,
                        Snippet = d.Text,
                        Date = DateTime.Today.ToString(Global.DateTimeFormats.DateFilterFormat, CultureInfo.InvariantCulture),
                        IsPromoted = true,
                        IsCpi = isCpi,
                        Url = url,
                        TrackUrl = isCpi ? GetTrackUrl(clickUrl, url, request.NOPId) : GetTrackUrl(clickUrl),
                        CpiDisplayUrl = d.UriTree,
                        HasOtherLanguages = linkList.Any(),
                        OtherLanguages = linkList.ToArray()
                    };
                }));
            }

            hitList.AddRange(docList != null
                ? docList.Documents.Select(d =>
                {
                    // Check if the result is CPI document. CPI document need different handling
                    var isCpi = string.Equals(d.Source, Consts.ProductInformation,
                        StringComparison.OrdinalIgnoreCase);
                    var url = isCpi ? d.CpiUri : d.Uri;
                    var linkList = GetOtherLanguages(url, d.Links);

                    return new WebsiteSearchHit()
                    {
                        Title = d.Title,
                        Snippet = string.IsNullOrWhiteSpace(d.Content) ? d.Abstract : d.Content,
                        Date = d.Date.ToString(Global.DateTimeFormats.DateFilterFormat, CultureInfo.InvariantCulture),
                        IsPromoted = false,
                        IsCpi = isCpi,
                        Url = url,
                        TrackUrl = isCpi ? GetTrackUrl(d.ClickUrl, url, request.NOPId) : GetTrackUrl(d.ClickUrl),
                        CpiDisplayUrl = d.UriTree,
                        HasOtherLanguages = linkList.Any(),
                        OtherLanguages = linkList.ToArray(),
                        Library = d.Library,
                        DocumentNumber = d.DocumentNumber,
                        DocumentType = d.DocumentType
                    };
                })
                : []);

            searchResult.Hits = hitList.Cast<IWebsiteSearchHit>().ToList();

            // Null search result string indicate that elastic cannot complete the query (shard failure).
            return searchResult;
        }

        public async Task<IGstAutocompleteResult> Autocomplete(IGstAutocompleteRequest request)
        {
            var autocompleteResult = new GstAutocompleteResult();

            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return autocompleteResult;
            }

            if (string.IsNullOrWhiteSpace(_config.AutocompleteUrl) || string.IsNullOrWhiteSpace(_config.HeaderToken) || string.IsNullOrWhiteSpace(_config.QueryToken))
            {
                _log.Error("Either autocompleteUrl or token is empty.");
                return autocompleteResult;
            }

            AutocompleteResponse autocompleteRes = null;
            
            try
            {
                var input = BuildAutoCompleteApiRequest(request);
                
                var apiConfig = GetApiConfiguration(ApiServices.GstAutocompleteApi);
                
                autocompleteRes = await _httpClientHelper.Post<SearchApiRequest, AutocompleteResponse>(apiConfig, input);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Error sending autocomplete request.");
                if (ex.InnerException != null)
                {
                    _log.Error(ex.InnerException, "Inner exception:");
                }
                HandleGstErrors(autocompleteRes?.ErrorMessages, request.ToString());
                throw;
            }

            if(autocompleteRes == null) return autocompleteResult;
            
            var suggestions = autocompleteRes.Suggestions;
            autocompleteResult.QueryString = autocompleteRes.QueryString;
            autocompleteResult.Suggestions = suggestions?.Cast<IAutocompleteSuggestion>().ToList();

            return autocompleteResult;
        }

        public async Task ClickTracking(IGstClickTrackingRequest request)
        {
            if(string.IsNullOrEmpty(request.ClickUrl))
                return;
            
            var input = new SearchApiRequest
            {
                Application = "www",
                User = request.Username,
                UserToken = _config.QueryToken,
                IsClickService = true,
                OptionalSearchFields = new OptionalSearchFieldsApiRequest
                {
                    TimeOfSearch = request.ClickUrl.Replace("?timeOfSearch=", ""),
                }
            };

            try
            {
                var apiConfig = GetApiConfiguration(ApiServices.GstClickTrackingApi);
                
                var clickTrackingResponse = await _httpClientHelper.Post<SearchApiRequest, SearchResponse>(apiConfig, input);
            
                if (clickTrackingResponse == null)
                {
                    _log.Error($"Invalid tracking request. '{JsonConvert.SerializeObject(request)}'");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Error sending click tracking request.");
            }
        }

        private void HandleGstErrors(IList<ErrorMessage> errors, string response)
        {
            var error = errors != null && errors.Any()
                ? errors.ElementAt(0)
                : JsonConvert.DeserializeObject<ErrorMessage>(response);

            // Check if error object is not empty
            if (!string.IsNullOrEmpty(error.Cause) || !string.IsNullOrEmpty(error.Message)
                                                   || error.HttpStatus != 0)
            {
                // Non-critical error
                if (string.IsNullOrEmpty(error.Cause))
                {
                    _log.Error($"{error.Status}: {error.Message}");
                }
                else
                {
                    // critical error (401, 500) happends at GST backend, consult GST document
                    _log.Error($"{error.HttpStatus}: {error.CauseMessage}");
                    throw new Exception(error.Message);
                }
            }
        }

        /// <summary>
        /// Gets the other languages links from GST search result.
        /// </summary>
        /// <param name="itemUrl">The item URL.</param>
        /// <param name="links">The links.</param>
        /// <returns></returns>
        private List<Tuple<string, string>> GetOtherLanguages(string itemUrl, IList<string> links)
        {
            var linkList = new List<Tuple<string, string>>();

            if (links != null && links.Any())
            {
                // Retrieve other language links
                foreach (var link in links)
                {
                    var arr = link.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (arr.Length == 2)
                    {
                        if (!string.Equals(arr[1], "x-default", StringComparison.InvariantCultureIgnoreCase)
                            && !string.Equals(arr[0], itemUrl, StringComparison.InvariantCultureIgnoreCase))
                        {
                            linkList.Add(new Tuple<string, string>(arr[1], arr[0]));
                        }
                    }
                }
            }

            return linkList;
        }

        private string GetCountryCode(int userMarketId, bool ignoreGlobalTag = true)
        {
            if (userMarketId <= 0)
            {
                return string.Empty;
            }

            if (ignoreGlobalTag)
            {
                var globalTag = _globalizationService.GetGlobalMarketId();
                if (userMarketId == globalTag)
                {
                    return string.Empty;
                }
            }

            var userMarket = _marketTagPageRepository.GetAllMarketsByStartPage(ContentReference.StartPage)
                .FirstOrDefault(m => m.ContentLink.ID == userMarketId);

            userMarket ??= _globalizationService.GetUserMarketTagPage(_contextAccessor.HttpContext);
            return userMarket?.LanguageCode;
        }

        private string GetTrackUrl(string clickUrl, string cpiUrl = null, string nopId = null)
        {
            if (cpiUrl != null)
            {
                // Track url for CPI result is different. We need to pass CPI Url & NopID to the url.
                return string.Format($"/{Consts.TrackSegment}{clickUrl}&cpiUrl={HttpUtility.UrlEncode(cpiUrl)}&user={HttpUtility.UrlEncode(nopId)}");
            }

            return string.Format($"/{Consts.TrackSegment}{clickUrl}");
        }

        private SearchApiRequest BuildSearchApiRequest(IGstSearchRequest request)
        {
            var input = new SearchApiRequest
            {
                Query = request.Query,
                Application = "www",
                User = !string.IsNullOrEmpty(request.Username) ? InternalUser : string.Empty,
                UserToken = _config.QueryToken,
                IsClickService = false,
                OptionalSearchFields = new OptionalSearchFieldsApiRequest
                {
                    Hits = request.PerPage.ToString(),
                    OffSet = ((request.Page - 1) * request.PerPage).ToString(),
                    Criteria = request.Criteria,
                    Sort = $"{request.Sort}_desc",
                    Signum = !string.IsNullOrEmpty(request.Username) ? request.Username : string.Empty,
                    CollapseSecondary = "secondary_hits",
                    Sources = !string.IsNullOrWhiteSpace(request.Sources) ? request.Sources : null,
                    Categories = !string.IsNullOrWhiteSpace(request.Categories) ? request.Categories : null,
                    ContentType = !string.IsNullOrWhiteSpace(request.ContentTypes) ? request.ContentTypes : null,
                    CountryCode = GetCountryCode(request.UserMarketId, ignoreGlobalTag: false),
                }
            };

            return input;
        }

        private SearchApiRequest BuildAutoCompleteApiRequest(IGstAutocompleteRequest request)
        {
            var input = new SearchApiRequest
            {
                Query = request.Query,
                Application = "www",
                User = !string.IsNullOrEmpty(request.Username) ? InternalUser : string.Empty,
                UserToken = _config.QueryToken,
            };
            
            return input;
        }
        
        private ApiConfiguration GetApiConfiguration(ApiServices serviceType)
        {
            var config = new ApiConfiguration
            {
                TokenCacheKey = "GST_AccessToken",
                ApiService = serviceType.ToString(),
                ApiKey = _config.TokenUrl,
                ClientId = _config.ClientId,
                ClientSecret = _config.ClientSecret,
                Scope = _config.Scope,
            };

            switch (serviceType)
            {
                case ApiServices.GstSearchApi:
                    config.RequestUri = _config.SearchUrl;
                    break;
                case ApiServices.GstAutocompleteApi:
                    config.RequestUri = _config.AutocompleteUrl;
                    break;
                case ApiServices.GstClickTrackingApi:
                    config.RequestUri = _config.ClickBackendUrl;
                    break;
                default:
                    config.RequestUri = string.Empty;
                    break;
            }
            
            return config;
        }
    }
}