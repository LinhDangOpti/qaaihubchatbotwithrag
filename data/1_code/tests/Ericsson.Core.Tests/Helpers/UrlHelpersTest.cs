using System.Net;
using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Moq;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Ericsson.Core.Tests.Helpers;

[TestFixture]
public class UrlHelpersTests : BaseTest
{
    [Test]
    public void PageLinkUrl_ShouldReturnEmpty_WhenContentReferenceIsNull()
    {
        // Arrange
        var urlHelper = CreateUrlHelper();
        ContentReference? nullRef = null;

        // Act  
        var result = urlHelper.PageLinkUrl(nullRef);

        // Assert
        Assert.That(result.ToString(), Is.EqualTo(HtmlString.Empty.ToString()));
    }

    [Test]
    public void PageLinkUrl_ShouldReturnResolvedUrl_WhenLinkTypeIsNormal()
    {
        // Arrange
        var urlHelper = CreateUrlHelper();
        var contentLink = new ContentReference(100);

        var page = new Mock<PageData>();
        page.Setup(p => p.LinkType).Returns(PageShortcutType.Normal);
        page.Setup(p => p.ContentLink).Returns(contentLink);

        _mockContentLoader.Setup(x => x.Get<PageData>(contentLink)).Returns(page.Object);

        _mockUrlResolver.Setup(x => x.GetUrl(contentLink)).Returns("/normal");

        // Act
        var result = urlHelper.PageLinkUrl(page.Object);

        // Assert
        Assert.That(result.ToString(), Is.EqualTo("/normal"));
    }

    [Test]
    public void PageLinkUrl_ShouldReturnResolvedUrl_WhenLinkTypeIsFetchData()
    {
        // Arrange
        var urlHelper = CreateUrlHelper();
        var contentLink = new ContentReference(101);

        var page = new Mock<PageData>();
        page.Setup(p => p.LinkType).Returns(PageShortcutType.FetchData);
        page.Setup(p => p.ContentLink).Returns(contentLink);

        _mockContentLoader.Setup(x => x.Get<PageData>(contentLink)).Returns(page.Object);

        _mockUrlResolver.Setup(x => x.GetUrl(contentLink)).Returns("/fetchdata");

        // Act
        var result = urlHelper.PageLinkUrl(page.Object);

        // Assert
        Assert.That(result.ToString(), Is.EqualTo("/fetchdata"));
    }

    [Test]
    public void PageLinkUrl_ShouldReturnExternalUrl_WhenLinkTypeIsExternal()
    {
        // Arrange
        var urlHelper = CreateUrlHelper();

        var page = new Mock<PageData>();
        page.Setup(p => p.LinkType).Returns(PageShortcutType.External);
        page.Setup(p => p.LinkURL).Returns("https://external.com");

        // Act
        var result = urlHelper.PageLinkUrl(page.Object);

        // Assert
        Assert.That(result.ToString(), Is.EqualTo("https://external.com"));
    }

    [Test]
    public void PageLinkUrl_ShouldReturnShortcutTargetUrl_WhenLinkTypeIsShortcut()
    {
        // Arrange
        var urlHelper = CreateUrlHelper();

        var shortcutTarget = new ContentReference(999);

        var shortcutProperty = new PropertyPageReference { ContentLink = shortcutTarget };

        var shortcutPage = new Mock<PageData>();
        shortcutPage.Setup(p => p.LinkType).Returns(PageShortcutType.Shortcut);
        shortcutPage.Setup(p => p.Property["PageShortcutLink"]).Returns(shortcutProperty);

        var resolvedPage = new Mock<PageData>();
        resolvedPage.Setup(p => p.LinkType).Returns(PageShortcutType.Normal);
        resolvedPage.Setup(p => p.ContentLink).Returns(shortcutTarget);

        _mockContentLoader.Setup(x => x.Get<PageData>(shortcutTarget)).Returns(resolvedPage.Object);

        _mockUrlResolver.Setup(x => x.GetUrl(shortcutTarget)).Returns("/shortcut");

        // Act
        var result = urlHelper.PageLinkUrl(shortcutPage.Object);

        // Assert
        Assert.That(result.ToString(), Is.EqualTo("/shortcut"));
    }

