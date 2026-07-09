#nullable enable
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;

namespace Ericsson.Core.Helpers;

public static class LinkItemsHelper
{
    public static bool TryGetTargetContent<T>(this LinkItem linkItem, out T? content) where T : ContentData, IContent
    {
        content = GetTargetContent<T>(linkItem);
        return content != null;
    }

    public static T? GetTargetContent<T>(this LinkItem linkItem) where T : ContentData, IContent
    {
        if (!linkItem.ReferencedPermanentLinkIds.Any())
        {
            return null;
        }

        return UrlResolver.Current.Route(new UrlBuilder(linkItem.Href)) as T;
    }

    public static string GetUrl<T>(this LinkItem linkItem, out T? publishedContent) where T : class, IContent
    {
        publishedContent = default;
        if (!linkItem.ReferencedPermanentLinkIds.Any())
        {
            return linkItem.Href;
        }

        publishedContent = UrlResolver.Current.Route(new UrlBuilder(linkItem.Href)) as T;
        return publishedContent?.GetFriendlyUrl() ?? string.Empty;
    }

    public static string GetFriendlyUrl(this LinkItem linkItem)
    {
        return UrlResolver.Current.GetUrl(new UrlBuilder(linkItem.Href), ContextMode.Undefined);
    }
}