#nullable enable
using System;
using EPiServer;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

public abstract class BaseExternalLinkPropertyService<T> : BaseInternalLinkPropertyService<T>
{
    /// <summary>
    /// Remove all specific external links inside a property
    /// </summary>
    /// <param name="property"></param>
    /// <param name="removeExternalInfo"></param>
    /// <param name="totalChanges">total links that had been removed</param>
    /// <returns></returns>
    public abstract T? RemoveExternalLink(T property, RemoveExternalInfo removeExternalInfo,
        out int totalChanges);

    /// <summary>
    /// Replace external links from one to another in a property
    /// </summary>
    /// <param name="property"></param>
    /// <param name="replaceExternalInfo"></param>
    /// <param name="totalChanges">total links that had been replaced</param>
    /// <returns></returns>
    public abstract T? UpdateExternalLink(T property, ReplaceExternalInfo replaceExternalInfo,
        out int totalChanges);

    public override object? UpdateReference(object? property, IUpdateInfo updateProperty, out int totalChanges)
    {
        totalChanges = 0;
        if (property is not T propertyAsT)
        {
            return property;
        }

        switch (updateProperty)
        {
            case ReplaceInternalInfo replaceInternalInfo:
                property = ReplaceInternalLink(propertyAsT, replaceInternalInfo, out totalChanges);
                break;
            case RemoveInternalInfo removeInternalInfo:
                property = RemoveInternalLink(propertyAsT, removeInternalInfo, out totalChanges);
                break;
            case RemoveExternalInfo removeExternalInfo:
                property = RemoveExternalLink(propertyAsT, removeExternalInfo, out totalChanges);
                break;
            case ReplaceExternalInfo replaceExternalInfo:
                replaceExternalInfo.FromLink = replaceExternalInfo.FromLink.TrimEnd('/');
                replaceExternalInfo.ToLink = replaceExternalInfo.ToLink.TrimEnd('/');
                property = UpdateExternalLink(propertyAsT, replaceExternalInfo, out totalChanges);
                break;
            default:
                property = property;
                break;
        }

        return property;
    }

    protected bool IsSameAbsoluteUrl(Url url1, Url url2, bool ignorePathAndQuery = true)
    {
        if (!url1.IsAbsoluteUri || !url2.IsAbsoluteUri)
        {
            return false;
        }

        var sameHostAndPath = url1.Uri.GetLeftPart(UriPartial.Path).TrimEnd('/').Equals(
            url2.Uri.GetLeftPart(UriPartial.Path).TrimEnd('/'),
            StringComparison.InvariantCultureIgnoreCase);
        if (ignorePathAndQuery)
        {
            return sameHostAndPath;
        }

        if (!sameHostAndPath)
        {
            return false;
        }

        var sameFragment = url1.Fragment.Equals(url2.Fragment, StringComparison.InvariantCultureIgnoreCase);
        if (!sameFragment)
        {
            return false;
        }

        var sameQuery = url1.Query.Equals(url2.Query, StringComparison.InvariantCultureIgnoreCase);
        return sameQuery;
    }

    protected string ReplaceLink(string originLink, string fromLink, string toLink)
    {
        return originLink.Replace(fromLink, toLink, StringComparison.InvariantCultureIgnoreCase);
    }

    protected string ReplaceLink(string originLink, Url fromUrl, Url toUrl)
    {
        return ReplaceLink(originLink, fromUrl.Uri.GetLeftPart(UriPartial.Path),
            toUrl.Uri.GetLeftPart(UriPartial.Path));
    }

    protected string BuildUriString(Url originUrl, Url toUrl, ReplacementMode replacementMode)
    {
        return BuildUri(originUrl, toUrl, replacementMode).ToString();
    }

    protected UrlBuilder BuildUri(Url originUrl, Url toUrl, ReplacementMode replacementMode)
    {
        if (replacementMode == ReplacementMode.FullMatch)
        {
            return new UrlBuilder(toUrl);
        }

        if (replacementMode == ReplacementMode.MatchUrlPathOnly)
        {
            var uriBuilder =
                new UrlBuilder(toUrl.Uri.GetLeftPart(UriPartial.Path))
                {
                    Fragment = originUrl.Fragment,
                    Query = originUrl.Query
                };

            return uriBuilder;
        }

        return new UrlBuilder(originUrl);
    }

    protected string NormalizeUri(Uri uri)
    {
        string path = uri.AbsolutePath.TrimEnd('/');
        return $"{uri.Scheme}://{uri.Host}{(uri.IsDefaultPort ? "" : ":" + uri.Port)}{path}";
    }
}