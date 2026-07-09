using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;
using HtmlAgilityPack;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers;

[ServiceConfiguration(ServiceType = typeof(BaseInternalLinkPropertyService<XhtmlString>))]
[ServiceConfiguration(ServiceType = typeof(BaseExternalLinkPropertyService<XhtmlString>))]
[ServiceConfiguration]
public class PropertyXhtmlStringHandler : BaseExternalLinkPropertyService<XhtmlString>
{
    public override XhtmlString RemoveInternalLink(XhtmlString property, RemoveInternalInfo removeInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (property == null)
        {
            return null;
        }

        var propertyStr = property.ToString();

        return property;
    }

    private Url GetEditModeUrl(IContent content)
    {
        return UrlResolver.GetUrl(content.ContentLink, ContentLanguage.PreferredCulture.Name,
            new VirtualPathArguments()
            {
                ContextMode = ContextMode.Edit
            });
    }

    public override XhtmlString ReplaceInternalLink(XhtmlString property, ReplaceInternalInfo replaceInternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (property == null)
        {
            return null;
        }

        if (property.Fragments?.Any(_ => _ is UrlFragment) != true)
        {
            return property;
        }

        var fromContent = replaceInternalInfo.FromContent;
        var toContent = replaceInternalInfo.ToContent;
        var fromContentGuid = replaceInternalInfo.FromContentGuid;
        var urlFragments = property.Fragments.OfType<UrlFragment>().ToList();
        if (!urlFragments.Any(_ => _.ReferencedPermanentLinkIds.Contains(fromContentGuid)))
        {
            return property;
        }

        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(property.ToEditString());
        // find all the link in document
        var matchesPaths = htmlDoc.DocumentNode.SelectNodes("//a").ToList();
        if (matchesPaths.Count == 0)
        {
            return property;
        }

        var fromUrl = replaceInternalInfo.IsBrokenLink
            ? PermanentLinkUtility.GetPermanentLinkUrl(fromContentGuid, ".aspx").ToString()
            : GetEditModeUrl(fromContent);
        var toUrl = GetEditModeUrl(toContent);
        for (var i = 0; i < matchesPaths.Count; i++)
        {
            var path = matchesPaths[i];
            var xmlAttributeCollection = path!.Attributes;
            var hrefAttribute = xmlAttributeCollection?["href"];
            if (hrefAttribute == null || string.IsNullOrWhiteSpace(hrefAttribute.Value))
            {
                continue;
            }

            try
            {
                var hrefUrl = new Url(Url.Decode(hrefAttribute.Value));
                if (hrefUrl.Path != fromUrl.Path)
                {
                    continue;
                }

                totalChanges++;
                hrefAttribute.Value = hrefAttribute.Value.Replace(fromUrl.Path, toUrl.Path);

                path.InnerHtml = path.InnerText == fromContent?.Name ? toContent.Name : path.InnerText;
            }
            catch (Exception e)
            {
                var pathInfo = $" text: \"{path.InnerText}\", link: \"{hrefAttribute.Value}\"";
                Logger.Error(e, $"Parse path error - {pathInfo}");
                throw new Exception($"Unable to parse path: - reason: {e.Message} - error description: {pathInfo}");
            }
        }

        return new XhtmlString(htmlDoc.DocumentNode.OuterHtml);
    }

    public override XhtmlString RemoveExternalLink(XhtmlString property, RemoveExternalInfo removeExternalInfo,
        out int totalChanges)
    {
        throw new System.NotImplementedException();
    }

    public override XhtmlString UpdateExternalLink(XhtmlString property, ReplaceExternalInfo replaceExternalInfo,
        out int totalChanges)
    {
        totalChanges = 0;

        if (property == null)
        {
            return null;
        }

        var fromUrl = new Url(replaceExternalInfo.FromLink);
        var toUrl = new Url(replaceExternalInfo.ToLink);
        var editString = property.ToEditString();
        if (replaceExternalInfo.IsStartWiths)
        {
            var replaceCount = 0;
            var replaceData = Regex.Replace(editString, $"href=\"{replaceExternalInfo.FromLink}", m =>
            {
                replaceCount++;
                return $"href=\"{replaceExternalInfo.ToLink}";
            }, RegexOptions.IgnoreCase);
            totalChanges += replaceCount;
            return totalChanges > 0 ? new XhtmlString(replaceData) : property;
        }

        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(editString);
        // find all the link in document
        var matchesPaths = htmlDoc.DocumentNode.SelectNodes("//a")?.ToList();
        if (matchesPaths == null || matchesPaths.Count == 0)
        {
            return property;
        }

        for (var i = 0; i < matchesPaths.Count; i++)
        {
            var path = matchesPaths[i];
            var xmlAttributeCollection = path!.Attributes;
            var hrefAttribute = xmlAttributeCollection?["href"];
            if (hrefAttribute == null || string.IsNullOrWhiteSpace(hrefAttribute.Value))
            {
                continue;
            }


            try
            {
                var hrefUrl = new Url(hrefAttribute.Value);
                if (!hrefUrl.IsAbsoluteUri)
                {
                    continue;
                }

                if (!IsSameAbsoluteUrl(hrefUrl, fromUrl, replaceExternalInfo.IsMatchUrlPathOnly))
                {
                    continue;
                }

                totalChanges++;
                hrefAttribute.Value = BuildUriString(hrefUrl, toUrl, replaceExternalInfo.ReplacementMode);
            }
            catch (Exception e)
            {
                var pathInfo = $" text: \"{path.InnerText}\";link: \"{hrefAttribute.Value}\"";
                Logger.Error(e, $"Parse path error - {pathInfo}");
                throw new Exception($"Unable to parse path: - reason: {e.Message} - error path: {pathInfo}");
            }
        }

        return totalChanges > 0 ? new XhtmlString(htmlDoc.DocumentNode.OuterHtml) : property;
    }
}