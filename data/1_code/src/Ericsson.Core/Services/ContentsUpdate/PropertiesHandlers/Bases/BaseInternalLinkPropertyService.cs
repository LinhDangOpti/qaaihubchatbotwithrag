#nullable enable
using System;
using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

/// <summary>
/// A Service to replace or remove an internal link inside a content to another internal link
/// each property type like XHtmlString, URL, LinkItem, LinkItemCollection, ContentArea, IListContentReference, ContentReference
/// will have a specific logic to remove or replace its own internal link
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class BaseInternalLinkPropertyService<T> : IReferencedPropertyService
{
    protected IContentRepository ContentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
    protected IWebsiteLogger Logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
    protected IPermanentLinkMapper PermanentLinkMapper = ServiceLocator.Current.GetInstance<IPermanentLinkMapper>();
    protected UrlResolver UrlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();

    /// <summary>
    /// Remove a reference out of a property
    /// </summary>
    /// <param name="property"></param>
    /// <param name="removeInternalInfo"></param>
    /// <param name="totalChanges">total references that had been removed</param>
    /// <returns></returns>
    public abstract T? RemoveInternalLink(T property, RemoveInternalInfo removeInternalInfo,
        out int totalChanges);

    /// <summary>
    /// replace all references of 1 content with references of another content
    /// </summary>
    /// <param name="property"></param>
    /// <param name="replaceInternalInfo"></param>
    /// <param name="totalChanges">total references that had been replaced</param>
    /// <returns></returns>
    public abstract T? ReplaceInternalLink(T property, ReplaceInternalInfo replaceInternalInfo,
        out int totalChanges);

    public virtual object? UpdateReference(object? property, IUpdateInfo updateProperty, out int totalChanges)
    {
        totalChanges = 0;
        if (property is not T propertyAsT)
        {
            return property;
        }

        if (updateProperty is ReplaceInternalInfo replaceInternalInfo)
        {
            property = ReplaceInternalLink(propertyAsT, replaceInternalInfo, out totalChanges);
        }
        else if (updateProperty is RemoveInternalInfo removeInternalInfo)
        {
            property = RemoveInternalLink(propertyAsT, removeInternalInfo, out totalChanges);
        }

        return property;
    }

    protected string GetContentLinkGuid(Guid guid)
    {
        return guid.ToString("N");
    }
}