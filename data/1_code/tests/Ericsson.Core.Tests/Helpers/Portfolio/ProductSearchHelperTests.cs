using EPiServer;
using EPiServer.Core;
using Ericsson.Configuration;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Ericsson.Core.Tests.Helpers.Portfolio;

public class ProductSearchHelperTests
{
    private Mock<IProductVariables> _productVariablesMock;
    private Mock<IWebsiteLogger> _loggerMock;
    private Mock<IPageCriteriaQueryService> _pageCriteriaQueryServiceMock;
    private GeneralConfiguration _generalConfiguration;
    private Mock<IContentRepository> _contentRepositoryMock;

    private ProductSearchHelper _productSearchHelper;

    protected IConfiguration _configuration;

    [SetUp]
    public void Setup()
    {
        _pageCriteriaQueryServiceMock = new Mock<IPageCriteriaQueryService>();
        _contentRepositoryMock = new Mock<IContentRepository>();
        _productVariablesMock = new Mock<IProductVariables>();
        _loggerMock = new Mock<IWebsiteLogger>();

        SetupConfiguration();

        _productSearchHelper = new ProductSearchHelper(
            _productVariablesMock.Object,
            _loggerMock.Object,
            _pageCriteriaQueryServiceMock.Object,
            _generalConfiguration,
            _contentRepositoryMock.Object);
    }

    #region Tests

    [Test]
    public void GetAllProductPages_WithValidContainer_ReturnsProductPagesList()
    {
        // Arrange
        var container = new PageReference(1);
        var productPages = new List<ProductPage> { new(), new() };
        var pageDataCollection = new PageDataCollection
        {
            productPages[0],
            productPages[1]
        };
        
        _pageCriteriaQueryServiceMock
            .Setup(x => x.FindAllPagesWithCriteria(
                It.IsAny<PageReference>(),
                It.IsAny<PropertyCriteriaCollection>(),
                null,
                It.IsAny<LanguageSelector>()))
            .Returns(pageDataCollection);

        // Act
        var result = _productSearchHelper.GetAllProductPages(container);

        // Assert
        Assert.NotNull(result);
        Assert.AreEqual(2, result.Count);
    }

    [Test]
    public void GetAllProductPages_WithNoProductPages_ReturnsEmptyList()
    {
        // Arrange
        var container = new PageReference(1);
        var pageDataCollection = new PageDataCollection();
        
        _pageCriteriaQueryServiceMock
            .Setup(x => x.FindAllPagesWithCriteria(It.IsAny<PageReference>(), It.IsAny<PropertyCriteriaCollection>(),
                null, It.IsAny<LanguageSelector>()))
            .Returns(pageDataCollection);

        // Act
        var result = _productSearchHelper.GetAllProductPages(container);

        // Assert
        Assert.NotNull(result);
        Assert.IsEmpty(result);
    }

    #endregion
    private void SetupConfiguration()
    {
        var projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)
            ?.Parent?.Parent?.Parent?.Parent?.Parent?.FullName;

        var websiteProjectPath = Path.Combine(projectDirectory, "src", "Ericsson.Website");
        var appsettingsPath = Path.Combine(websiteProjectPath, "appsettings.json");
        var appsettingsProductionPath = Path.Combine(websiteProjectPath, "appsettings.Production.json");

        _configuration = new ConfigurationBuilder()
            .AddJsonFile(appsettingsPath, optional: false, reloadOnChange: true)
            .AddJsonFile(appsettingsProductionPath, optional: true, reloadOnChange: true)
            .Build();

        _generalConfiguration = new GeneralConfiguration(_configuration);
    }
}