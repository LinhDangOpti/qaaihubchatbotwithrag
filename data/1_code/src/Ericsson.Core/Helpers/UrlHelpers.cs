#nullable enable
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Find.Cms;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace Ericsson.Core.Helpers
{
    public static class UrlHelpers
    {
        private static ISettingRepository _settingRepo => ServiceLocator.Current.GetInstance<ISettingRepository>();

        private static IWebsiteCache _websiteCache =>
            ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();

        private static IContentLoader _contentLoader => ServiceLocator.Current.GetInstance<IContentLoader>();

        private static IContextModeResolver _contextModeResolver =>
            ServiceLocator.Current.GetInstance<IContextModeResolver>();

        private static IHttpContextAccessor _httpContextAccessor =>
            ServiceLocator.Current.GetInstance<IHttpContextAccessor>();

        private static IUrlResolver _urlResolver => ServiceLocator.Current.GetInstance<IUrlResolver>();

        private static ISiteDefinitionResolver _siteDefinitionResolver =>
            ServiceLocator.Current.GetInstance<ISiteDefinitionResolver>();

        /// <summary>
        /// Returns the target URL for a ContentReference. Respects the page's shortcut setting
        /// so if the page is set as a shortcut to another page or an external URL that URL
        /// will be returned.
        /// </summary>
        public static HtmlString PageLinkUrl(this UrlHelper urlHelper, ContentReference contentLink)
        {
            if (ContentReference.IsNullOrEmpty(contentLink))
            {
                return HtmlString.Empty;
            }

            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            var page = contentLoader.Get<PageData>(contentLink);

            return PageLinkUrl(urlHelper, page);
        }

        /// <summary>
        /// Returns the target URL for a page. Respects the page's shortcut setting
        /// so if the page is set as a shortcut to another page or an external URL that URL
        /// will be returned.
        /// </summary>
        public static HtmlString PageLinkUrl(this UrlHelper urlHelper, PageData page)
        {
            var urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();
            switch (page.LinkType)
            {
                case PageShortcutType.Normal:
                case PageShortcutType.FetchData:
                    return new HtmlString(urlResolver.GetUrl(page.ContentLink));

                case PageShortcutType.Shortcut:
                    var shortcutProperty = page.Property["PageShortcutLink"] as PropertyPageReference;
                    if (shortcutProperty != null && !ContentReference.IsNullOrEmpty(shortcutProperty.ContentLink))
                    {
                        return urlHelper.PageLinkUrl(shortcutProperty.ContentLink);
                    }

                    break;

                case PageShortcutType.External:
                    return new HtmlString(page.LinkURL);
            }

            return HtmlString.Empty;
        }

        /// <summary>
        /// Gets the friendly URL of a content.
        /// </summary>
        /// <param name="content">The content.</param>
        /// <param name="language">CultureInfo.Name.</param>
        /// <returns></returns>
        public static string GetFriendlyUrl(this IContent content, string language = null)
        {
            var urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();
            return urlResolver.GetUrl(content.ContentLink, language);
        }

        public static string GetFriendlyUrl(this ContentReference contentReference)
        {
            if (contentReference == null)
                return string.Empty;

            var urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();
            return urlResolver.GetUrl(contentReference);
        }

        public static string GetNonVersionedAssetUrl(this string assetUrl)
        {
            return !assetUrl.StartsWith("/assets", StringComparison.InvariantCultureIgnoreCase)
                ? assetUrl.Substring(7)
                : assetUrl;
        }

        public static IContent GetAssetContent(this string assetUrl)
        {
            var nonVersionedUrl = assetUrl.GetNonVersionedAssetUrl();
            return UrlResolver.Current.Route(new UrlBuilder(new Uri(nonVersionedUrl, UriKind.Relative)));
        }

        public static string GetAuthorityPart(this HttpRequest request)
        {
            return new Uri(request.GetEncodedUrl()).GetLeftPart(UriPartial.Authority);
        }

        /// <summary>
        /// Updates the query string in the provided url with new value.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="paramName">Name of the parameter.</param>
        /// <param name="paramValue">The parameter value.</param>
        /// <returns></returns>
        public static Uri UpdateQueryString(Uri url, string paramName, string paramValue)
        {
            var qs = HttpUtility.ParseQueryString(url.Query);
            if (string.IsNullOrWhiteSpace(paramValue))
            {
                qs.Remove(paramName);
            }
            else
            {
                qs.Set(paramName, paramValue);
            }

            var uriBuilder = new UriBuilder(url) { Query = qs.ToString() };
            var newUri = uriBuilder.Uri;

            return newUri;
        }

        /// <summary>
        /// Strips the query strings from open graph URL (og:url) (only allow the listing query strings).
        /// </summary>
        /// <param name="uri">The URI.</param>
        /// <param name="publicContentPage">The public content page.</param>
        /// <returns></returns>
        public static string StripQueryStringFromOpenGraphUrl(Uri uri, PublicContentPage publicContentPage)
        {
            var qs = HttpUtility.ParseQueryString(uri.Query);

            // Get list of allowed listing query string. Any thing in the query if not allowed in the list will be removed from canonical url.
            var allowedQueryStrings =
                publicContentPage is GenericListPage || publicContentPage is LatestNewsPage ||
                publicContentPage is BlogStartPage || publicContentPage is TagPage
                    ? typeof(Global.ListingQueryStrings)
                        .GetFields()
                        .Select(a => a.GetRawConstantValue().ToString())
                        .ToList()
                    : new List<string>();
            allowedQueryStrings.Add(Global.VideoDialogConstants.QueryParamName);

            foreach (var key in qs.AllKeys)
            {
                if (!allowedQueryStrings.Contains(key, StringComparer.InvariantCultureIgnoreCase))
                {
                    uri = UpdateQueryString(uri, key, null);
                }
            }

            return uri.ToString();
        }

        /// <summary>
        /// Strips the query strings from canonical url (remove all query string).
        /// </summary>
        /// <param name="uri">The URI.</param>
        /// <param name="paramsToKeep"></param>
        /// <returns></returns>
        public static string StripQueryStringFromCanonicalUrl(Uri uri, IList<string> paramsToKeep = null)
        {
            var qs = HttpUtility.ParseQueryString(uri.Query);
            paramsToKeep ??= new List<string>();
            foreach (var key in qs.AllKeys.Where(k =>
                         !paramsToKeep.Any(n => n.Equals(k, StringComparison.InvariantCultureIgnoreCase))))
            {
                uri = UpdateQueryString(uri, key, null);
            }

            return uri.ToString();
        }

        /// <summary>
        /// Converts all links in the Xhtml string to point to prefered language (current language if the link is internal link).
        /// Note: If the link has a language explicitly set (via epslanguage query string), it won't be converted to prefered language).
        /// Note: This method use caching to reduce load time, the cache dependent content & property name must be passed.
        /// </summary>
        /// <param name="xhtmlString">The XHTML string.</param>
        /// <param name="cacheDependentContent">The reference to the content which contains the XHTML string (for cache entry dependency)</param>
        /// <param name="propertyName">Name of the property</param>
        /// <returns></returns>
        public static XhtmlString ToPreferedLanguageLinks(this XhtmlString xhtmlString,
            ContentReference cacheDependentContent, string propertyName)
        {
            var culture = ContentLanguage.PreferredCulture;
            var siteSettings = _settingRepo.SiteSettings;

            // Attempting to cache the generated url. EPiServer context mode must be taken into account
            var cacheKey =
                $"XhtmlConvertedLinksCache_ContextMode:{_contextModeResolver.CurrentMode}_SiteSettingsPage:{siteSettings?.ContentLink.ID}_ContentId:{cacheDependentContent?.ID}_Language:{culture?.Name}_Property:{propertyName}";
            if (_websiteCache.Get(cacheKey) is XhtmlString convertedXhtmlString)
            {
                return convertedXhtmlString;
            }

            if (xhtmlString == null || xhtmlString.IsEmpty)
                return xhtmlString;

            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            var result = new StringBuilder();

            // Construct list of cache dependency (contents & ancestors)
            var cacheDependentContents = new List<ContentReference>
            {
                cacheDependentContent
            };

            foreach (var fragment in xhtmlString.Fragments)
            {
                var urlFragment = fragment as UrlFragment;
                if (urlFragment != null)
                {
                    var routedContent =
                        UrlResolver.Current.Route(new UrlBuilder(urlFragment.InternalFormat)) as PageData;
                    if (routedContent != null)
                    {
                        // Add all ancestor to the cache root dependency list, because when the ancestor changes, the url to the content may change.
                        var ancestors = _contentLoader.GetAncestors(routedContent.ContentLink);
                        cacheDependentContents.AddRange(ancestors.Select(t => t.ContentLink));
                        cacheDependentContents.Add(routedContent.ContentLink);

                        if (contentLoader.TryGet<PageData>(routedContent.ContentLink,
                                new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()),
                                out var preferedContent))
                        {
                            var urlBuilder = new UrlBuilder(urlFragment.InternalFormat);
                            var queryCollection = urlBuilder.QueryCollection;
                            if (queryCollection["epslanguage"] == null)
                            {
                                queryCollection.Add("epslanguage", preferedContent.Language.Name);
                                result.Append(new UrlFragment(urlBuilder.ToString()).InternalFormat);
                            }
                            else
                            {
                                result.Append(fragment.InternalFormat);
                            }
                        }
                    }
                    else
                        result.Append(fragment.InternalFormat);
                }
                else
                {
                    result.Append(fragment.InternalFormat);
                }
            }

            convertedXhtmlString = new XhtmlString(result.ToString());

            _websiteCache.Insert(cacheKey, convertedXhtmlString,
                _websiteCache.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));


            return convertedXhtmlString;
        }

        /// <summary>
        /// Renders the footer link item collection.
        /// </summary>
        /// <param name="helper">The helper.</param>
        /// <param name="collection">The collection.</param>
        /// <param name="columnName">The link column property name (used for caching)</param>
        /// <returns></returns>
        public static HtmlString RenderFooterLinkItemCollection(this IHtmlHelper helper, LinkItemCollection collection,
            string columnName = "")
        {
            var settingsPage = _settingRepo.SiteSettings;
            var culture = ContentLanguage.PreferredCulture;

            // Attempting to cache the generated url.
            var cacheKey =
                $"FooterLinkColumnCache_ContextMode:{_contextModeResolver.CurrentMode}_SiteSettingsPage:{settingsPage?.ContentLink.ID}_Language:{culture?.Name}_Column:{columnName}";
            if (_websiteCache.Get(cacheKey) is StringBuilder stringToRender)
            {
                return new HtmlString(stringToRender.ToString());
            }

            if (collection == null || collection.Count == 0)
                return HtmlString.Empty;

            // Construct list of cache dependency (contents & ancestors)
            var cacheDependentContents = new List<ContentReference>
            {
                settingsPage?.ContentLink
            };
            var cacheDependentRoots = new List<ContentReference>();

            stringToRender = new StringBuilder();
            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            foreach (var linkItem in collection)
            {
                // Check if linkItem is external link, if it is, add the icon-launch at the end of the anchor tag
                if (linkItem.ReferencedPermanentLinkIds.Count == 0)
                {
                    stringToRender.Append(
                        $"<a href=\"{linkItem.Href}\" title=\"{linkItem.Title}\" target=\"_blank\" data-menu-click=\"{linkItem.Text}\">{linkItem.Text} <span class=\"icon icon-launch\"></span></a>");
                }
                else
                {
                    var targetContent = UrlResolver.Current.Route(new UrlBuilder(linkItem.Href)) as IContent;
                    if (targetContent != null && targetContent.IsContentPublished())
                    {
                        // Add all ancestor to the cache root dependency list, because when the ancestor changes, the url to the content may change.
                        var ancestors = _contentLoader.GetAncestors(targetContent.ContentLink);
                        cacheDependentRoots.AddRange(ancestors.Select(t => t.ContentLink));
                        cacheDependentContents.Add(targetContent.ContentLink);

                        // Check if target content is under current site,
                        // If it is not under current site, render the launcher icon at the end of anchor tag.
                        if (contentLoader.TryGet<IContent>(targetContent.ContentLink,
                                new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()),
                                out var preferedContent))
                        {
                            var targetUrl =
                                UrlResolver.Current.GetUrl(new UrlBuilder(linkItem.Href), ContextMode.Default);

                            if (preferedContent.Ancestors().Contains(ContentReference.StartPage?.ID.ToString()) ||
                                preferedContent is MediaData
                                || preferedContent.ContentLink.CompareToIgnoreWorkID(ContentReference.StartPage))
                            {
                                stringToRender.Append(
                                    $"<a href=\"{targetUrl}\" data-menu-click=\"{linkItem.Text}\">{linkItem.Text}</a>");
                            }
                            else
                            {
                                stringToRender.Append(
                                    $"<a href=\"{targetUrl}\" title=\"{linkItem.Title}\" target=\"_blank\" data-menu-click=\"{linkItem.Text}\">{linkItem.Text} <span class=\"icon icon-launch\"></span></a>");
                            }
                        }
                    }
                }
            }

            _websiteCache.Insert(cacheKey, stringToRender,
                _websiteCache.GetCacheEvictionPolicy(cacheDependentRoots, cacheDependentContents));

            return new HtmlString(stringToRender.ToString());
        }

        /// <summary>
        /// Extract the remaining url of linkItem
        /// </summary>
        /// <param name="linkItem"></param>
        /// <returns></returns>
        public static string ExtractRemainingPath(this LinkItem linkItem)
        {
            if (linkItem == null)
                return string.Empty;

            var path = linkItem.Href;
            if (path.Contains("epsremainingpath"))
            {
                var query = path.Split('?').Length > 1 ? path.Split('?')[1] : "";
                if (query.StartsWith("epsremainingpath"))
                {
                    var encoded = query.Split('=').Length > 1 ? query.Split('=')[1] : "";
                    var decoded = WebUtility.UrlDecode(encoded);
                    return $"?{decoded}";
                }
            }
            else
            {
                var url = new Url(linkItem.Href);
                return $"{url.Query}{url.Fragment}";
            }

            return path.Split('?').Length > 1 ? path.Substring(path.IndexOf('?')) : "";
        }

        /// <summary>
        /// Extract the remaining url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string ExtractRemainingPath(this Url url)
        {
            if (url == null)
                return string.Empty;

            var path = url.Query;
            if (path.Contains("epsremainingpath"))
            {
                var query = path.Split('?').Length > 1 ? path.Split('?')[1] : "";
                if (query.StartsWith("epsremainingpath"))
                {
                    var encoded = query.Split('=').Length > 1 ? query.Split('=')[1] : "";
                    var decoded = WebUtility.UrlDecode(encoded);
                    return $"?{decoded}";
                }
            }
            else
            {
                return $"{url.Query}{url.Fragment}";
            }

            return path;
        }

        public static bool IsExternal(this Url url)
        {
            var isExternal = true;

            if (url != null && !url.IsEmpty())
            {
                var routedContent = UrlResolver.Current.Route(new UrlBuilder(url));

                if (routedContent != null && routedContent.IsContentPublished())
                {
                    isExternal =
                        !(routedContent.Ancestors().Contains(ContentReference.StartPage?.ID.ToString())
                          || routedContent is MediaData ||
                          routedContent.ContentLink.CompareToIgnoreWorkID(ContentReference.StartPage));
                }
            }

            return isExternal;
        }

        public static bool IsMediaData(this Url url)
        {
            if (url == null || url.IsEmpty())
                return false;

            var routedContent = UrlResolver.Current.Route(new UrlBuilder(url));

            if (routedContent != null && routedContent.IsContentPublished())
            {
                return routedContent is MediaData;
            }

            return false;
        }

        /// <summary>
        /// Gets the purge urls for the specified content. CDN purge domains are configured in site settings page, with fallback to primary host of site definition entry in Admin -&gt; Manage Websites section.
        /// </summary>
        /// <param name="content">The content instance.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public static List<string> GetCdnPurgeUrls(this IContent content)
        {
            // We need to purge all language version of the content (the content may have "Available in Language" section)
            var friendlyUrlList = new List<string>();
            if (content is ILocalizable localizable)
            {
                foreach (var language in localizable.ExistingLanguages)
                {
                    if (_contentLoader.TryGet(content.ContentLink, language, out IContent langVersion))
                    {
                        var friendlyUrl = GetFriendlyUrl(langVersion, (langVersion as ILocalizable)?.Language.Name);
                        if (!string.IsNullOrEmpty(friendlyUrl))
                            friendlyUrlList.Add(friendlyUrl);
                    }
                }
            }
            else
            {
                friendlyUrlList.Add(GetFriendlyUrl(content.ContentLink));
            }

            var purgeList = new List<string>();
            var akamaiPurgeDomains = GetCdnPurgeDomains(content.ContentLink);

            foreach (var friendlyUrl in friendlyUrlList)
            {
                // Check if page url is absolute, remove the left path
                var contentUrl = friendlyUrl;
                if (Uri.TryCreate(friendlyUrl, UriKind.Absolute, out var result))
                {
                    contentUrl = result.PathAndQuery;
                }

                if (akamaiPurgeDomains.Any())
                {
                    foreach (var akamaiPurgeDomain in akamaiPurgeDomains)
                    {
                        // Our site is on HTTPS.
                        purgeList.Add($"https://{akamaiPurgeDomain}{contentUrl}");
                    }
                }
                else
                {
                    // If no domain found in site settings & site definition's primary host
                    // Return result of GetFriendlyUrl
                    purgeList.Add(friendlyUrl);
                }
            }

            return purgeList;
        }

        /// <summary>Gets the akamai purge domains base on a content, and the friendly host generated from the content's friendly url.</summary>
        /// <param name="contentLink">The content.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public static List<string> GetCdnPurgeDomains(ContentReference contentLink)
        {
            var akamaiPurgeDomains = new List<string>();

            var settingsPage = _settingRepo.GetSiteSettingsForContent(contentLink);
            if (settingsPage?.CdnPurgeDomains != null && settingsPage.CdnPurgeDomains.Any())
            {
                akamaiPurgeDomains.AddRange(settingsPage.CdnPurgeDomains);
            }
            else
            {
                // If akamai purge domains are not configured in site settings page, 
                // retrieve the primary domain of the site.
                ISiteDefinitionResolver _siteDefinitionResolver =
                    ServiceLocator.Current.GetInstance<ISiteDefinitionResolver>();
                var site = _siteDefinitionResolver.GetByContent(contentLink, true);
                if (site != null)
                {
                    var primaryHost = site.Hosts.FirstOrDefault(t => t.Type == HostDefinitionType.Primary);
                    akamaiPurgeDomains.Add(primaryHost != null ? primaryHost.Name : site.SiteUrl.Host);
                }
            }

            return akamaiPurgeDomains;
        }

        /// <summary>
        /// Build absolute url based on HttpContext.Request. If the input is a relative url, return it as is.
        /// </summary>
        /// <param name="urlString">A relative or absolute url.</param>
        /// <returns></returns>
        public static string? BuildAbsoluteUrl(this string urlString)
        {
            if (string.IsNullOrEmpty(urlString))
            {
                return null;
            }

            var uri = new Uri(urlString, UriKind.RelativeOrAbsolute);
            if (uri.IsAbsoluteUri)
                return urlString;

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                var uriCurrentRequest = new Uri(httpContext.Request.GetEncodedUrl(), UriKind.Absolute);
                return $"{uriCurrentRequest.Scheme}://{uriCurrentRequest.Authority}{urlString}";
            }

            return urlString;
        }

        /// <summary>
        /// Get absolute url of media with no versioning path. Url will be in primary domain.
        /// </summary>
        /// <param name="contentLink"></param>
        /// <returns></returns>
        public static Uri GetPublicUri(this ContentReference contentLink)
        {
            var publicDomain = GetCdnPurgeDomains(contentLink).FirstOrDefault();
            if (string.IsNullOrEmpty(publicDomain))
            {
                throw new Exception($"Could not get public domain for content id: '{contentLink.ID}'.");
            }

            var assetRelativePath = contentLink.GetFriendlyUrl().GetNonVersionedAssetUrl();
            var httpContext = _httpContextAccessor.HttpContext;
            string scheme = null;
            if (httpContext != null)
            {
                var uriCurrentRequest = new Uri(httpContext.Request.GetEncodedUrl(), UriKind.Absolute);
                scheme = uriCurrentRequest.Scheme;
            }

            var absolutePrimaryUri = new Uri($"{scheme ?? "https"}://{publicDomain}{assetRelativePath}");
            return absolutePrimaryUri;
        }

        public static List<ListItemModel> ToListItemModels(this LinkItemCollection collection)
        {
            if (collection == null || !collection.Any())
                return null;

            var items = new List<ListItemModel>();

            foreach (var link in collection)
            {
                var listItem = new ListItemModel
                {
                    LinkText = link.Text,
                    LinkUrl = _urlResolver.GetUrl(new UrlBuilder(link.Href),
                        new UrlResolverArguments { ContextMode = ContextMode.Default }),
                    LinkTitle = link.Title,
                    LinkTarget = link.Target
                };

                items.Add(listItem);
            }

            return items;
        }

        /// <summary>
        /// Get Prev Next MetaLink for listing page
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        /// <param name="paramName"></param>
        /// <param name="paramsToKeep"></param>
        /// <returns></returns>
        public static Tuple<string, string> GetPrevNextMetaLink(Uri uri, int pageIndex, int pageSize, int totalRecords,
            string paramName, IList<string> paramsToKeep = null)
        {
            var qs = HttpUtility.ParseQueryString(uri.Query);
            paramsToKeep ??= new List<string>();
            foreach (var key in qs.AllKeys.Where(k =>
                         !paramsToKeep.Any(n => n.Equals(k, StringComparison.InvariantCultureIgnoreCase))))
            {
                uri = UpdateQueryString(uri, key, null);
            }

            var prevLink = "";
            var nextLink = "";
            var pageCount = (int)Math.Ceiling((decimal)totalRecords / pageSize);

            prevLink = pageIndex switch
            {
                2 => UpdateQueryString(uri, paramName, "").ToString(),
                > 2 => UpdateQueryString(uri, paramName, (pageIndex - 1).ToString()).ToString(),
                _ => prevLink
            };

            if (pageIndex < pageCount)
            {
                nextLink = UpdateQueryString(uri, paramName, (pageIndex + 1).ToString()).ToString();
            }

            if (!string.IsNullOrEmpty(prevLink) || !string.IsNullOrEmpty(nextLink))
            {
                return new Tuple<string, string>(prevLink, nextLink);
            }

            return null;
        }


        public static string? GetAbsoluteEditDomain(this ContentReference contentReference)
        {
            var siteDefinition = _siteDefinitionResolver.GetByContent(contentReference, true);

            if (siteDefinition != null)
            {
                var host = siteDefinition.Hosts.FirstOfType(HostDefinitionType.Edit) ??
                           siteDefinition.Hosts.FirstOfType(HostDefinitionType.Primary);

                return host.Url.AbsoluteUri;
            }

            return null;
        }

        public static string GetYoutubeIdFromUrl(string ytUrl)
        {
            if (string.IsNullOrEmpty(ytUrl))
            {
                return null;
            }

            Uri ytUri;
            if (!Uri.TryCreate(ytUrl.Trim(), UriKind.Absolute, out ytUri))
            {
                return null;
            }

            var segments = ytUri.Segments;
            if (segments.Length < 2)
            {
                return null;
            }

            // handle youte.be urls, e.g. https://youtu.be/c6ce3OGAdZc
            if (ytUri.Host.Equals("youtu.be"))
            {
                return segments[1];
            }

            // handle embed urls, e.g. https://youtube.com/embed/c6ce3OGAdZc
            var isEmbedded = !string.IsNullOrEmpty(segments.FirstOrDefault(s => s.Equals("embed/", StringComparison.InvariantCultureIgnoreCase)));
            if (isEmbedded && segments.Length >= 3)
            {
                return segments[2];
            }

            // handle watch urls, e.g. https://youtube.com/watch/?v=c6ce3OGAdZc
            var index = ytUri.Query.IndexOf("v=", StringComparison.InvariantCultureIgnoreCase);
            if (index > -1 &&
                segments.Any(s => s.Equals("watch", StringComparison.InvariantCultureIgnoreCase) || s.Equals("watch/", StringComparison.InvariantCultureIgnoreCase)))
            {
                var ytId = ytUri.Query.Substring(index + 2);

                return ytId.Contains("&") ? ytId.Substring(0, ytId.IndexOf("&")) : ytId;
            }

            // TODO: handle album URL parameter

            return null;
        }
    }
}