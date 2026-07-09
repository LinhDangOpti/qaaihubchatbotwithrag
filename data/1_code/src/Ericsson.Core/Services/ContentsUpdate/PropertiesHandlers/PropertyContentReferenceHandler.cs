using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<ContentReference>))]
[ServiceConfiguration]
public class PropertyContentReferenceHandler : BaseInternalLinkPropertyService<ContentReference>
{
    public override ContentReference RemoveInternalLink(ContentReference property,
        RemoveInternalInfo removeInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;
        if (property == null)
        {
            return null;
        }

        var content = removeInternalInfo.RemovedContent;
        // broken link
        if (removeInternalInfo.IsBrokenLink)
        {
            if (property is not UnresolvedContentReference unresolvedReference)
            {
                return property;
            }

            if (unresolvedReference.ContentGuid != removeInternalInfo.RemovedContentGuid)
            {
                return property;
            }

            totalChanges = 1;
            return null;
        }

        // normal link

        if (!property.CompareToIgnoreWorkID(content.ContentLink))
        {
            return property;
        }

        totalChanges = 1;
        return null;
    }

    public override ContentReference ReplaceInternalLink(ContentReference property,
        ReplaceInternalInfo replaceInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (property == null)
        {
            return null;
        }

        var fromContent = replaceInternalInfo.FromContent;
        var toContent = replaceInternalInfo.ToContent;
        // broken link
        if (replaceInternalInfo.IsBrokenLink)
        {
            if (property is not UnresolvedContentReference unresolvedReference)
            {
                return property;
            }

            if (unresolvedReference.ContentGuid != replaceInternalInfo.FromContentGuid)
            {
                return property;
            }

            totalChanges = 1;
            return toContent.ContentLink;
        }

        // normal link
        if (!property.CompareToIgnoreWorkID(fromContent!.ContentLink))
        {
            return property;
        }


        totalChanges = 1;
        return toContent.ContentLink;
    }
}