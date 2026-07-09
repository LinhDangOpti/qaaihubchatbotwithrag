using System.Globalization;
using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api;
using EPiServer.Find.UnifiedSearch;
using EPiServer.ServiceLocation;
using Ericsson.Configuration.CachingRules;
using Ericsson.Core.Models.Search;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Ericsson.FindSearch.Tests;

public class EpiFindSearchProviderTests
{
    protected IConfiguration _configuration;
    protected Mock<ISettingRepository> _mockSettingRepository;
    protected Mock<IHttpContextAccessor> _mockHttpContextAccessor;
    protected CachingRuleSection _mockCachingRuleSection;
    protected Mock<IServiceProvider> _mockServiceProvider;
    protected Mock<IClient> _mockClient;
    protected Mock<IContentLanguageAccessor> _mockContentLanguageAccessor;
    protected Mock<ISearchContent> _mockSearchContent;
    private Mock<IQueriedSearch<ISearchContent>> _mockQueriedSearch;

    [SetUp]
    public void Setup()
    {
        var cultureInfo = new CultureInfo("en-US");
        
        _configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        _mockSettingRepository = new Mock<ISettingRepository>();
        _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockClient = new Mock<IClient>();
        _mockQueriedSearch = new Mock<IQueriedSearch<ISearchContent>>();
        
        _mockContentLanguageAccessor = new Mock<IContentLanguageAccessor>();
        _mockContentLanguageAccessor.Setup(x => x.Language).Returns(cultureInfo);
        _mockSearchContent = new Mock<ISearchContent>();
        
        _mockCachingRuleSection = _configuration.GetSection("cachingRules") as CachingRuleSection;
        
        _mockServiceProvider
            .Setup(x => x.GetService(typeof(IClient)))
            .Returns(_mockClient.Object);
        
        _mockServiceProvider
            .Setup(x => x.GetService(typeof(IContentLanguageAccessor)))
            .Returns(_mockContentLanguageAccessor.Object);
        
        ServiceLocator.SetServiceProvider(_mockServiceProvider.Object);
    }

    [Test]
    public void Search_EmptyQuery_ReturnsEmptyResult()
    {
        // Arrange
        var searchProvider = new EpiFindSearchProvider(
            _mockCachingRuleSection,
            _mockSettingRepository.Object,
            _mockHttpContextAccessor.Object);

        var emptyRequest = new WebsiteSearchBaseRequest { Query = string.Empty };
        var whitespaceRequest = new WebsiteSearchBaseRequest { Query = "   " };

        // Act
        var emptyResult = searchProvider.Search(emptyRequest);
        var whitespaceResult = searchProvider.Search(whitespaceRequest);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(emptyResult.Hits, Is.Empty);
            Assert.That(emptyResult.TotalHits, Is.EqualTo(0));
            Assert.That(whitespaceResult.Hits, Is.Empty);
            Assert.That(whitespaceResult.TotalHits, Is.EqualTo(0));
        });
    }
}