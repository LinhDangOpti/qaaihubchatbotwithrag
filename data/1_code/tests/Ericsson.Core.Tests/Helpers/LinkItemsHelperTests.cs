using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Tests.Helpers;

public class LinkItemsHelperTests
{
    [Test]
    public void GetTargetContent_WhenLinkItemHasNoReferenceLinkId_ReturnsNull()
    {
        // Arrange
        var linkItem = CreateLinkItem();

        // Act
        var result = linkItem.GetTargetContent<PageData>();

        // Assert
        Assert.Null(result);
    }
    
    [Test]
    public void GetUrl_WhenLinkItemHasNoReferenceLinkId_ReturnsNull()
    {
        // Arrange
        var linkItem = CreateLinkItem();

        // Act
        var result = linkItem.GetUrl(out IContent content);

        // Assert
        Assert.AreEqual(result, linkItem.Href);
    }
    
    
    private static LinkItem CreateLinkItem(string href = "~/some-link")
    {
        var linkItem = new LinkItem
        {
            Text = "Link Text",
            LinkResolver = new Injected<IUrlResolver>()
        };
        linkItem.Attributes.Add("href", href);
            
        return linkItem;
    }
}