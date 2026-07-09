using System.ServiceModel.Syndication;
using System.Xml;
using System.Xml.Linq;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;

namespace Ericsson.Core.Helpers;

public static class RssHelper
{
    public static string MediaNamespacePrefix = "media";
    public static string MediaNamespace = "https://www.rssboard.org/media-rss";
    
    /// <summary>
    /// Sets the media thumbnail for the feed entry.
    /// </summary>
    /// <param name="item">The feed entry.</param>
    /// <param name="publicContentPage">The page will be displayed in feed.</param>
    /// <param name="width">The optional width of the thumbnail image.</param>
    /// <param name="height">The optional height of the thumbnail image.</param>
    public static void SetThumbnail(this SyndicationItem item, PublicContentPage publicContentPage, int? width, int? height)
    {
        var cdnImageResizer = ServiceLocator.Current.GetInstance<ICdnImageResizer>();
        
        var imageRef = publicContentPage.GetListingImageWithFallback();
        var responsiveImageData = imageRef.ContentLink.GetResponsiveImageData(Global.ResponsiveImageTypes.ListPage, null, null, imageRef.AltText, null, null);
        var imgLink = responsiveImageData.Path.BuildAbsoluteUrl();
        var imgResizerLink = cdnImageResizer.ResizeByWidth(imgLink, 160);
        
        XNamespace ns = MediaNamespace;
            
        item.ElementExtensions.Add(new SyndicationElementExtension(
            new XElement(
                ns + "thumbnail",
                new XAttribute("url", imgResizerLink),
                width.HasValue ? new XAttribute("width", width) : null,
                height.HasValue ? new XAttribute("height", height) : null)));
    }
    
    /// <summary>
    /// Adds the yahoo media namespace to the specified feed.
    /// </summary>
    /// <param name="feed">The syndication feed.</param>
    public static void AddMediaNamespace(this SyndicationFeed feed)
    {
        AddNamespace(feed, MediaNamespacePrefix, MediaNamespace);
    }
        
    /// <summary>
    /// Adds a namespace to the specified feed.
    /// </summary>
    /// <param name="feed">The syndication feed.</param>
    /// <param name="namespacePrefix">The namespace prefix.</param>
    /// <param name="xmlNamespace">The XML namespace.</param>
    public static void AddNamespace(this SyndicationFeed feed, string namespacePrefix, string xmlNamespace)
    {
        feed.AttributeExtensions.Add(
            new XmlQualifiedName(namespacePrefix, XNamespace.Xmlns.ToString()), 
            xmlNamespace);
    }
}