    [Test]
    public void PageLinkUrl_ShouldReturnEmpty_WhenShortcutLinkIsNull()
    {
        // Arrange
        var urlHelper = CreateUrlHelper();

        var page = new Mock<PageData>();
        page.Setup(p => p.LinkType).Returns(PageShortcutType.Shortcut);

        var propertyPageReference = new PropertyPageReference();
        page.Setup(p => p.Property["PageShortcutLink"]).Returns(propertyPageReference);

        // Act
        var result = urlHelper.PageLinkUrl(page.Object);

        // Assert
        Assert.That(result.ToString(), Is.EqualTo(HtmlString.Empty.ToString()));
    }

    /// <summary>
    /// Helper to create UrlHelper with minimal context.
    /// </summary>
    private static UrlHelper CreateUrlHelper()
    {
        var actionContext = new ActionContext
        {
            RouteData = new RouteData(),
            HttpContext = new DefaultHttpContext()
        };
        return new UrlHelper(actionContext);
    }

    [Test]
    public void GetFriendlyUrl_ShouldReturnUrl_WithSpecifiedLanguage()
    {
        // Arrange
        var contentLink = new ContentReference(200);
        var language = "en";

        var content = new Mock<IContent>();
        content.Setup(c => c.ContentLink).Returns(contentLink);

        _mockUrlResolver.Setup(x => x.GetUrl(contentLink, language)).Returns("/en/page");

        // Act
        var result = UrlHelpers.GetFriendlyUrl(content.Object, language);

        // Assert
        Assert.That(result, Is.EqualTo("/en/page"));
    }

    [Test]
    public void GetFriendlyUrl_ShouldReturnUrl_WhenContentReferenceIsValid()
    {
        // Arrange
        var contentReference = new ContentReference(300);
        _mockUrlResolver.Setup(x => x.GetUrl(contentReference)).Returns("/page-url");

        // Act
        var result = UrlHelpers.GetFriendlyUrl(contentReference);

        // Assert
        Assert.That(result, Is.EqualTo("/page-url"));
    }

    [Test]
    public void GetFriendlyUrl_ShouldReturnEmptyString_WhenContentReferenceIsNull()
    {
        // Arrange
        ContentReference contentReference = null;

        // Act
        var result = UrlHelpers.GetFriendlyUrl(contentReference);

        // Assert
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void GetNonVersionedAssetUrl_ShouldRemovePrefix_WhenUrlDoesNotStartWithAssets()
    {
        // Arrange
        var versionedUrl = "/v1234/path/to/image.jpg";

        // Act
        var result = UrlHelpers.GetNonVersionedAssetUrl(versionedUrl);

        // Assert
        Assert.That(result, Is.EqualTo("path/to/image.jpg"));
    }

    [Test]
    public void GetNonVersionedAssetUrl_ShouldKeepOriginal_WhenUrlStartsWithAssets()
    {
        // Arrange
        var assetUrl = "/assets/img/logo.png";

        // Act
        var result = UrlHelpers.GetNonVersionedAssetUrl(assetUrl);

        // Assert
        Assert.That(result, Is.EqualTo("/assets/img/logo.png"));
    }

    [Test]
    public void GetAuthorityPart_ShouldReturnCorrectAuthority()
    {
        // Arrange
        var mockRequest = new Mock<HttpRequest>();
        var mockHttpContext = new Mock<HttpContext>();

        // Mock Scheme, Host and Path for Request
        mockRequest.Setup(r => r.Scheme).Returns("https");
        mockRequest.Setup(r => r.Host).Returns(new HostString("www.example.com"));
        mockRequest.Setup(r => r.Path).Returns("/path?query=1");

        // Return mock request when call context.Request
        mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);

        // Act
        var result = mockHttpContext.Object.Request.GetAuthorityPart();

        // Assert
        Assert.That(result, Is.EqualTo("https://www.example.com"));
    }

