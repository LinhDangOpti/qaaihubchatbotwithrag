using System.Globalization;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Moq;

namespace Ericsson.Core.Tests.Extensions;

public class ContentReferenceExtensionsTests
{
    protected Mock<IServiceProvider> _mockServiceProvider;
    protected Mock<ISettingRepository> _mockSettingRepository;
    
    [SetUp]
    public void InitializeTest()
    {
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockSettingRepository = new Mock<ISettingRepository>();
        _mockServiceProvider.Setup(x => x.GetService(typeof(ISettingRepository))).Returns(_mockSettingRepository.Object);
        ServiceLocator.SetServiceProvider(_mockServiceProvider.Object);
    }
    
    [Test]
    public void Fallback_ShouldReturnFallback_WhenContentReferenceIsNull()
    {
        // Arrange
        var content = ContentReference.EmptyReference;
        var fallBackContent = new ContentReference(1);
        
        // Act
        var result = content.Fallback(fallBackContent);
        
        // Assert
        Assert.AreSame(result, fallBackContent);
    }
    
    [Test]
    public void Fallback_ShouldReturnContent_WhenContentReferenceIsNotNull()
    {
        // Arrange
        var content = new ContentReference(1);
        var fallBackContent = new ContentReference(2);
        
        // Act
        var result = content.Fallback(fallBackContent);
        
        // Assert
        Assert.AreSame(result, content);
        Assert.AreNotSame(result, fallBackContent);
    }

    [Test]
    public void IsEnglishLanguage_ShouldReturnTrue_WhenCurrentLanguageIsEnglish()
    {
        // Arrange
        var mockPage = new Mock<ArticlePage>();
        mockPage.Setup(x => x.Language).Returns(new CultureInfo("en"));
        
        // Act
        var result = mockPage.Object.IsEnglishLanguage();
        
        // Assert
        Assert.IsTrue(result);
    }
    
    [Test]
    public void IsEnglishLanguage_ShouldReturnFalse_WhenCurrentLanguageIsNotEnglish()
    {
        // Arrange
        var mockPage = new Mock<ArticlePage>();
        mockPage.Setup(x => x.Language).Returns(new CultureInfo("sv-se"));
        
        // Act
        var result = mockPage.Object.IsEnglishLanguage();
        
        // Assert
        Assert.IsFalse(result);
    }
    
    [Test]
    public void GetRelatedContentSource_ShouldReturnNull_WhenCurrentPageLanguageIsNotEnglish()
    {
        // Arrange
        var mockPage = new Mock<ArticlePage>();
        mockPage.Setup(x => x.Language).Returns(new CultureInfo("sv-se"));
        
        // Act
        var result = mockPage.Object.GetRelatedContentSource();
        
        // Assert
        Assert.IsNull(result);
    }
    
    [Test]
    public void GetRelatedContentSource_ShouldReturnNull_WhenSettingsIsEmpty()
    {
        // Arrange
        var mockPage = new Mock<ArticlePage>();
        mockPage.Setup(x => x.Language).Returns(new CultureInfo("en"));
        _mockSettingRepository.Setup(x => x.SiteSettings.BrightEdgeRelatedContentAreas).Returns(string.Empty);
        
        // Act
        var result = mockPage.Object.GetRelatedContentSource();
        
        // Assert
        Assert.IsNull(result);
    }
    
    [Test]
    public void GetRelatedContentSource_ShouldReturnBrightEdge_WhenBrightEdgeRelatedContentAreasContainsPageTypeName()
    {
        // Arrange
        var mockPage = new Mock<ArticlePage>();
        mockPage.Setup(x => x.Language).Returns(new CultureInfo("en"));
        mockPage.Setup(x => x.PageTypeName).Returns("test");
        _mockSettingRepository.Setup(x => x.SiteSettings.BrightEdgeRelatedContentAreas).Returns("test,test1,test2,test3");
        
        // Act
        var result = mockPage.Object.GetRelatedContentSource();
        
        // Assert
        Assert.AreEqual(result, RelatedContentSource.BrightEdge);
    }
    
    [Test]
    public void GetRelatedContentSource_ShouldReturnWordCloud_WhenWordCloudRelatedContentAreasContainsPageTypeName()
    {
        // Arrange
        var mockPage = new Mock<ArticlePage>();
        mockPage.Setup(x => x.Language).Returns(new CultureInfo("en"));
        mockPage.Setup(x => x.PageTypeName).Returns("test");
        _mockSettingRepository.Setup(x => x.SiteSettings.WordCloudRelatedContentAreas).Returns("test,test1,test2,test3");
        
        // Act
        var result = mockPage.Object.GetRelatedContentSource();
        
        // Assert
        Assert.AreEqual(result, RelatedContentSource.WordCloud);
    }
}