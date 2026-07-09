using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.RedisCache;
using Ericsson.Core.Models.Search;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.GstSearch;
using Ericsson.GstSearch.Models;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Gst;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// API controller to handle search page feature.
    /// </summary>
    /// <seealso cref="Ericsson.Website.WebApi.Controllers.BaseApiController" />
    public class SearchController : BaseApiController
    {
        private readonly IContentRepository _contentRepo;
        private readonly ILanguageBranchRepository _languageBranchRepo;
        private readonly IRedisCacheHelpers _redisCacheHelpers;
        private readonly IGlobalizationService _globalizationService;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;
        private readonly IServiceProvider _serviceProvider;

        public SearchController(
            IContentRepository contentRepo,
            ILanguageBranchRepository languageBranchRepo,
            IRedisCacheHelpers redisCacheHelpers,
            IGlobalizationService globalizationService,
            IContentLanguageAccessor contentLanguageAccessor,
            IServiceProvider serviceProvider)
        {
            _contentRepo = contentRepo;
            _languageBranchRepo = languageBranchRepo;
            _redisCacheHelpers = redisCacheHelpers;
            _globalizationService = globalizationService;
            _contentLanguageAccessor = contentLanguageAccessor;
            _serviceProvider = serviceProvider;
        }


        /// <summary>
        /// Perform search on specified search page. This API call is used by search page.
        /// </summary>
        /// <param name="searchPageId">The search page ID.</param>
        /// <param name="lang">The language.</param>
        /// <param name="query">The query.</param>
        /// <param name="page">The page number.</param>
        /// <param name="sort">The page field to sort.</param>
        /// <returns></returns>
        [Route("api/searchContents")]
        [HttpGet]
        public IActionResult SearchContents([FromQuery] int searchPageId, [FromQuery] string lang,
            [FromQuery] string query, [FromQuery] int page, [FromQuery] string sort = null)
        {
            SearchModel apiPageModel = null;
            _contentLanguageAccessor.SetPreferredCulture(lang);
            if (_contentRepo.TryGet<DefaultSearchPage>(new ContentReference(searchPageId), out var searchPage))
            {
                var provider = GetSearchProvider();

                if (provider != null)
                {
                    // Construct search request base on parameter
                    var request = new WebsiteSearchBaseRequest
                    {
                        Query = query,
                        Language = lang,
                        Page = page,
                        Sort = sort,
                        Location = HttpContext != null ?
                            _globalizationService.GetUserMarketTwoCharactersMarketIdentifier(HttpContext) : string.Empty
                    };

                    request.PerPage = searchPage.PageSize;

                    // Execute search result
                    var result = provider.Search(request);

                    result.Hits.ToList().ForEach(h =>
                    {
                        h.Title = ChangeHighlightTag(h.Title);
                        h.Snippet = ChangeHighlightTag(h.Snippet);

                    });
                    apiPageModel = new SearchModel { SearchResult = result, Result = true };
                }
            }

            if (apiPageModel != null)
                return Ok(apiPageModel);

            apiPageModel = new SearchModel
            {
                Result = false,
                ErrorMessage =
                    string.Format(LocalizationService.Current.GetString("/apimessages/searchpagefailed"),
                        searchPageId)
            };

            return Ok(apiPageModel);
        }

        /// <summary>
        /// Perform search on specified search page. This API call is used by search page.
        /// </summary>
        /// <param name="searchPageId">The search page ID.</param>
        /// <param name="lang">The language.</param>
        /// <param name="query">The query.</param>
        /// <param name="page">The page number.</param>
        /// <param name="sort">The page field to sort.</param>
        /// <returns></returns>
        [Route("api/gstSearchContents")]
        [HttpGet]
        public async Task<IActionResult> GstSearchContents([FromQuery] int searchPageId, [FromQuery] string lang,
            [FromQuery] string query, [FromQuery] int page, [FromQuery] string sort = null, [FromQuery] string match = null,
            [FromQuery] string sources = null, [FromQuery] string categories = null, [FromQuery] string contentTypes = null, int userMarketId = 0)
        {
            GstSearchModel apiPageModel = null;
            _contentLanguageAccessor.SetPreferredCulture(lang);
            if (_contentRepo.TryGet<DefaultSearchPage>(new ContentReference(searchPageId), out var searchPage))
            {
                var provider = GetGstSearchProvider();

                if (provider != null)
                {
                    // Construct search request base on parameter
                    var request = new GstSearchRequest
                    {
                        Username = User?.Identity?.Name,
                        NOPId = await GetNopId(),
                        Query = query,
                        Language = lang,
                        Page = page,
                        ScrollSize = searchPage.ScrollSize,
                        Sort = sort,
                        Sources = sources,
                        Criteria = match,
                        ContentTypes = contentTypes,
                        Categories = categories,
                        Location = HttpContext != null
                            ? _globalizationService.GetUserMarketTwoCharactersMarketIdentifier(HttpContext)
                            : string.Empty,
                        PerPage = searchPage.PageSize,
                        UserMarketId = userMarketId
                    };

                    // Execute search result
                    var result = await provider.Search(request);
                    var languageBranches = _languageBranchRepo.ListEnabled();
                    result.Hits.ToList().ForEach(h => ConvertGstSearchHit(h, languageBranches));
                    apiPageModel = new GstSearchModel { SearchResult = result, Result = true };
                }
            }

            if (apiPageModel != null)
                return Ok(apiPageModel);

            apiPageModel = new GstSearchModel
            {
                Result = false,
                ErrorMessage =
                    string.Format(LocalizationService.Current.GetString("/apimessages/searchpagefailed"),
                        searchPageId)
            };

            return Ok(apiPageModel);
        }

        [Route("api/gstAutocomplete")]
        [HttpGet]
        public async Task<IActionResult> GstAutocomplete(
            [FromQuery] string query, int userMarketId)
        {
            // Construct search request base on parameter
            var request = new GstAutocompleteRequest
            {
                Username = User?.Identity?.Name,
                Query = query,
                UserMarketId = userMarketId
            };

            // Execute autocomplete result
            var provider = GetGstSearchProvider();
            var result = await provider.Autocomplete(request);
            var apiModel = new GstAutocompleteModel { AutocompleteResult = result, Result = true };

            return Ok(apiModel);
        }

        private async Task<string> GetNopId()
        {
            var isInternalUser = User?.Identity != null && User.Identity.IsAuthenticated && User.Identity.HasEBizAccess() && string.Equals(User.Identity.GetCustomerEmailFromIdentity(),
                User.Identity.GetInternalEmailFromClaims(), StringComparison.InvariantCultureIgnoreCase);

            string nopId = null;
            if (isInternalUser)
            {
                // If user is internal (Ericsson user), pass Internal User into NopId
                nopId = Consts.InternalUser;
            }
            else
            {
                if (User?.Identity?.Name != null)
                {
                    var username = User?.Identity?.Name.ToLower();
                    if (!string.IsNullOrWhiteSpace(username))
                    {
                        // Retrieve NOPID from redis cache
                        var customer = await _redisCacheHelpers.Get<Customer>(username);
                        if (customer != null)
                        {
                            nopId = customer.CustomerProfile.NOPId;
                        }
                    }
                }
            }

            return nopId;
        }

        private void ConvertGstSearchHit(IWebsiteSearchHit hit, IList<LanguageBranch> languageBranches)
        {
            hit.Title = ChangeHighlightTag(hit.Title);
            hit.Snippet = ChangeHighlightTag(hit.Snippet);

            // Attempt to find language name base on language code.
            for (int i = 0; i < hit.OtherLanguages.Length; i++)
            {
                var otherLanguage = hit.OtherLanguages[i];
                var languageBranch = languageBranches.FirstOrDefault(t =>
                    string.Equals(t.LanguageID, otherLanguage.Item1,
                        StringComparison.InvariantCultureIgnoreCase));

                if (languageBranch == null && !string.IsNullOrWhiteSpace(otherLanguage.Item1) && otherLanguage.Item1.Contains('-'))
                {
                    // If we cannot find the language by code, probably the language code has been altered in the format "{TwoLetterISOLanguageName}-{MarketLanguageCode}"
                    // See GetMetaHrefLangs(PublicContentPage currentPage, string urlAuthorityPart) in PageViewContextFactory.cs
                    var languageCode =
                        otherLanguage.Item1.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    languageBranch = languageBranches.FirstOrDefault(t =>
                        string.Equals(t.LanguageID, languageCode,
                            StringComparison.InvariantCultureIgnoreCase));
                }
                if (languageBranch != null)
                    hit.OtherLanguages[i] = new Tuple<string, string>(languageBranch.Name, otherLanguage.Item2);
            }
        }

        private IWebsiteSearchProvider GetSearchProvider()
        {
            return _serviceProvider.TryGetExistingInstance(out IWebsiteSearchProvider provider)
                ? provider : null;
        }

        private IGstSearchProvider GetGstSearchProvider()
        {
            return _serviceProvider.TryGetExistingInstance(out IGstSearchProvider provider)
                ? provider : null;
        }

        private string ChangeHighlightTag(string strSource)
        {
            return string.IsNullOrWhiteSpace(strSource)
                ? strSource
                : Regex.Replace(strSource, "<em>.+<\\/em>", (m) => MatchProcessing(m),
                    RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        private string MatchProcessing(Match match)
        {
            return string.IsNullOrWhiteSpace(match.Value)
                ? string.Empty
                : match.Value.Replace("<em>", "<b>").Replace("</em>", "</b>");
        }
    }
}