    [Test]
    public void UpdateQueryString_ShouldAddOrUpdateQueryParam_WhenValueIsValid()
    {
        // Arrange
        var url = new Uri("https://www.example.com/page?param1=value1&param2=value2");
        var paramName = "param3";
        var paramValue = "value3";

        // Act
        var updatedUrl = UrlHelpers.UpdateQueryString(url, paramName, paramValue);

        // Assert
        Assert.That(updatedUrl.Query, Does.Contain($"param3={paramValue}"));
        Assert.That(updatedUrl.Query, Does.Contain("param1=value1"));
        Assert.That(updatedUrl.Query, Does.Contain("param2=value2"));
    }

    [Test]
    public void UpdateQueryString_ShouldRemoveQueryParam_WhenValueIsEmpty()
    {
        // Arrange
        var url = new Uri("https://www.example.com/page?param1=value1&param2=value2");
        var paramName = "param2";
        var paramValue = ""; // Empty value should remove the param

        // Act
        var updatedUrl = UrlHelpers.UpdateQueryString(url, paramName, paramValue);

        // Assert
        Assert.That(updatedUrl.Query, Does.Not.Contain("param2"));
        Assert.That(updatedUrl.Query, Does.Contain("param1=value1"));
    }

    [Test]
    public void UpdateQueryString_ShouldRemoveQueryParam_WhenValueIsNull()
    {
        // Arrange
        var url = new Uri("https://www.example.com/page?param1=value1&param2=value2");
        var paramName = "param2";
        string paramValue = null; // Null value should remove the param

        // Act
        var updatedUrl = UrlHelpers.UpdateQueryString(url, paramName, paramValue);

        // Assert
        Assert.That(updatedUrl.Query, Does.Not.Contain("param2"));
        Assert.That(updatedUrl.Query, Does.Contain("param1=value1"));
    }

    [Test]
    public void UpdateQueryString_ShouldReturnOriginalUrl_WhenNoQueryParamsExist()
    {
        // Arrange
        var url = new Uri("https://www.example.com/page");
        var paramName = "param1";
        var paramValue = "value1";

        // Act
        var updatedUrl = UrlHelpers.UpdateQueryString(url, paramName, paramValue);

        // Assert
        Assert.That(updatedUrl.Query, Does.Contain($"param1={paramValue}"));
        Assert.That(updatedUrl.Query, Does.Not.Contain("param2"));
    }

    [Test]
    public void StripQueryStringFromOpenGraphUrl_ShouldNotModifyUrl_WhenNoQueryStringExists()
    {
        // Arrange
        var uri = new Uri("https://www.example.com/page");
        var publicContentPage = Mock.Of<PublicContentPage>();

        // Act
        var result = UrlHelpers.StripQueryStringFromOpenGraphUrl(uri, publicContentPage);

        // Assert
        Assert.That(result, Is.EqualTo(uri.ToString()));
    }

    [Test]
    public void StripQueryStringFromCanonicalUrl_ShouldRemoveUnwantedQueryParams()
    {
        // Arrange
        var uri = new Uri("https://www.example.com/page?param1=value1&param2=value2&allowedParam=value");
        var paramsToKeep = new List<string> { "allowedParam" };

        // Act
        var result = UrlHelpers.StripQueryStringFromCanonicalUrl(uri, paramsToKeep);

        // Assert
        Assert.That(result, Does.Not.Contain("param1=value1"));
        Assert.That(result, Does.Not.Contain("param2=value2"));
        Assert.That(result, Does.Contain("allowedParam=value"));
    }

