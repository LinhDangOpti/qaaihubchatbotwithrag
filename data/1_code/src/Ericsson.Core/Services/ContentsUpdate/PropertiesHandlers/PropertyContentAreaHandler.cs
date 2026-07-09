using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<ContentArea>))]
[ServiceConfiguration]
public class PropertyContentAreaHandler : BaseInternalLinkPropertyService<ContentArea>
{
    public override ContentArea RemoveInternalLink(ContentArea property,
        RemoveInternalInfo removeInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;
        if (property == null)
        {
            return null;
        }

        var removeGuid = removeInternalInfo.RemovedContentGuid;

        for (var i = 0; i < property.Items.Count; i++)
        {
            var cloneItem = property.Items[i];
            if (cloneItem.ContentGuid != removeGuid)
            {
                continue;
            }

            totalChanges++;
            property.Items.RemoveAt(i);
        }

        return property;
    }

    public override ContentArea ReplaceInternalLink(ContentArea property,
        ReplaceInternalInfo replaceInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;
        if (property == null)
        {
            return null;
        }


        var toContent = replaceInternalInfo.ToContent;
        var fromGuid = replaceInternalInfo.FromContentGuid;
        for (var index = 0; index < property.Items.Count; index++)
        {
            var cloneItem = property.Items[index];
            if (cloneItem.ContentGuid != fromGuid)
            {
                continue;
            }

            totalChanges++;
            cloneItem.ContentLink = toContent.ContentLink;
            // cloneItem.ContentGuid = toContent.ContentGuid;
        }

        return property;
    }
}