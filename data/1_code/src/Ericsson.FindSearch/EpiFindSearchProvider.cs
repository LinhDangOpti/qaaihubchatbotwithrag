using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using EPiServer.Find.Framework.Statistics;
using EPiServer.Find.UnifiedSearch;
using Ericsson.Configuration.CachingRules;
using Ericsson.Core;
using Ericsson.Core.Models.Search;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Search;
using Microsoft.AspNetCore.Http;

namespace Ericsson.FindSearch
{
    public class EpiFindSearchProvider : IWebsiteSearchProvider
    {
        private readonly ISettingRepository _settingsRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CachingRuleSection _cachingRuleSection;

        public EpiFindSearchProvider(CachingRuleSection cachingRuleSection,
            ISettingRepository settingRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _cachingRuleSection = cachingRuleSection;
            _settingsRepository = settingRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public IWebsiteSearchResult Search(IWebsiteSearchRequest request)
        {
            var result = new WebsiteSearchResult()
            {
                Hits = new List<IWebsiteSearchHit>(),
                Request = request,
                TotalHits = 0
            };

            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return result;
            }

            var newsBoost = GetNewsBoostingValue();

            // If there is language parameter passed to the search request, search in that branch only.
            var unifiedSearch = string.IsNullOrWhiteSpace(request.Language) ?
                SearchClient.Instance.UnifiedSearchFor(WebUtility.UrlEncode(request.Query)) :
                SearchClient.Instance.UnifiedSearchFor(WebUtility.UrlEncode(request.Query),
                    SearchClient.Instance.Settings.Languages.GetSupportedLanguage(request.Language)).InLanguageBranch(request.Language);

            var searchQuery = unifiedSearch
                // use SearchTypeName to distinguish between site and external crawled content
                .BoostMatching(s => s.SearchTypeName.MatchCaseInsensitive("Page")
                                    & !(s.SearchHitTypeName.AnyWordBeginsWith("PressRelease")
                                        | s.SearchHitTypeName.AnyWordBeginsWith("News")), GetBoostingValue())
                // Boost the News & PressRelease
                .BoostMatching(s => s.SearchHitTypeName.AnyWordBeginsWith("PressRelease")
                                    | s.SearchHitTypeName.AnyWordBeginsWith("News"), newsBoost)
                .BoostMatching(s => (s.SearchHitTypeName.AnyWordBeginsWith("PressRelease")
                                     | s.SearchHitTypeName.AnyWordBeginsWith("News"))
                                    & s.SearchPublishDate.LessThan(DateTime.Today.AddYears(-1))
                    , newsBoost < 1 ? newsBoost * 2 : 1)    // the older should not have higher boost
                .UsingSynonyms()
                .Filter(t => BuildExcludeDeletedFilter())
                .OverrideCurrentLanguage(Language.None) // can work only without FilterForVisitor in conventions
                .StaticallyCacheFor(GetCacheTimeSpan())
                .Skip(request.Page > 1 ? (request.Page - 1) * request.PerPage : 0)
                .Take(request.PerPage)
                .ApplyBestBets();

            // obey DNT - Not track when value equals 1
            var doNotTrackHeader = _httpContextAccessor.HttpContext.Request.Headers["DNT"].ToString();
            if (doNotTrackHeader == null || doNotTrackHeader.Equals("0"))
            {
                searchQuery = searchQuery.Track();
            }

            var hitSpec = new HitSpecification
            {
                PreTagForAllHighlights = "<b>",
                PostTagForAllHighlights = "</b>",
                HighlightTitle = true,
                HighlightExcerpt = false,   // NOTE: un-highlight until full control the HighlightExcerpt #900
                ExcerptLength = 255
            };

            var results = searchQuery.GetResult(hitSpec);
            result.TotalHits = results.TotalMatching;
            ((List<IWebsiteSearchHit>)result.Hits).AddRange(results.Select(r => Cast(r)));

            return result;
        }

        private WebsiteSearchHit Cast(UnifiedSearchHit hit)
        {
            var searchHit = new WebsiteSearchHit
            {
                BreadCrumb = string.Empty,
                Date = hit.PublishDate.HasValue ? hit.PublishDate.Value.ToString(Global.DateTimeFormats.DateFilterFormat, CultureInfo.InvariantCulture) : string.Empty,
                IsPromoted = hit.HitTypeName == "promoted",
                Snippet = hit.Excerpt,
                Target = string.IsNullOrWhiteSpace(hit.FileExtension) ? string.Empty : "_blank",
                Title = hit.Title
            };

            var qIndex = hit.Url.IndexOf("?");
            var leftPart = qIndex > 0 ? hit.Url.Substring(0, qIndex) : hit.Url;
            var rightPart = qIndex > 0 ? hit.Url.Substring(qIndex + 1) : string.Empty;

            searchHit.TrackUrl = hit.Url;
            searchHit.Url = leftPart;

            return searchHit;
        }

        private TimeSpan GetCacheTimeSpan()
        {
            var cachingRule = _cachingRuleSection.Rules.FirstOrDefault(t => t.Name == "FindResults");

            return cachingRule != null && cachingRule.TimeSpanSeconds > 0 ?
                TimeSpan.FromSeconds(cachingRule.TimeSpanSeconds) : TimeSpan.Zero;
        }

        private int GetBoostingValue()
        {
            var settingsPage = _settingsRepository.SiteSettings;
            return settingsPage != null && settingsPage.SiteContentBoosting > 1 ?
                settingsPage.SiteContentBoosting : 2;
        }

        private int GetNewsBoostingValue()
        {
            var settingsPage = _settingsRepository.SiteSettings;
            return settingsPage != null ? settingsPage.NewsBoosting : 1;
        }

        /// <summary>
        /// Builds the exclude deleted filter for unified search.
        /// </summary>
        /// <returns></returns>
        private FilterBuilder<ISearchContent> BuildExcludeDeletedFilter()
        {
            // First check if the type is not IContent, if it is not IContent, skip the deleted filter
            var filter = SearchClient.Instance.BuildFilter<ISearchContent>();
            filter = filter.And(t => !t.MatchTypeHierarchy(typeof(IContent)));

            // If the type is IContent, added filter to make sure it is not deleted content
            var excludeDeletedIContentFilter = SearchClient.Instance.BuildFilter<ISearchContent>();
            excludeDeletedIContentFilter = excludeDeletedIContentFilter.And(t => t.MatchTypeHierarchy(typeof(IContent)));
            excludeDeletedIContentFilter = excludeDeletedIContentFilter.And(t => ((IContent)t).IsDeleted.Match(false));

            filter = filter.Or(t => excludeDeletedIContentFilter);

            return filter;
        }
    }
}
