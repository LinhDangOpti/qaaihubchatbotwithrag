using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Configuration;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Find.Helpers;
using EPiServer.Globalization;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Business.StructuredData;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Ericsson.Core.Business
{
    public class PageViewContextFactory
    {
        private readonly IContentRepository _contentRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly UrlResolver _urlResolver;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GeneralConfiguration _generalConfiguration;
        private readonly IStructuredDataManager _structuredDataManager;
        private readonly IWebsiteLogger _logger;
        private readonly IWebsiteCache _websiteCache;

        public PageViewContextFactory(IContentRepository contentRepository, UrlResolver urlResolver,
            ISettingRepository settingRepository, IHttpContextAccessor httpContextAccessor,
            GeneralConfiguration generalConfiguration,
            IStructuredDataManager structuredDataManager,
            IWebsiteLogger logger,
            ICachingProviderFactory cachingProviderFactory)
        {
            _contentRepository = contentRepository;
            _urlResolver = urlResolver;
            _settingRepository = settingRepository;
            _httpContextAccessor = httpContextAccessor;
            _generalConfiguration = generalConfiguration;
            _structuredDataManager = structuredDataManager;
            _logger = logger;
            _websiteCache = cachingProviderFactory.Create();
        }

        public virtual LayoutModel CreateLayoutModel(ContentReference currentContentLink, HttpContext requestContext)
        {
            var startPageContentLink = SiteDefinition.Current.StartPage;
            var siteSettingsPage = _settingRepository.SiteSettings;

            // Use the content link with version information when editing the startpage,
            // otherwise the published version will be used when rendering the props below.
            if (currentContentLink.CompareToIgnoreWorkID(startPageContentLink))
            {
                startPageContentLink = currentContentLink;
            }

            // TODO: Construct layout model after start page is available
            var model = new LayoutModel
            {
                GoogleTagManagerKey = siteSettingsPage?.GoogleTagManagerKey,
                GTMContainerID = siteSettingsPage?.GTMContainerID,
                StructuredData = GenerateStructuredData(currentContentLink)
            };

            var user = requestContext.User;
            if (user.Identity?.IsAuthenticated == true && string.IsNullOrWhiteSpace(user.Identity?.GetCompanyFromIdentity()))
            {
                var fullUrl = requestContext.Request.GetEncodedUrl();
                _logger.Error($"CompanyIsMissing, user: {user.Identity?.Name}, URL: {fullUrl}");
            }
            
            UpdateCtrTrackingForLayoutViewModel(currentContentLink, model);
            
            return model;
        }

        public virtual MetaDataModel CreateMetaDataModel(ContentReference contentLink, HttpContext requestContext)
        {
            PublicContentPage currentPage;
            if (!_contentRepository.TryGet<PublicContentPage>(contentLink, out currentPage))
            {
                var metaData = new MetaDataModel();
                metaData.PageId = -1;
                metaData.Created = DateTime.MinValue;
                metaData.Changed = DateTime.MinValue;
                metaData.Issued = DateTime.MinValue;

                return metaData;
            }

            return CreateMetaDataModel(currentPage, requestContext);
        }

        public virtual MetaDataModel CreateMetaDataModel(PublicContentPage currentPage, HttpContext requestContext)
        {
            var siteSettingsPage = _settingRepository.SiteSettings;
            var languageCode = currentPage.Language.Name;
            var url = new Uri(requestContext.Request.GetEncodedUrl());
            var urlAuthorityPart = url.GetComponents(UriComponents.Scheme | UriComponents.StrongAuthority, UriFormat.Unescaped);
            var queryString = url.GetComponents(UriComponents.Query, UriFormat.Unescaped);
            var metaTitle = GetMetaTitle(currentPage);

            var metaData = new MetaDataModel
            {
                Title = metaTitle,
                AppendBrowserTitleSuffix = currentPage.AppendBrowserTitleSuffix,
                Description = GetMetaDescription(currentPage),
                Keywords = currentPage.MetaKeywords != null ? string.Join(",", currentPage.MetaKeywords) :
                    currentPage.HashTags != null ? string.Join(",", currentPage.HashTags) : string.Empty,
                WordCloudKeywords = currentPage.MetaKeywordWordCloud,
                PageName = currentPage.PageName,
                PageId = currentPage.ContentLink.ID,
                PageSegment = currentPage.URLSegment,
                Changed = currentPage.Changed.ToUniversalTime(),
                Created = currentPage.Created.ToUniversalTime(),
            };

            metaData.Location = GetMetaLocation(currentPage);
            metaData.Issued = currentPage.StartPublish?.ToUniversalTime() ?? metaData.Created;
            metaData.LanguageCode = languageCode;
            metaData.ContentType = currentPage.PageTypeName;

            // Set Last-Modified header based on business logic
            SetLastModifiedHeader(currentPage, metaData, requestContext);

            metaData.OpenGraphType = GetOpenGraphType();
            metaData.OpenGraphTitle = metaTitle;
            metaData.OpenGraphDescription = GetOpenGraphDescription(currentPage);
            metaData.OpenGraphSiteName = siteSettingsPage.SiteName ?? string.Empty;

            metaData.OpenGraphUrl = GetOpenGraphUrl(currentPage.ContentLink, currentPage, urlAuthorityPart, languageCode, queryString,
                !currentPage.ContentLink.CompareToIgnoreWorkID(SiteDefinition.Current.StartPage));
            metaData.OpenGraphImage = GetOpenGraphImageUrl(currentPage, urlAuthorityPart);
            metaData.OpenGraphImageAlt = ContentReference.IsNullOrEmpty(currentPage.ShareImage) ? " " : currentPage.ShareImageAlt.Fallback(" ");

            var paramsToKeep = new List<string>();
            
            metaData.RobotsTag = (currentPage.IndexingDisabled || currentPage.ExcludeFromSiteMap) ? Global.RobotConfiguration.NoindexNofollow
                : GetSearchEngineVisibility(currentPage.SearchEngineVisibility);
            if (currentPage is IListingPage listingPage)
            {
                if (listingPage.ParametersToKeep?.Any() == true)
                {
                    paramsToKeep.AddRange(listingPage.ParametersToKeep);
                }

                if (listingPage.FollowParameters?.All(followParam => requestContext.Request.Query.ContainsKey(followParam)) == true)
                {
                    var robotFollowList = new List<string>()
                    {
                        Global.RobotConfiguration.IndexFollow, Global.RobotConfiguration.NoindexFollow
                    };
                    metaData.RobotsTag = robotFollowList.Contains(metaData.RobotsTag)
                        ? Global.RobotConfiguration.NoindexFollow
                        : Global.RobotConfiguration.NoindexNofollow;
                }

            }
            var canonicalUrl = GetCanonicalLink(currentPage.CanonicalLink ?? currentPage.ContentLink, currentPage, urlAuthorityPart, languageCode, queryString,
                !currentPage.ContentLink.CompareToIgnoreWorkID(SiteDefinition.Current.StartPage), paramsToKeep);
            metaData.CanonicalUrl = canonicalUrl;

            metaData.HrefLangs = GetMetaHrefLangs(currentPage, urlAuthorityPart);

            metaData.PageCategoryTags = GetMetaTags(currentPage, nameof(PublicContentPage.ContentTags));
            metaData.PageHashTags = GetHashTags(currentPage);
            metaData.PageTopicTags = GetMetaTags(currentPage, "TopicTags");
            metaData.InternalTags = GetMetaTags(currentPage, nameof(PublicContentPage.InternalTags));
            metaData.ContentTypeTag = currentPage.GetValidContentTypeText(true);
            metaData.FacebookAppId = siteSettingsPage?.FacebookAppId;
            metaData.Contributors = GetContributorTags(currentPage);
            metaData.IsPrioritizedLandingPage = currentPage.IsPrioritizedLandingPage;

            return metaData;
        }

        /// <summary>
        /// Gets the meta href langs (if page has more than one language).
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="urlAuthorityPart">The URL authority part.</param>
        /// <returns></returns>
        private List<Tuple<string, string>> GetMetaHrefLangs(PublicContentPage currentPage, string urlAuthorityPart)
        {
            // Get href langs if page has more than one language version
            var hrefLangs = new List<Tuple<string, string>>();
            if (currentPage.ExistingLanguages.Count() > 1)
            {
                // Check if any of the page's version tagged for global market
                var siteSettingsPage = _settingRepository.SiteSettings;
                var versions = currentPage.ExistingLanguages.Select(t => currentPage.GetPageLanguage(t.Name))
                    .Where(x => x.CheckPublishedStatus(PagePublishedStatus.Published))
                    .Cast<PublicContentPage>().ToList();

                var taggedForGlobalMarket = versions.Any(t =>
                    t.MarketVisible != null &&
                    t.MarketVisible.Any(x => x.ID == siteSettingsPage.GlobalMarketTagPage?.ID));

                var hasEnglishVersion = versions.Any(t => string.Equals(t.Language.Name, Global.SiteMasterLanguage,
                    StringComparison.InvariantCultureIgnoreCase));

                // If page has English version, it is the default "x-default"
                if (hasEnglishVersion)
                {
                    var englishUrl = GetCanonicalLink(currentPage.ContentLink, currentPage, urlAuthorityPart, Global.SiteMasterLanguage);
                    hrefLangs.Add(new Tuple<string, string>(englishUrl, "x-default"));
                }
                else
                {
                    var masterUrl = GetCanonicalLink(currentPage.ContentLink, currentPage, urlAuthorityPart, currentPage.MasterLanguage.Name);
                    hrefLangs.Add(new Tuple<string, string>(masterUrl, "x-default"));
                }

                foreach (var version in versions)
                {
                    var versionUrl = GetCanonicalLink(currentPage.ContentLink, currentPage, urlAuthorityPart, version.Language.Name);
                    hrefLangs.Add(new Tuple<string, string>(versionUrl, version.Language.Name));
                }
            }

            return hrefLangs;
        }

        private Uri GetPageUrl(ContentReference contentLink, PublicContentPage currentPage, string authorityPart,
            string languageCode, string query = null, bool removeTrailing = true, bool getOriginContent = false)
        {

            if (getOriginContent && contentLink.IsContentInNewsProvider())
            {
                var contentLinkClone = contentLink.CreateWritableClone();
                contentLinkClone.ProviderName = string.Empty;
                var originalUrl = _urlResolver.GetUrl(contentLinkClone, languageCode, new VirtualPathArguments()
                {
                    ForceAbsolute = true
                });
                originalUrl = FormatUrl(originalUrl, removeTrailing, query);
                return new Uri(originalUrl);
            }
            var pageUrl = FormatUrl(_urlResolver.GetUrl(contentLink, languageCode), removeTrailing, query);

            // Construct page uri
            var uri = new Uri($"{authorityPart}{pageUrl}");

            return uri;

        }

        private string FormatUrl(string pageUrl, bool removeTrailing, string query)
        {
            return string.IsNullOrWhiteSpace(pageUrl)
                ? string.Empty
                : $"{(removeTrailing ? pageUrl.TrimEnd('/') : pageUrl)}{(!string.IsNullOrWhiteSpace(query) ? $"?{query}" : string.Empty)}";
        }

        private string GetCanonicalLink(ContentReference contentLink, PublicContentPage currentPage, string authorityPart, string languageCode, string query = null, bool removeTrailing = true, IList<string> paramsToKeep = null)
        {
            var pageUrl = GetPageUrl(contentLink, currentPage, authorityPart, languageCode, query, removeTrailing, true);

            // Strip all query string from page's url for canonical link.
            return UrlHelpers.StripQueryStringFromCanonicalUrl(pageUrl, paramsToKeep);
        }

        private string GetOpenGraphUrl(ContentReference contentLink, PublicContentPage currentPage,
            string authorityPart, string languageCode, string query = null, bool removeTrailing = true)
        {
            var pageUrl = GetPageUrl(contentLink, currentPage, authorityPart, languageCode, query, removeTrailing);

            // Strip excess query string from page's url for open graph url.
            return UrlHelpers.StripQueryStringFromOpenGraphUrl(pageUrl, currentPage);
        }

        /// <summary>
        /// Gets the search engine visibility from string, take into account the current environment (INTE, PREP, PROD) & the primary domain (visible to Search Engine) of the site.
        /// </summary>
        /// <param name="searchEngineVisible">The search engine visible string.</param>
        /// <returns></returns>
        private string GetSearchEngineVisibility(string searchEngineVisible)
        {
            var env = _generalConfiguration.Environment;
            // On azure always expects AppSettings.EnvironmentName is not "Development"
            if (string.IsNullOrEmpty(env) || string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase))
                return searchEngineVisible;

            var visibleHostnames = _generalConfiguration.VisibleHostnamePart?.ToLowerInvariant();

            if (_httpContextAccessor.HttpContext != null)
            {
                var currentHost = _httpContextAccessor.HttpContext.Request.Headers["Host"].ToString().ToLowerInvariant();
                var forwardedHost = _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-Host"].ToString().ToLowerInvariant();

                var lstVisibleHosts = new List<string>();
                if (!string.IsNullOrWhiteSpace(visibleHostnames))
                    lstVisibleHosts.AddRange(visibleHostnames.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));

                if (string.Equals(env, "Production", StringComparison.OrdinalIgnoreCase))
                {
                    // Two known hosts on production
                    if (!lstVisibleHosts.Any())
                    {
                        lstVisibleHosts.Add("ericsson.com");
                        lstVisibleHosts.Add("ericsson.ca");
                    }

                    // On Production environment, maximize using IndexFollow for visible Search engine hostnames
                    var currentHostVisible = false;
                    foreach (var host in lstVisibleHosts)
                    {
                        if (!string.IsNullOrEmpty(forwardedHost) && forwardedHost.Contains(host)
                            || string.IsNullOrEmpty(forwardedHost) && currentHost.Contains(host))
                        {
                            currentHostVisible = true;
                            break;
                        }
                    }

                    searchEngineVisible = currentHostVisible
                        ? string.IsNullOrEmpty(searchEngineVisible) ? Global.RobotConfiguration.IndexFollow : searchEngineVisible
                        : Global.RobotConfiguration.NoindexNofollow;

                    return searchEngineVisible;
                }

                // for testing the Robots meta on non-production environment (Integration, Pre-Production)
                if (lstVisibleHosts.Any() && !string.IsNullOrEmpty(searchEngineVisible))
                {
                    // maximize using NoindexNofollow on non-production environment
                    var currentHostVisible = false;
                    foreach (var host in lstVisibleHosts)
                    {
                        if (!string.IsNullOrEmpty(forwardedHost) && forwardedHost.Contains(host)
                            || string.IsNullOrEmpty(forwardedHost) && currentHost.Contains(host))
                        {
                            currentHostVisible = true;
                            break;
                        }
                    }
                    searchEngineVisible = currentHostVisible
                        ? searchEngineVisible : Global.RobotConfiguration.NoindexNofollow;
                }
                else
                {
                    searchEngineVisible = Global.RobotConfiguration.NoindexNofollow;
                }
            }

            return searchEngineVisible;
        }

        public virtual IContent GetSection(ContentReference contentLink)
        {
            var currentContent = _contentRepository.Get<IContent>(contentLink);
            if (currentContent.ParentLink != null && currentContent.ParentLink.CompareToIgnoreWorkID(SiteDefinition.Current.StartPage))
            {
                return currentContent;
            }

            return _contentRepository.GetAncestors(contentLink)
                .OfType<PageData>()
                .SkipWhile(x => x.ParentLink == null || !x.ParentLink.CompareToIgnoreWorkID(SiteDefinition.Current.StartPage))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the meta tags. Caller must supply the property name to get the tags (eg: CategoryTags, TopicTags, InternalTags, etc.).
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns></returns>
        private string GetMetaTags(PublicContentPage currentPage, string fieldName)
        {
            var validTagPages = GetPublishContentsFromPropertyTags<TagPage>(currentPage, fieldName);
            return string.Join(",", validTagPages.Select(_ => _.Name.Trim()));

        }

        /// <summary>
        /// Gets the hash tags.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns></returns>
        private string GetHashTags(PublicContentPage currentPage)
        {
            if (currentPage.HashTags == null || !currentPage.HashTags.Any())
                return string.Empty;
            else
                return string.Join(",", currentPage.HashTags);
        }

        /// <summary>
        /// Gets the meta title (with fallback logic).
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns></returns>
        private string GetMetaTitle(PublicContentPage currentPage)
        {
            var metaTitle = currentPage is ProductPage productPage && !string.IsNullOrWhiteSpace(productPage.BrowserTitle)
                ? productPage.BrowserTitle : currentPage.MetaTitle;

            // Apply fallback base on page type if meta title is empty
            if (string.IsNullOrWhiteSpace(metaTitle))
            {
                if (currentPage is IHasHeroSection pageWithHero)
                {
                    // All page types with hero section, first fallback to hero heading.
                    var contentAreaItem = pageWithHero.HeroSection?.FilteredItems?.FirstOrDefault();
                    if (contentAreaItem != null)
                    {
                        if (_contentRepository.TryGet<BaseHeroBlock>(contentAreaItem.ContentLink, out var heroBlock))
                        {
                            metaTitle = heroBlock.Heading;
                        }
                    }

                    // If hero heading is still empty, base on page type, fallback to heading or page name
                    if (string.IsNullOrWhiteSpace(metaTitle))
                    {
                        if (currentPage is SectionStartPage sectionStartPage)
                        {
                            metaTitle = !string.IsNullOrWhiteSpace(sectionStartPage.ListHeading) ? sectionStartPage.ListHeading : sectionStartPage.Heading;
                        }
                        else if (currentPage is EventMainPage || currentPage is EventPage || currentPage is MarketingLandingPage)
                        {
                            metaTitle = currentPage.Heading;
                        }
                    }
                }
                else if (currentPage is ContributorPage contributorPage)
                {
                    if (!string.IsNullOrWhiteSpace(contributorPage.Heading))
                    {
                        metaTitle = !string.IsNullOrWhiteSpace(contributorPage.Title) ? $"{contributorPage.Heading} - {contributorPage.Title}"
                            : contributorPage.Heading;
                    }
                }
                else if (currentPage is ProductPage portfolio)
                {
                    metaTitle = portfolio.Title;
                }
                else if (currentPage is SpeakerPage speakerPage)
                {
                    metaTitle = speakerPage.SpeakerName is {IsEmpty: false} ? StringHelpers.StripHtmlWithHtmlDecode(speakerPage.SpeakerName.ToString()) : speakerPage.MetaTitle;
                }
                else
                {
                    // Channel partner page uses Channel Partner Name
                    if (currentPage is ChannelPartnerPage channelPartnerPage)
                    {
                        metaTitle = channelPartnerPage.ChannelPartnerName;
                    }

                    if (currentPage is PodcastPage podcastPage)
                    {
                        metaTitle = podcastPage.ListHeading;
                    }

                    // All other page types without hero section, fallback to heading.
                    if (string.IsNullOrWhiteSpace(metaTitle))
                        metaTitle = currentPage.Heading;
                }

                // Finally, if the meta title is still empty, fallback to page name
                if (string.IsNullOrWhiteSpace(metaTitle))
                    metaTitle = currentPage.Name;
            }

            // Add "VIDEO:" as a prefix when sharing a video
            if (_httpContextAccessor.HttpContext != null)
            {
                var videoEntry = _httpContextAccessor.HttpContext.Request.GetVideoEntryFromQueryParameters();

                if (!string.IsNullOrEmpty(videoEntry))
                {
                    metaTitle = "VIDEO: " + metaTitle;
                }
            }

            return metaTitle;
        }

        /// <summary>
        /// Gets the meta description (with fallback logic).
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns></returns>
        private string GetMetaDescription(PublicContentPage currentPage)
        {
            var metaDescription = currentPage.MetaDescription;

            // Apply fallback base on page type if meta description is empty
            if (string.IsNullOrWhiteSpace(metaDescription))
            {
                if (currentPage is IHasHeroSection pageWithHero && !(currentPage is MarketingLandingPage) && !(currentPage is LocationPage))
                {
                    // All page types with hero section, first fallback to hero preamble (except Marketing Landing Page & location page).
                    var contentAreaItem = pageWithHero.HeroSection?.FilteredItems?.FirstOrDefault();
                    BaseHeroBlock heroBlock = null;
                    if (contentAreaItem != null)
                    {
                        _contentRepository.TryGet(contentAreaItem.ContentLink, out heroBlock);
                    }

                    metaDescription = heroBlock?.Property[nameof(SmallHeroBlock.Preamble)]?.Value?.ToString();

                    // If hero preamble is still empty, base on page type, fallback to hero heading, page's preamble or page's heading.
                    if (string.IsNullOrWhiteSpace(metaDescription))
                    {
                        if (currentPage is StartPage || currentPage is BlogStartPage || currentPage is EventMainPage)
                        {
                            metaDescription = heroBlock?.Heading;

                            // Event main page has one more fallback to page's heading.
                            if (string.IsNullOrWhiteSpace(metaDescription) && currentPage is EventMainPage)
                            {
                                metaDescription = currentPage.Heading;
                            }
                        }
                        if (currentPage is SectionStartPage || currentPage is EventPage || currentPage is GenericListPage)
                        {
                            // Section start page, top navigation page, event page & generic listPage fallback to page's preamble, then hero heading & page's heading
                            metaDescription = currentPage.Preamble;
                            if (string.IsNullOrWhiteSpace(metaDescription))
                            {
                                metaDescription = heroBlock?.Heading;
                                if (string.IsNullOrWhiteSpace(metaDescription))
                                {
                                    metaDescription = !string.IsNullOrWhiteSpace(currentPage.Heading) ? currentPage.Heading : currentPage.PageName;
                                }
                            }
                        }
                    }
                }
                // Location page fallback to page's preamble first
                else if (currentPage is LocationPage locationPage)
                {
                    metaDescription = locationPage.Preamble;

                    // Then, fallback to hero heading
                    if (string.IsNullOrWhiteSpace(metaDescription))
                    {
                        var contentAreaItem = locationPage.HeroSection?.FilteredItems?.FirstOrDefault();
                        if (contentAreaItem != null)
                        {
                            if (_contentRepository.TryGet<BaseHeroBlock>(contentAreaItem.ContentLink, out var heroBlock))
                            {
                                metaDescription = heroBlock.Heading;
                            }
                        }
                    }
                }
                else if (currentPage is MarketingLandingPage marketingLanding)
                {
                    // Marketing landing page fallback to extracted 160 characters of main content first
                    if (marketingLanding.MainBody != null && !marketingLanding.MainBody.IsEmpty)
                        metaDescription = TextIndexer.StripHtml(marketingLanding.MainBody.ToString(), 160);

                    // Then, fallback to hero heading & page's heading
                    if (string.IsNullOrWhiteSpace(metaDescription))
                    {
                        var contentAreaItem = marketingLanding.HeroSection?.FilteredItems?.FirstOrDefault();
                        if (contentAreaItem != null)
                        {
                            if (_contentRepository.TryGet<BaseHeroBlock>(contentAreaItem.ContentLink, out var heroBlock))
                            {
                                metaDescription = heroBlock.Heading;
                            }
                        }
                    }

                    if (string.IsNullOrWhiteSpace(metaDescription))
                    {
                        metaDescription = currentPage.Heading;
                    }
                }
                else if (currentPage is LatestNewsPage latestNewsPage)
                {
                    metaDescription = latestNewsPage.Heading;
                }
                else if (currentPage is MiniContentJourneyPage miniContentJourneyPage)
                {
                    metaDescription = miniContentJourneyPage.Contents != null && miniContentJourneyPage.Contents.Any() ?
                        string.Join(",", miniContentJourneyPage.Contents.Select(i => i.Heading)) :
                        miniContentJourneyPage.PageName;
                }
                else
                {
                    // All other page types (Article, blog post, news item, press release, tag, channel partner, video, generic list, channel partner list, contributor, portfolio)
                    metaDescription = currentPage.Preamble;
                    if (string.IsNullOrWhiteSpace(metaDescription))
                    {
                        if (currentPage is ArticlePage || currentPage is BlogPostPage || currentPage is NewsItemBasePage || currentPage is ContributorPage)
                        {
                            if (currentPage.MainBody != null && !currentPage.MainBody.IsEmpty)
                                metaDescription = TextIndexer.StripHtml(currentPage.MainBody.ToString(), 160);
                        }

                        // Product page fallback to extracted text of Description
                        if (currentPage is ProductPage productPage)
                        {
                            if (productPage.Description != null && !productPage.Description.IsEmpty)
                                metaDescription = TextIndexer.StripHtml(productPage.Description.ToString(), 160);
                        }

                        // Channel partner page uses Channel Partner Name
                        if (currentPage is ChannelPartnerPage channelPartnerPage)
                        {
                            metaDescription = channelPartnerPage.ChannelPartnerName;
                        }

                        if (currentPage is PodcastPage podcastPage)
                        {
                            if (podcastPage.MainBody != null && !podcastPage.MainBody.IsEmpty)
                                metaDescription = TextIndexer.StripHtml(podcastPage.MainBody.ToString(), 160);
                        }


                        if (string.IsNullOrWhiteSpace(metaDescription))
                            metaDescription = currentPage.Heading;

                        // Finally, all of these page types fallback to page's name
                        if (string.IsNullOrWhiteSpace(metaDescription))
                            metaDescription = currentPage.Name;
                    }
                }
            }

            return metaDescription;
        }

        /// <summary>
        /// Get the open graph type. The default value is "website"
        /// </summary>
        /// <returns></returns>
        private string GetOpenGraphType()
        {
            // Add "VIDEO:" as a prefix when sharing a video
            if (_httpContextAccessor.HttpContext != null)
            {
                var videoEntry = _httpContextAccessor.HttpContext.Request.GetVideoEntryFromQueryParameters();

                if (!string.IsNullOrEmpty(videoEntry))
                {
                    return "video.movie";
                }
            }

            return "website";
        }

        /// <summary>
        /// Gets the open graph description (with fallback logic).
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns></returns>
        private string GetOpenGraphDescription(PublicContentPage currentPage)
        {
            var opDescription = currentPage.ShareDescription;

            if (string.IsNullOrWhiteSpace(opDescription))
                opDescription = GetMetaDescription(currentPage);

            return opDescription;
        }

        /// <summary>
        /// Gets the open graph image url (share image for metadata). Return null if no image found.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="urlAuthorityPart">The URL authority part.</param>
        /// <param name="returnHtmlMarkup">A flag to return simple image url or html markup</param>
        /// <returns></returns>
        public string GetOpenGraphImageUrl(PublicContentPage currentPage, string urlAuthorityPart, bool returnHtmlMarkup = false)
        {
            var siteSettingsPage = _settingRepository.SiteSettings;

            var imageReference = currentPage.ShareImage;
            if (ContentReference.IsNullOrEmpty(imageReference))
            {
                // If page has hero section, fallback to hero image
                if (currentPage is IHasHeroSection pageWithHero)
                {
                    var contentAreaItem = pageWithHero.HeroSection?.FilteredItems?.FirstOrDefault();
                    if (contentAreaItem != null)
                    {
                        if (_contentRepository.TryGet<BaseHeroBlock>(contentAreaItem.ContentLink, out var heroBlock))
                        {
                            imageReference = heroBlock.BackgroundImage;
                        }
                    }

                    if (ContentReference.IsNullOrEmpty(imageReference))
                    {
                        // Event page has different fallback compare to other page with hero section.
                        if (currentPage is EventPage eventPage)
                        {
                            imageReference = !ContentReference.IsNullOrEmpty(eventPage.MainImage) ? eventPage.MainImage : !ContentReference.IsNullOrEmpty(eventPage.ListImage) ? eventPage.ListImage
                                : siteSettingsPage?.ListingImageFallback;
                        }
                        else
                        {
                            imageReference = siteSettingsPage?.ListingImageFallback;
                        }
                    }
                }
                else
                {
                    if (currentPage is IHasMainImage hasMainImage)
                    {
                        imageReference = hasMainImage.MainImage;
                        if (ContentReference.IsNullOrEmpty(imageReference))
                        {
                            if (currentPage is ListablePage listablePage)
                                imageReference = !ContentReference.IsNullOrEmpty(listablePage.ListImage) ? listablePage.ListImage : siteSettingsPage?.ListingImageFallback;
                        }
                    }
                    else if (currentPage is ContributorPage contributorPage)
                    {
                        imageReference = !ContentReference.IsNullOrEmpty(contributorPage.MainImage) ? contributorPage.MainImage
                            : !ContentReference.IsNullOrEmpty(contributorPage.ListImage) ? contributorPage.ListImage : siteSettingsPage?.ListingImageFallback;
                    }
                    else if (currentPage is PressReleasePage pressReleasePage)
                    {
                        if (pressReleasePage.Images != null && pressReleasePage.Images.Any())
                            imageReference = pressReleasePage.Images.FirstOrDefault();
                        else
                        {
                            imageReference = !ContentReference.IsNullOrEmpty(pressReleasePage.ListImage) ? pressReleasePage.ListImage : siteSettingsPage?.ListingImageFallback;
                        }
                    }

                    else
                    {
                        // Product page require different logic here because its images are external images
                        if (currentPage is ProductPage productPage)
                        {
                            if (!string.IsNullOrWhiteSpace(productPage.Image))
                                return productPage.Image;
                            if (!string.IsNullOrWhiteSpace(productPage.Thumbnail))
                                return productPage.Thumbnail;
                        }
                        else if (currentPage is MarketplaceProductPage marketplaceProductPage)
                        {
                            if (marketplaceProductPage.Thumbnail != null)
                                return marketplaceProductPage.Thumbnail.ToString();
                        }
                        else if (currentPage is CompanyPage companyPage)
                        {
                            if (!string.IsNullOrWhiteSpace(companyPage.Logo))
                                return companyPage.Logo;
                        }

                        // Finally, all of the remaining page type fallback to default image
                        imageReference = siteSettingsPage?.ListingImageFallback;
                    }
                }
            }

            if (!ContentReference.IsNullOrEmpty(imageReference))
            {
                if (returnHtmlMarkup)
                {
                    return imageReference.GetResponsiveImageData(Global.ResponsiveImageTypes.ListPage, null, null, null, null, null)
                        .GetHtmlMarkup(false);
                }

                var pathToImage = UrlResolver.Current.GetUrl(imageReference);

                //in some cases, editor duplicates content from another site. So that, the image comes from original site instead of current site.
                //that is why pathToImage variable will be absolute URL.
                if (pathToImage.Contains("http"))
                    return pathToImage;

                return new Uri($"{urlAuthorityPart}{pathToImage}").ToString();
            }
            return null;
        }

        private string GetMetaLocation(PublicContentPage currentPage)
        {

            if (currentPage.MarketVisible?.Any() != true)
            {
                if(_contentRepository.TryGetPublishedContent<MarketTagPage>(
                       _settingRepository.SiteSettings.GlobalMarketTagPage, out var globalTagPage))
                {
                    return globalTagPage.LanguageCode;
                
                }

                return string.Empty;
            }
          

            var locations = new List<string>();

            foreach (var contentReference in currentPage.MarketVisible)
            {

                if (_contentRepository.TryGetPublishedContent<MarketTagPage>(contentReference, out var marketTagPage))
                {
                    //Add language code of child nodes. Ex: add "North America" both US and CA should be added to the tag (ignore region's language code)
                    var children = _contentRepository.GetChildren<MarketTagPage>(contentReference, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).ToList();

                    if (children.Any())
                    {
                        foreach (var child in children)
                        {
                            if (!string.IsNullOrEmpty(child.LanguageCode))
                                locations.Add(child.LanguageCode.Trim());
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(marketTagPage.LanguageCode))
                            locations.Add(marketTagPage.LanguageCode.Trim());
                    }
                }

            }

            return string.Join(",", locations).ToUpper();
        }

        private string GetContributorTags(PublicContentPage currentPage)
        {
            var validPages = GetPublishContentsFromPropertyTags<ContributorPage>(currentPage, "ContributorTags");
            return string.Join(",", validPages.Select(_ => _.ContentLink.ID));
        }

        private IEnumerable<T> GetPublishContentsFromPropertyTags<T>(IContentData currentPage, string fieldName)
            where T : IContent
        {
            var tagContentRef = currentPage.Property[fieldName];
            if (tagContentRef == null)
            {
                return [];
            }

            if (tagContentRef.Value is not IList<ContentReference> contentReferences || !contentReferences.Any())
            {
                return [];
            }

            var validContentReferences = contentReferences
                .Where(c => !ContentReference.IsNullOrEmpty(c))
                .ToList();

            if (validContentReferences.Count == 0)
            {
                return [];
            }

            var defaultLoadOption =
                new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster(ContentLanguage.PreferredCulture));
            var validContents = _contentRepository.GetItems(validContentReferences, defaultLoadOption).OfType<T>()
                .Where(_ => _.IsContentPublished());

            return validContents;
        } 

        /// <summary>
        /// Set click through rate tracking for current page
        /// </summary>
        /// <param name="currentContentLink"></param>
        /// <param name="model"></param>
        private void UpdateCtrTrackingForLayoutViewModel(ContentReference currentContentLink, LayoutModel model)
        {
            var siteSettingsPage = _settingRepository.SiteSettings;
            if (siteSettingsPage?.ClickThroughRateContainer == null ||
                siteSettingsPage.ClickThroughRateContainer.IsEmpty)
            {
                model.EnableCTRTracking = false;
            }
            else
            {
                model.EnableCTRTracking = siteSettingsPage.ClickThroughRateContainer.Items.Any(contentAreaItem => contentAreaItem.ContentLink.ID == currentContentLink.ID);
            }
            
            if (siteSettingsPage?.ClickTrackingContainer == null ||
                siteSettingsPage.ClickTrackingContainer.IsEmpty)
            {
                model.EnableClickTracking = false;
            }
            else
            {
                model.EnableClickTracking = siteSettingsPage.ClickTrackingContainer.Items.Any(contentAreaItem => contentAreaItem.ContentLink.ID == currentContentLink.ID);
            }
        }

        private string GenerateStructuredData(ContentReference currentContentLink)
        {
            try
            {
                if (!_contentRepository.TryGet(currentContentLink, out PublicContentPage currentPage)) return null;

                var cacheKey = $"PageViewContextFactory.GenerateStructuredData_pageId:{currentContentLink.ID}_language:{currentPage.Language.Name}";

                if (_websiteCache.Get(cacheKey) is string structuredDataCacheValue)
                    return structuredDataCacheValue;

                List<string> structuredDataCollection = new List<string>();

                switch (currentPage)
                {
                    case BlogPostPage or NewsItemBasePage:
                        {
                            var articleStructuredData = _structuredDataManager.GetArticle(currentPage);

                            if (!string.IsNullOrEmpty(articleStructuredData))
                                structuredDataCollection.Add(articleStructuredData);
                            break;
                        }
                    case PodcastPage podcastPage:
                        {
                            var podcastStructuredData = _structuredDataManager.GetPodcast(podcastPage);

                            if (!string.IsNullOrEmpty(podcastStructuredData))
                                structuredDataCollection.Add(podcastStructuredData);

                            break;
                        }
                    case StartPage:
                        var schemaOrganization = _structuredDataManager.GetOrganization();
                        if (!string.IsNullOrEmpty(schemaOrganization))
                        {
                            structuredDataCollection.Add(schemaOrganization);
                        }
                        break;
                    case EventPage eventPage:
                        var eventStructuredData = _structuredDataManager.GetEvent(eventPage);
                        
                        if(!string.IsNullOrEmpty(eventStructuredData))
                            structuredDataCollection.Add(eventStructuredData);
                        
                        break;
                }

                if (currentPage is not StartPage)
                {
                    var breadcrumb = _structuredDataManager.GetBreadcrumb(currentPage);

                    if (!string.IsNullOrEmpty(breadcrumb))
                        structuredDataCollection.Add(breadcrumb);
                }

                //Add FAQ schema
                var faqSchema = _structuredDataManager.GetFaq(currentPage);
                if (!string.IsNullOrEmpty(faqSchema))
                    structuredDataCollection.Add(faqSchema);

                var structuredData = "";
                if (structuredDataCollection.Any())
                {
                    structuredData = $"[{string.Join(',', structuredDataCollection)}]";
                }
                _websiteCache.Insert(cacheKey, structuredData, _websiteCache.GetCacheEvictionPolicy());

                return structuredData;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Unable to generate structured data of page: {currentContentLink.ID}");
            }

            return null;
        }

        private void SetLastModifiedHeader(PublicContentPage currentPage, MetaDataModel metaData, HttpContext requestContext)
        {
            try
            {
                requestContext.Response.Headers["Last-Modified"] = metaData.Changed.ToUniversalTime().ToString("R");
            }
            catch (Exception ex)
            {
                // Log error but don't fail the request
                _logger.Error(ex, $"Failed to set Last-Modified header for page {currentPage.ContentLink.ID}");
            }
        }
    }
}
