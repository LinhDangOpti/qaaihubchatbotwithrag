using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<LinkItemCollection>))]
[ServiceConfiguration(ServiceType = typeof(BaseExternalLinkPropertyService<LinkItemCollection>))]
[ServiceConfiguration]
public class PropertyLinkItemCollectionHandler : BaseExternalLinkPropertyService<LinkItemCollection>
{
    public override LinkItemCollection RemoveInternalLink(LinkItemCollection property,
        RemoveInternalInfo removeInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;
        if (property == null || property.Count == 0)
        {
            return property;
        }

        var removeContentGuid = removeInternalInfo.RemovedContentGuid;
        for (var i = 0; i < property.Count; i++)
        {
            var linkItem = property[i];
            if (!linkItem.ReferencedPermanentLinkIds.Contains(removeContentGuid))
            {
                continue;
            }

            property.Remove(linkItem);
        }

        return property;
    }

    public override LinkItemCollection ReplaceInternalLink(LinkItemCollection property,
        ReplaceInternalInfo replaceInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;
        if (property == null || property.Count == 0)
        {
            return property;
        }

        var fromContent = replaceInternalInfo.FromContent;
        var toContent = replaceInternalInfo.ToContent;
        var fromContentGuid = replaceInternalInfo.FromContentGuid;

        var fromContentGuidStr = GetContentLinkGuid(fromContentGuid);
        var toContentGuidStr = GetContentLinkGuid(toContent.ContentGuid);
        for (var i = 0; i < property.Count; i++)
        {
            var linkItem = property[i];
            if (!linkItem.ReferencedPermanentLinkIds.Contains(fromContentGuid))
            {
                continue;
            }

            totalChanges++;

            linkItem.Href = linkItem.Href.Replace(fromContentGuidStr, toContentGuidStr);
            linkItem.Text = linkItem.Text == fromContent?.Name ? toContent.Name : linkItem.Text;

            var newLinkItem = CreateLinkItem(linkItem.Text, linkItem.Attributes);
            property[i] = newLinkItem;
        }


        return property;
    }

    public override LinkItemCollection RemoveExternalLink(LinkItemCollection property,
        RemoveExternalInfo removeExternalInfo,
        out int totalChanges)
    {
        throw new System.NotImplementedException();
    }

    public override LinkItemCollection UpdateExternalLink(LinkItemCollection property,
        ReplaceExternalInfo replaceExternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;
        if (property == null || property.Count == 0)
        {
            return property;
        }

        for (var i = 0; i < property.Count; i++)
        {
            var linkItem = property[i];
            if (string.IsNullOrWhiteSpace(linkItem.Href))
            {
                continue;
            }


            if (replaceExternalInfo.IsStartWiths)
            {
                var replaceCount = 0;
                var replaceData = Regex.Replace(linkItem.Href, replaceExternalInfo.FromLink, m =>
                {
                    replaceCount++;
                    return replaceExternalInfo.ToLink;
                }, RegexOptions.IgnoreCase);

                if (replaceCount <= 0)
                {
                    continue;
                }

                totalChanges += replaceCount;
                property[i].Href = replaceData;
            }
            else
            {
                try
                {
                    var fromUrl = new Url(replaceExternalInfo.FromLink);
                    var toUrl = new Url(replaceExternalInfo.ToLink);
                    var propertyUrl = new Url(linkItem.Href);
                    if (!IsSameAbsoluteUrl(fromUrl, propertyUrl, replaceExternalInfo.IsMatchUrlPathOnly))
                    {
                        continue;
                    }

                    totalChanges++;
                    linkItem.Href = BuildUriString(propertyUrl, toUrl, replaceExternalInfo.ReplacementMode);
                    property[i].Href = linkItem.Href;
                }
                catch (Exception e)
                {
                    var message = $"Link: {replaceExternalInfo.FromLink} at index {i} is invalid";
                    Logger.Error(e, $"{e.Message} - {message}");
                    throw new Exception($"{e.Message} - {message}");
                }
            }
        }

        return property;
    }

    private LinkItem CreateLinkItem(string text, Dictionary<string, string> newAttributes)
    {
        var newLinkItem = new LinkItem()
        {
            Text = text
        };
        foreach (var attribute in newAttributes)
        {
            newLinkItem.Attributes.Add(attribute.Key, attribute.Value);
        }

        return newLinkItem;
    }
}