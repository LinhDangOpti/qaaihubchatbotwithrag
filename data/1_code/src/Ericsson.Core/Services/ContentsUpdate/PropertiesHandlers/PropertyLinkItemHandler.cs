using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<LinkItem>))]
[ServiceConfiguration(ServiceType = typeof(BaseExternalLinkPropertyService<LinkItem>))]
[ServiceConfiguration]
public class PropertyLinkItemHandler : BaseExternalLinkPropertyService<LinkItem>
{
    public override LinkItem RemoveInternalLink(LinkItem property, RemoveInternalInfo removeInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (property == null || property.ReferencedPermanentLinkIds?.Any() != true)
        {
            return null;
        }

        var removedContent = removeInternalInfo.RemovedContent;
        var removedContentGuid = removeInternalInfo.RemovedContentGuid;
        if (!property.ReferencedPermanentLinkIds.Contains(removedContentGuid))
        {
            return property;
        }

        totalChanges = 1;
        return null;
    }

    public override LinkItem ReplaceInternalLink(LinkItem property, ReplaceInternalInfo replaceInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (property == null || property.ReferencedPermanentLinkIds?.Any() != true)
        {
            return null;
        }

        var toContent = replaceInternalInfo.ToContent;
        var fromContent = replaceInternalInfo.FromContent;
        var fromContentGuid = replaceInternalInfo.FromContentGuid;
        if (!property.ReferencedPermanentLinkIds.Contains(fromContentGuid))
        {
            return property;
        }

        totalChanges = 1;
        var href = PermanentLinkMapper.Find(toContent.ContentLink).PermanentLinkUrl.ToString();
        var text = property.Text == fromContent?.Name ? toContent.Name : property.Text;
        property.Attributes["href"] = href;
        property.Text = text;

        var newLinkItem = CreateLinkItem(property.Attributes);

        return newLinkItem;
    }

    public override LinkItem RemoveExternalLink(LinkItem property, RemoveExternalInfo removeExternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (string.IsNullOrWhiteSpace(property?.Href))
        {
            return null;
        }

        var url = new Url(property.Href);
        var fromUrl = new Url(removeExternalInfo.FromLink);

        if (url.Host == fromUrl.Host && url.Path == fromUrl.Path)
        {
            totalChanges++;
            return null;
        }

        return property;
    }

    public override LinkItem UpdateExternalLink(LinkItem property, ReplaceExternalInfo replaceExternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (string.IsNullOrWhiteSpace(property?.Href)
            || property.ReferencedPermanentLinkIds?.Any() == true)
        {
            return property;
        }

        var newHref = property.Attributes["href"];
        if (replaceExternalInfo.IsStartWiths)
        {
            var replaceCount = 0;
            var replaceData = Regex.Replace(property.Href, replaceExternalInfo.FromLink, m =>
            {
                replaceCount++;
                return replaceExternalInfo.ToLink;
            }, RegexOptions.IgnoreCase);

            if (replaceCount <= 0)
            {
                return property;
            }

            totalChanges += replaceCount;
            newHref = replaceData;
        }
        else
        {
            try
            {
                var fromUrl = new Url(replaceExternalInfo.FromLink);
                var toUrl = new Url(replaceExternalInfo.ToLink);
                var propertyUrl = new Url(property.Href);
                if (!IsSameAbsoluteUrl(propertyUrl, fromUrl, replaceExternalInfo.IsMatchUrlPathOnly))
                {
                    return property;
                }

                newHref = BuildUriString(propertyUrl, toUrl, replaceExternalInfo.ReplacementMode);

                totalChanges++;
            }
            catch (Exception e)
            {
                var message = $"Link: {replaceExternalInfo.FromLink}";
                Logger.Error(e, $"{e.Message} - {message}");
                throw new Exception($"{e.Message} - {message}");
            }
        }

        var newLinkItem = CreateLinkItem(property.Attributes);
        newLinkItem.Text = property.Text;
        newLinkItem.Href = newHref;
        return newLinkItem;
    }

    private LinkItem CreateLinkItem(Dictionary<string, string> newAttributes)
    {
        var newLinkItem = new LinkItem();
        foreach (var attribute in newAttributes)
        {
            newLinkItem.Attributes.Add(attribute.Key, attribute.Value);
        }

        newLinkItem.Attributes.TryAdd("modified", DateTime.UtcNow.Ticks.ToString());
        return newLinkItem;
    }
}