    [Test]
    public void StripQueryStringFromCanonicalUrl_ShouldNotModifyUrl_WhenNoUnwantedQueryParams()
    {
        // Arrange
        var uri = new Uri("https://www.example.com/page?allowedParam=value");

        // Act
        var result = UrlHelpers.StripQueryStringFromCanonicalUrl(uri, new List<string> { "allowedParam" });

        // Assert
        Assert.That(result, Is.EqualTo(uri.ToString()));
    }

    [Test]
    public void StripQueryStringFromCanonicalUrl_ShouldReturnSameUrl_WhenNoQueryParams()
    {
        // Arrange
        var uri = new Uri("https://www.example.com/page");

        // Act
        var result = UrlHelpers.StripQueryStringFromCanonicalUrl(uri, null);

        // Assert
        Assert.That(result, Is.EqualTo(uri.ToString()));
    }

    [Test]
    public void ExtractRemainingPath_ShouldReturnEmpty_WhenLinkItemIsNull()
    {
        // Arrange
        LinkItem linkItem = null;

        // Act
        var result = linkItem.ExtractRemainingPath();

        // Assert
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void ExtractRemainingPath_ShouldReturnDecodedRemainingPath_WhenEpsRemainingPathPresent()
    {
        // Arrange
        var encodedPath = WebUtility.UrlEncode("some/remaining/path?param=value");
        var linkItem = new LinkItem
        {
            Href = $"https://example.com/page?epsremainingpath={encodedPath}"
        };

        // Act
        var result = linkItem.ExtractRemainingPath();

        // Assert
        Assert.That(result, Is.EqualTo($"?some/remaining/path?param=value"));
    }

    [Test]
    public void ExtractRemainingPath_ShouldReturnQueryAndFragment_WhenNoEpsRemainingPath()
    {
        // Arrange
        var linkItem = new LinkItem
        {
            Href = "https://example.com/page?foo=bar#section1"
        };

        // Act
        var result = linkItem.ExtractRemainingPath();

        // Assert
        Assert.That(result, Is.EqualTo("?foo=bar#section1"));
    }

    [Test]
    public void ExtractRemainingPath_ShouldReturnQueryOnly_WhenNoEpsRemainingPathAndNoFragment()
    {
        // Arrange
        var linkItem = new LinkItem
        {
            Href = "https://example.com/page?foo=bar"
        };

        // Act
        var result = linkItem.ExtractRemainingPath();

        // Assert
        Assert.That(result, Is.EqualTo("?foo=bar"));
    }

    [Test]
    public void ExtractRemainingPath_ShouldReturnEmptyQuery_WhenHrefDoesNotContainQuery()
    {
        // Arrange
        var linkItem = new LinkItem
        {
            Href = "https://example.com/page"
        };

        // Act
        var result = linkItem.ExtractRemainingPath();

        // Assert
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void BuildAbsoluteUrl_ShouldReturnNull_WhenUrlIsNull()
    {
        // Arrange
        string url = null;

        // Act
        var result = url.BuildAbsoluteUrl();

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetPrevNextMetaLink_ShouldReturnNull_WhenOnlyOnePage()
    {
        // Arrange
        var uri = new Uri("https://example.com/listing?page=1");
        int pageIndex = 1;
        int pageSize = 10;
        int totalRecords = 5; // 1 page only
        var paramName = "page";

        // Act
        var result = UrlHelpers.GetPrevNextMetaLink(uri, pageIndex, pageSize, totalRecords, paramName);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetPrevNextMetaLink_ShouldReturnNextLink_WhenAtFirstPage()
    {
        // Arrange
        var uri = new Uri("https://example.com/listing?category=abc&page=1&extra=123");
        int pageIndex = 1;
        int pageSize = 5;
        int totalRecords = 15; // 3 pages
        var paramName = "page";
        var paramsToKeep = new List<string> { "category" };

        // Act
        var result = UrlHelpers.GetPrevNextMetaLink(uri, pageIndex, pageSize, totalRecords, paramName, paramsToKeep);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Item1, Is.Empty); // no prev link
        Assert.That(result.Item2, Does.Contain("page=2"));
        Assert.That(result.Item2, Does.Contain("category=abc"));
        Assert.That(result.Item2, Does.Not.Contain("extra=123"));
    }

    [Test]
    public void GetPrevNextMetaLink_ShouldReturnBothPrevAndNext_WhenAtMiddlePage()
    {
        // Arrange
        var uri = new Uri("https://example.com/listing?page=3");
        int pageIndex = 3;
        int pageSize = 10;
        int totalRecords = 50; // 5 pages
        var paramName = "page";

        // Act
        var result = UrlHelpers.GetPrevNextMetaLink(uri, pageIndex, pageSize, totalRecords, paramName);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Item1, Does.Contain("page=2"));
        Assert.That(result.Item2, Does.Contain("page=4"));
    }

    [Test]
    public void GetPrevNextMetaLink_ShouldReturnPrevWithoutPageParam_WhenAtSecondPage()
    {
        // Arrange
        var uri = new Uri("https://example.com/listing?page=2");
        int pageIndex = 2;
        int pageSize = 10;
        int totalRecords = 30; // 3 pages
        var paramName = "page";

        // Act
        var result = UrlHelpers.GetPrevNextMetaLink(uri, pageIndex, pageSize, totalRecords, paramName);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Item1, Does.Not.Contain("page=")); // cleaned for page 1
        Assert.That(result.Item2, Does.Contain("page=3"));
    }

    [Test]
    public void GetPrevNextMetaLink_ShouldReturnOnlyPrev_WhenAtLastPage()
    {
        // Arrange
        var uri = new Uri("https://example.com/listing?page=3");
        int pageIndex = 3;
        int pageSize = 10;
        int totalRecords = 25; // only 3 pages
        var paramName = "page";

        // Act
        var result = UrlHelpers.GetPrevNextMetaLink(uri, pageIndex, pageSize, totalRecords, paramName);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Item1, Does.Contain("page=2"));
        Assert.That(result.Item2, Is.Empty);
    }


