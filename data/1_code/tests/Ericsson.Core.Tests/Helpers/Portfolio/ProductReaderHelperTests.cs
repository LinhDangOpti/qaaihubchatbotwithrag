using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Ericsson.Core.Tests.Helpers.Portfolio;

public class ProductReaderHelperTests
{
    private Mock<IHttpClientHelper<Pcat>> _httpClientHelperMock;
    private PcatConfiguration _pcatConfiguration;
    protected IConfiguration _configuration;

    private ProductReaderHelper _productReaderHelper;
    
    [SetUp]
    public void Setup()
    {
        _httpClientHelperMock = new  Mock<IHttpClientHelper<Pcat>>();

        SetupPcatConfiguration();
        
        _productReaderHelper = new ProductReaderHelper(_httpClientHelperMock.Object, _pcatConfiguration);
    }

    #region Tests

    [Test]
    public async Task ReadProductStructure_ReturnsProductStructureResponse()
    {
        // Arrange
        var expectedResponse = new ProductStructureResponse
        {
            Products =
            [
                new Product { Code = "P001", Name = "Product 1" },
                new Product { Code = "P002", Name = "Product 2" }
            ]
        };
        
        _httpClientHelperMock
            .Setup(x => x.Get<ProductStructureResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync(expectedResponse);
    
        // Act
        var result = await _productReaderHelper.ReadProductStructure();
    
        // Assert
        Assert.NotNull(result);
        Assert.AreEqual(expectedResponse, result);
    }
    
    [Test]
    public async Task ReadProductDetails_WithValidProductCode_ReturnsProductDetailsResponse()
    {
        // Arrange
        var productCode = "validCode";
        var expectedProduct = new Product();
        
        _httpClientHelperMock
            .Setup(x => x.Get<Product>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync(expectedProduct);
    
        // Act
        var result = await _productReaderHelper.ReadProductDetails(productCode);
    
        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Product);
        Assert.AreEqual(expectedProduct, result.Product);
    }
    
    [Test]
    public void GetApiConfiguration_WithPcatStructureApi_ReturnsCorrectConfiguration()
    {
        // Act
        var result = _productReaderHelper.GetApiConfiguration(ApiServices.PcatStructureApi);
    
        // Assert
        Assert.NotNull(result);
        Assert.AreEqual(_pcatConfiguration.PcatStructureApi, result.BaseAddress);
        Assert.AreEqual(Global.TokenCacheKeys.ProductCatalog, result.TokenCacheKey);
    }
    
    [Test]
    public void GetApiConfiguration_WithInvalidServiceType_ReturnsEmptyBaseAddress()
    {
        // Act
        var result = _productReaderHelper.GetApiConfiguration((ApiServices)999);
    
        // Assert
        Assert.NotNull(result);
        Assert.AreEqual(string.Empty, result.BaseAddress);
    }

    #endregion
    
    private void SetupPcatConfiguration()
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

        _pcatConfiguration = new PcatConfiguration(_configuration);
    }
}