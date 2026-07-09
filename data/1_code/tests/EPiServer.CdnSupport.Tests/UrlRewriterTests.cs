using System.Security.Principal;
using EPiServer.Core;
using EPiServer.Core.Routing;
using EPiServer.Core.Routing.Pipeline;
using EPiServer.Security;
using EPiServer.Web;
using Ericsson.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace EPiServer.CdnSupport.Tests;

public class UrlRewriterTests
{
    protected IConfiguration _configuration;
    protected AssetsConfiguration _mockAssetsConfiguration;
    protected Mock<IHttpContextAccessor> _mockHttpContextAccessor;
    protected Mock<IContextModeResolver> _mockContextModeResolver;
    protected Mock<IOptions<CdnSupportOptions>> _mockCdnSupportOptions;
    protected Mock<IContentLoader> _mockContentLoader;
    protected Mock<IContent> _mockContent;
    protected Mock<ISecurityDescriptor> _mockSecurityDescriptor;


    [SetUp]
    public void Setup()
    {
        _configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        _mockContextModeResolver = new Mock<IContextModeResolver>();
        _mockCdnSupportOptions = new Mock<IOptions<CdnSupportOptions>>();
        _mockAssetsConfiguration = new AssetsConfiguration(_configuration);
        _mockContentLoader = new Mock<IContentLoader>();
        _mockContent = new Mock<IContent>();
        _mockSecurityDescriptor = new Mock<ISecurityDescriptor>();
    }

    [Test]
    public void GeneratedUrl_ShouldNotModifyUrl_WhenInEditOrPreviewMode()
    {
        // Arrange
        _mockContextModeResolver.Setup(c => c.CurrentMode).Returns(ContextMode.Edit);

        var mockLoader = new Mock<IContentLoader>();
        var mockOptions = new Mock<IOptions<CdnSupportOptions>>();

        var urlRewriter = new UrlRewriter(_mockHttpContextAccessor.Object,
            _mockContextModeResolver.Object,
            mockLoader.Object,
            mockOptions.Object,
            _mockAssetsConfiguration);

        var sender = new object();
        var originalUrl = new UrlBuilder("/siteAssetsPath_value/sample.jpg");
        var e = new UrlGeneratorEventArgs
        {
            Context = new UrlGeneratorContext(new ContentReference(123456))
            {
                Url = originalUrl,
            },
        };

        // Act
        urlRewriter.GeneratedUrl(sender, e);

        // Assert
        Assert.AreEqual(_mockContextModeResolver.Object.CurrentMode.EditOrPreview(), true);
        Assert.AreEqual(e.Context.Url.Path, originalUrl.Path);
    }

    [Test]
    public void GeneratedUrl_ShouldNotModifyUrl_WhenNotAValidMediaPath()
    {
        // Arrange
        _mockContextModeResolver.Setup(c => c.CurrentMode).Returns(ContextMode.Default);

        var mockLoader = new Mock<IContentLoader>();
        var mockOptions = new Mock<IOptions<CdnSupportOptions>>();

        var urlRewriter = new UrlRewriter(_mockHttpContextAccessor.Object,
            _mockContextModeResolver.Object,
            mockLoader.Object,
            mockOptions.Object,
            _mockAssetsConfiguration);

        var mediaPaths = new[]
        {
            "/" + _mockAssetsConfiguration.ContentAssetsPath, "/" + _mockAssetsConfiguration.SiteAssetsPath,
            "/" + _mockAssetsConfiguration.GlobalAssetsPath
        };

        var sender = new object();
        var originalUrl = new UrlBuilder("/NotAValidMediaPath/sample.jpg");
        var e = new UrlGeneratorEventArgs
        {
            Context = new UrlGeneratorContext(new ContentReference(123456))
            {
                Url = originalUrl,
            },
        };

        // Act
        urlRewriter.GeneratedUrl(sender, e);

        // Assert
        Assert.AreEqual(_mockContextModeResolver.Object.CurrentMode.EditOrPreview(), false);
        Assert.AreEqual(!mediaPaths.Any(p => e.Context.Url.Path.StartsWith(p)), true);
        Assert.AreEqual(e.Context.Url.Path, originalUrl.Path);
    }

