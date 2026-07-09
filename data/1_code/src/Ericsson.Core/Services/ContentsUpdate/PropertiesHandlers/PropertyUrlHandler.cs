using System;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<Url>))]
[ServiceConfiguration(ServiceType = typeof(BaseExternalLinkPropertyService<Url>))]
[ServiceConfiguration]
public class PropertyUrlHandler : BaseExternalLinkPropertyService<Url>
{
    public override Url RemoveInternalLink(Url property, RemoveInternalInfo removeInternalInfo, out int totalChanges)
    {
        totalChanges = 0;

        if (property == null)
        {
            return null;
        }

        var removedContentGuid = removeInternalInfo.RemovedContentGuid;

        var uriStr = property.Uri.ToString();
        if (uriStr.Contains(GetContentLinkGuid(removedContentGuid)))
        {
            totalChanges = 1;
            return null;
        }

        return property;
    }

    public override Url ReplaceInternalLink(Url property, ReplaceInternalInfo replaceInternalInfo, out int totalChanges)
    {
        totalChanges = 0;

        if (property?.OriginalString == null)
        {
            return null;
        }

        var fromContent = replaceInternalInfo.FromContent;
        var toContent = replaceInternalInfo.ToContent;
        var fromContentGuid = replaceInternalInfo.FromContentGuid;

        var uriStr = property.Uri.ToString();
        if (uriStr.Contains(GetContentLinkGuid(fromContentGuid)))
        {
            var toPermanentLinkMap = PermanentLinkMapper.Find(toContent.ContentGuid);
            totalChanges = 1;
            return new Url(toPermanentLinkMap.PermanentLinkUrl);
        }

        return property;
    }

    public override Url RemoveExternalLink(Url property, RemoveExternalInfo removeExternalInfo, out int totalChanges)
    {
        throw new System.NotImplementedException();
    }

    public override Url UpdateExternalLink(Url property, ReplaceExternalInfo replaceExternalInfo, out int totalChanges)
    {
        totalChanges = 0;

        if (property?.OriginalString == null)
        {
            return null;
        }

        if (replaceExternalInfo.IsStartWiths)
        {
            var replaceCount = 0;
            var urlString = property.Uri.ToString();
            var replaceData = Regex.Replace(urlString, replaceExternalInfo.FromLink, m =>
            {
                replaceCount++;
                return replaceExternalInfo.ToLink;
            }, RegexOptions.IgnoreCase);

            if (replaceCount <= 0)
            {
                return property;
            }

            totalChanges += replaceCount;
            return new Url(replaceData);
        }

        try
        {
            var fromUrl = new Url(replaceExternalInfo.FromLink);
            var toUrl = new Url(replaceExternalInfo.ToLink);
            if (!IsSameAbsoluteUrl(property, fromUrl, replaceExternalInfo.IsMatchUrlPathOnly))
            {
                return property;
            }

            totalChanges++;
            return new Url(BuildUri(property, toUrl, replaceExternalInfo.ReplacementMode).Uri);
        }
        catch (Exception e)
        {
            var message = $"Link: {replaceExternalInfo.FromLink}";
            Logger.Error(e, $"{e.Message} - {message}");
            throw new Exception($"{e.Message} - {message}");
        }
    }
}