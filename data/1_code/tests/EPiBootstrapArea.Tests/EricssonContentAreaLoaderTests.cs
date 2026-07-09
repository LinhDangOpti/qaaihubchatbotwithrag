using EPiServer;
using EPiServer.Core;
using EPiServer.Web;
using EPiServer.Core.Html.StringParsing;
using Moq;
using NUnit.Framework;
using System.Globalization;

namespace EPiBootstrapArea.Tests;

[TestFixture]
public class EricssonContentAreaLoaderTests
{
    private Mock<IContentLoader> _contentLoaderMock;
    private Mock<IContextModeResolver> _contextModeResolverMock;
    private Mock<DisplayOptions> _displayOptionsMock;
    private Mock<IContentLanguageAccessor> _languageAccessorMock;
    private Mock<IContentLanguageSettingsHandler> _languageSettingsHandlerMock;

    private EricssonContentAreaLoader _loader;
    private CultureInfo _testCulture;

    [SetUp]
    public void SetUp()
    {
        _contentLoaderMock = new Mock<IContentLoader>();
        _contextModeResolverMock = new Mock<IContextModeResolver>();
        _displayOptionsMock = new Mock<DisplayOptions>();
        _languageAccessorMock = new Mock<IContentLanguageAccessor>();
        _languageSettingsHandlerMock = new Mock<IContentLanguageSettingsHandler>();

        _testCulture = new CultureInfo("en");
        _languageAccessorMock.Setup(x => x.Language).Returns(_testCulture);

        _loader = new EricssonContentAreaLoader(
            _contentLoaderMock.Object,
            _contextModeResolverMock.Object,
            _displayOptionsMock.Object,
            _languageAccessorMock.Object,
            _languageSettingsHandlerMock.Object
        );
    }

    [Test]
    public void Get_ShouldReturnContent_WhenTryGetByContentLinkSucceeds()
    {
        var contentLink = new ContentReference(123);
        var item = new ContentAreaItem { ContentLink = contentLink };
        var mockContent = Mock.Of<IContent>();

        _contentLoaderMock
            .Setup(x => x.TryGet(contentLink, It.IsAny<LoaderOptions>(), out mockContent))
            .Returns(true);

        var result = _loader.Get(item, ContextMode.Default);

        Assert.That(result, Is.EqualTo(mockContent));
    }

    [Test]
    public void Get_ShouldReturnContent_WhenTryGetByGuidSucceeds()
    {
        var contentGuid = Guid.NewGuid();
        var item = new ContentAreaItem { ContentGuid = contentGuid };
        var mockContent = Mock.Of<IContent>();

        _contentLoaderMock
            .Setup(x => x.TryGet(contentGuid, It.IsAny<LoaderOptions>(), out mockContent))
            .Returns(true);

        var result = _loader.Get(item, ContextMode.Default);

        Assert.That(result, Is.EqualTo(mockContent));
    }


    [Test]
    public void LoadDisplayOption_ShouldReturnCorrectDisplayOption()
    {
        var item = new ContentAreaItem
        {
            RenderSettings = new Dictionary<string, object>
            {
                { ContentFragment.ContentDisplayOptionAttributeName, "half" }
            }
        };

        var displayOption = new DisplayOption { Tag = "half" };
        _displayOptionsMock
            .Setup(x => x.Get("half"))
            .Returns(displayOption);

        var result = _loader.LoadDisplayOption(item);

        Assert.That(result, Is.EqualTo(displayOption));
    }

    [Test]
    public void LoadDisplayOption_ShouldReturnNull_WhenRenderSettingsIsNull()
    {
        var item = new ContentAreaItem { RenderSettings = null };
        var result = _loader.LoadDisplayOption(item);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void LoadDisplayOption_ShouldReturnNull_WhenKeyNotPresent()
    {
        var item = new ContentAreaItem
        {
            RenderSettings = new Dictionary<string, object>()
        };

        var result = _loader.LoadDisplayOption(item);

        Assert.That(result, Is.Null);
    }
}