    [Test]
    public void GeneratedUrl_ShouldModifyUrl_WhenInDefaultModeAndValidMediaPath()
    {
        // Arrange
        _mockContextModeResolver.Setup(c => c.CurrentMode).Returns(ContextMode.Default);
        var mockSecurable = _mockContent.As<ISecurable>();
        var mockChangeTrackable = _mockContent.As<IChangeTrackable>();

        var mockContentObject = _mockContent.Object;

        mockChangeTrackable.Setup(ct => ct.Saved).Returns(DateTime.Now);
        _mockContentLoader.Setup(l => l.TryGet(It.IsAny<ContentReference>(), out mockContentObject)).Returns(true);
        _mockSecurityDescriptor.Setup(sd => sd.HasAccess(It.IsAny<IPrincipal>(), AccessLevel.Read)).Returns(true);
        mockSecurable.Setup(s => s.GetSecurityDescriptor()).Returns(_mockSecurityDescriptor.Object);

        _mockCdnSupportOptions.Setup(o => o.Value).Returns(new CdnSupportOptions { OverrideHost = "cdn.example.com" });

        var urlRewriter = new UrlRewriter(_mockHttpContextAccessor.Object,
            _mockContextModeResolver.Object,
            _mockContentLoader.Object,
            _mockCdnSupportOptions.Object,
            _mockAssetsConfiguration);

        var sender = new object();
        var originalUrl = new UrlBuilder($"/{_mockAssetsConfiguration.ContentAssetsPath}/sample.jpg");
        var e = new UrlGeneratorEventArgs
        {
            Context = new UrlGeneratorContext(new ContentReference(123456))
            {
                Url = originalUrl,
            },
        };

        // Act
        urlRewriter.GeneratedUrl(sender, e);

        // Assert
        Assert.AreEqual(_mockContextModeResolver.Object.CurrentMode.EditOrPreview(), false);
        Assert.AreEqual(e.Context.Url.Host, "cdn.example.com");
        StringAssert.StartsWith(
            $"/{UrlRewriter.Unique(mockContentObject)}/{_mockAssetsConfiguration.ContentAssetsPath}/sample.jpg",
            e.Context.Url.Path);
    }

    [Test]
    public void ResolvingUrl_ShouldNotModifyUrl_WhenPathDoesNotStartWithValidHash()
    {
        // Arrange
        _mockContextModeResolver.Setup(c => c.CurrentMode).Returns(ContextMode.Default);

        var urlRewriter = new UrlRewriter(_mockHttpContextAccessor.Object,
            _mockContextModeResolver.Object,
            _mockContentLoader.Object,
            _mockCdnSupportOptions.Object,
            _mockAssetsConfiguration);

        var sender = new object();
        var originalUrl = new Url("/invalid-path/sample.jpg");
        var e = new UrlResolverEventArgs
        {
            Context = new UrlResolverContext(new Uri("http://www.example.com/invalid-path/sample.jpg"))
            {
                Url = originalUrl,
            },
        };

        // Act
        urlRewriter.ResolvingUrl(sender, e);

        // Assert
        Assert.AreEqual(originalUrl.Path, e.Context.Url.Path);
    }

    [Test]
    public void ResolvingUrl_ShouldNotModifyUrl_WhenPathStartsWithValidHashButDoesNotMatchMediaPaths()
    {
        // Arrange
        _mockContextModeResolver.Setup(c => c.CurrentMode).Returns(ContextMode.Default);

        var urlRewriter = new UrlRewriter(_mockHttpContextAccessor.Object,
            _mockContextModeResolver.Object,
            _mockContentLoader.Object,
            _mockCdnSupportOptions.Object,
            _mockAssetsConfiguration);

        var sender = new object();
        var originalUrl = new Url("/abcdef/non-media-path/sample.jpg");
        var e = new UrlResolverEventArgs
        {
            Context = new UrlResolverContext(new Uri("http://www.example.com/abcdef/non-media-path/sample.jpg"))
            {
                Url = originalUrl,
            },
        };

        // Act
        urlRewriter.ResolvingUrl(sender, e);

        // Assert
        Assert.AreEqual(originalUrl.Path, e.Context.Url.Path);
    }

    [Test]
    public void ResolvingUrl_ShouldCorrectlyProcessUrlsWithQueryParameters()
    {
        // Arrange
        _mockContextModeResolver.Setup(c => c.CurrentMode).Returns(ContextMode.Default);

        var urlRewriter = new UrlRewriter(_mockHttpContextAccessor.Object,
            _mockContextModeResolver.Object,
            _mockContentLoader.Object,
            _mockCdnSupportOptions.Object,
            _mockAssetsConfiguration);

        var sender = new object();
        var originalUrl =
            new Url($"/abcdef/{_mockAssetsConfiguration.ContentAssetsPath}/sample.jpg?width=100&height=200");
        var e = new UrlResolverEventArgs
        {
            Context = new UrlResolverContext(new Uri(
                $"http://www.example.com/abcdef/{_mockAssetsConfiguration.ContentAssetsPath}/sample.jpg?width=100&height=200"))
            {
                Url = originalUrl,
            },
        };

        // Act
        urlRewriter.ResolvingUrl(sender, e);

        // Assert
        Assert.AreEqual($"/{_mockAssetsConfiguration.ContentAssetsPath}/sample.jpg", e.Context.Url.Path);
        Assert.AreEqual("?width=100&height=200", e.Context.Url.Query);
    }
}