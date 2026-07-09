using EPiServer;
using EPiServer.ServiceLocation;
using Ericsson.Configuration.Kaltura;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Ericsson.Core.Tests.Helpers;

public class ViewModelHelpersTests
{
    private Mock<ISettingRepository> _mockSettingRepo;
    private Mock<IServiceProvider> _mockServiceProvider;
    private Mock<ContentLocator> _mockContentLocator;


    [SetUp]
    public void SetUp()
    {
        var kalturaConfig = new KalturaSection(new ConfigurationManager())
        {
            PartnerId = 999,
            HeroVideoUiConfId = 777
        };

        _mockSettingRepo = new Mock<ISettingRepository>();
        _mockSettingRepo.Setup(r => r.SiteSettings.EnabledVideoPlayer).Returns("123");
        _mockSettingRepo.Setup(r => r.SiteSettings.EnabledAudioPlayer).Returns("234");

        _mockContentLocator = new Mock<ContentLocator>();

        // Setup the service locator mock provider
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockServiceProvider.Setup(x => x.GetService(typeof(ISettingRepository))).Returns(_mockSettingRepo.Object);
        _mockServiceProvider.Setup(x => x.GetService(typeof(KalturaSection))).Returns(kalturaConfig);
        _mockServiceProvider.Setup(x => x.GetService(typeof(ContentLocator))).Returns(_mockContentLocator);

        ServiceLocator.SetServiceProvider(_mockServiceProvider.Object);
    }


    [Test]
    public void GetVideoDataModel_Should_Returns_Expected_Model_When_Using_Valid_Entry()
    {
        // Arrange
        var entry = "abc123";

        // Act
        var result = ViewModelHelpers.GetVideoDataModel(entry, true);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result.EntryId, Is.EqualTo("abc123"));
        Assert.That(result.PartnerId, Is.EqualTo(999));
        Assert.That(result.UiConfId, Is.EqualTo(123));
        Assert.That(result.HeroVideoUiConfId, Is.EqualTo(777));
        Assert.IsTrue(result.IsHeroBackgroundVideo);
    }

    [Test]
    public void GetVideoDataModel_Should_Return_Null_When_Entry_Is_Empty()
    {
        // Act
        var result = ViewModelHelpers.GetVideoDataModel("");

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void GetKalturaManifestUrl_Should_Return_Expected_Url()
    {
        // Arrange
        var entryId = "test";
        var expectedUrl =
            $"https://cdnapisec.kaltura.com/p/999/sp/99900/playManifest/entryId/{entryId}/format/applehttp/protocol/https";

        // Act
        var result = ViewModelHelpers.GetKalturaManifestUrl(entryId);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result, Is.EqualTo(expectedUrl));
    }

    [Test]
    public void GetKalturaManifestUrl_Should_Return_Null_When_Entry_Is_Empty()
    {
        // Arrange
        var entryId = "";

        // Act
        var result = ViewModelHelpers.GetKalturaManifestUrl(entryId);

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void GetAudioDataModel_Should_Returns_Expected_Model_When_Using_Valid_Entry()
    {
        // Arrange
        var entry = "abc123";

        // Act
        var result = ViewModelHelpers.GetAudioDataModel(entry);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result.EntryId, Is.EqualTo("abc123"));
        Assert.That(result.PartnerId, Is.EqualTo(999));
        Assert.That(result.UiConfId, Is.EqualTo(234));
        Assert.That(result.HeroVideoUiConfId, Is.EqualTo(777));
    }

    [Test]
    public void GetAudioDataModel_Should_Return_Null_When_Entry_Is_Empty()
    {
        // Act
        var result = ViewModelHelpers.GetAudioDataModel("");

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void RetrieveBlogFooter_Return_Model_From_BlogStartPage()
    {
        // Arrange
        var leftUrl = new Url("https://left.com");
        var rightUrl = new Url("https://right.com");
        var startPage = new BlogStartPage
        {
            FooterLeftButtonLink = leftUrl,
            FooterLeftHeading = "Left Heading",
            FooterLeftButtonText = "Left Button",
            FooterLeftText = "Left Text",
            FooterRightButtonLink = rightUrl,
            FooterRightButtonText = "Right Button",
            FooterRightHeading = "Right Heading",
            FooterRightText = "Right Text"
        };

        // Act
        var result = ViewModelHelpers.RetrieveBlogFooter(startPage);

        // Assert
        Assert.That(result.FooterLeftHeading, Is.EqualTo("Left Heading"));
        Assert.That(result.FooterRightHeading, Is.EqualTo("Right Heading"));
        Assert.That(result.FooterLeftButtonText, Is.EqualTo("Left Button"));
        Assert.That(result.FooterRightButtonText, Is.EqualTo("Right Button"));
        Assert.That(result.FooterLeftText, Is.EqualTo("Left Text"));
        Assert.That(result.FooterRightText, Is.EqualTo("Right Text"));
        Assert.That(result.FooterLeftButtonLink.ToString(), Is.EqualTo(leftUrl.ToString()));
        Assert.That(result.FooterRightButtonLink.ToString(), Is.EqualTo(rightUrl.ToString()));
    }

    [Test]
    public void RetrieveBlogFooter_Return_Null_When_StartPage_Is_Null()
    {
        // Act
        var result = ViewModelHelpers.RetrieveBlogFooter(null);

        // Assert
        Assert.IsNull(result);
    }
}