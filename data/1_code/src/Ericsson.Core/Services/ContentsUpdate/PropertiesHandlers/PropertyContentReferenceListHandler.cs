using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<IList<ContentReference>>))]
[ServiceConfiguration]
public class PropertyContentReferenceListHandler : BaseInternalLinkPropertyService<IList<ContentReference>>
{
    public override IList<ContentReference> RemoveInternalLink(IList<ContentReference> property,
        RemoveInternalInfo removeInternalInfo, out int totalChanges)
    {
        totalChanges = 0;
        if (property == null)
        {
            return null;
        }

        var removedContent = removeInternalInfo.RemovedContent;
        if (removeInternalInfo.IsBrokenLink)
        {
            var matchedRef = property.OfType<UnresolvedContentReference>()
                .Where(_ => _.ContentGuid == removeInternalInfo.RemovedContentGuid).ToList();
            totalChanges = matchedRef.Count;
            return property.Except(matchedRef).ToList();
        }

        var validRefs = property.Where(_ => _.ID != removedContent.ContentLink.ID).ToList();
        totalChanges = property.Count - validRefs.Count;
        return validRefs;
    }

    public override IList<ContentReference> ReplaceInternalLink(IList<ContentReference> property,
        ReplaceInternalInfo replaceInternalInfo, out int totalChanges)
    {
        totalChanges = 0;
        if (property == null)
        {
            return null;
        }

        var fromContent = replaceInternalInfo.FromContent;
        var toContent = replaceInternalInfo.ToContent;
        for (var i = 0; i < property.Count; i++)
        {
            var reference = property[i];
            if (replaceInternalInfo.IsBrokenLink && reference is UnresolvedContentReference unresolvedContentReference)
            {
                if (unresolvedContentReference.ContentGuid != replaceInternalInfo.FromContentGuid)
                {
                    continue;
                }

                totalChanges++;
                property[i] = toContent.ContentLink;
                continue;
            }

            if (reference.ID != fromContent?.ContentLink.ID)
            {
                continue;
            }

            totalChanges++;
            property[i] = toContent.ContentLink;
        }

        property = property.DistinctBy(_ => _.ID).ToList();

        return property;
    }
}