    [Test]
    public void GetAuthorityPart_ShouldReturnAuthority_WhenUrlIsComplete()
    {
        // Arrange
        var context = new DefaultHttpContext();
        var request = context.Request;
        request.Scheme = "https";
        request.Host = new HostString("example.com", 443);
        request.Path = "/some/path";
        request.QueryString = new QueryString("?key=value");

        // Act
        var result = request.GetAuthorityPart();

        // Assert
        Assert.That(result, Is.EqualTo("https://example.com"));
    }

    [Test]
    public void GetAuthorityPart_ShouldIncludePort_WhenNotDefault()
    {
        // Arrange
        var context = new DefaultHttpContext();
        var request = context.Request;
        request.Scheme = "http";
        request.Host = new HostString("localhost", 8080);
        request.Path = "/";

        // Act
        var result = request.GetAuthorityPart();

        // Assert
        Assert.That(result, Is.EqualTo("http://localhost:8080"));
    }

    [Test]
    public void IsExternal_ShouldReturnTrue_WhenUrlIsNull()
    {
        // Arrange
        Url url = null;

        // Act
        var result = url.IsExternal();

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void IsExternal_ShouldReturnTrue_WhenUrlIsEmpty()
    {
        // Arrange
        var url = new Url(string.Empty);

        // Act
        var result = url.IsExternal();

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void IsExternal_ShouldReturnTrue_WhenRouteReturnsNull()
    {
        // Arrange
        var url = new Url("/nonexistent/page");

        var result = url.IsExternal();

        Assert.That(result, Is.True);
    }

    [Test]
    public void IsMediaData_ShouldReturnFalse_WhenUrlIsNull()
    {
        Url url = null;

        var result = url.IsMediaData();

        Assert.That(result, Is.False);
    }

    [Test]
    public void IsMediaData_ShouldReturnFalse_WhenUrlIsEmpty()
    {
        var url = new Url(string.Empty);

        var result = url.IsMediaData();

        Assert.That(result, Is.False);
    }
    
    
}