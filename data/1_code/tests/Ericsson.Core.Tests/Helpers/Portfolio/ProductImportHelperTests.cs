using System.Collections.Concurrent;
using EPiServer;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Core;
using EPiServer.Data;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Formatters;
using EPiServer.Framework.Cache;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Application.Contracts;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Ericsson.Core.Tests.Helpers.Portfolio;

public class ProductImportHelperTests
{
    private Mock<IWebsiteLogger> _mockLogger;
    private Mock<IProductReaderHelper> _mockProductReaderHelper;
    private Mock<IProductSearchHelper> _mockProductSearchHelper;
    private Mock<IProductPageCreatorHelper> _mockPageCreatorHelper;
    private Mock<IContentRepository> _mockContentRepository;
    private Mock<IBaseDdsService<ProductCatalogConfig>> _mockDdsService;
    private Mock<ICfCacheService> _mockCacheService;
    private Mock<IUrlResolver> _mockUrlResolver;
    private Mock<IContentStoreModelCreator> _mockContentStoreModelCreator;
    private Mock<IContentLanguageAccessor> _mockContentLanguageAccessor;
    private Mock<IContentChangeManager> _mockContentChangeManager;
    private Mock<IObjectInstanceCache> _mockObjectInstanceCache;
    private Mock<SystemTextJsonSettingsOptions> _mockJsonSettingsOptions;
    private Mock<IUserImpersonation> _mockUserImpersonation;
    private Mock<IServiceLocator> _mockServiceLocator;
    private Mock<IRAppService> _mockRAppService;
    
    private ContentEventIndexer _contentEventIndexer;
    private Mock<IContentIndexer> _mockContentIndexer;
    private Mock<IContentProviderManager> _mockContentProviderManager;
    private Mock<ContentAssetHelper> _mockContentAssetHelper;
    private Mock<IOptions<FindOptions>> _mockFindOptions;
    private Mock<IOptions<FindCmsOptions>> _mockFindCmsOptions;
    private Mock<DataAccessOptions> _mockDataAccessOptions;
    private ContentChangedEventStore _contentChangedEventStore;
    private EventedIndexingSettings _eventedIndexingSettings;
    
    private ProductImportHelper _helper;
    private CancellationTokenSource _cancellationTokenSource;
    private ConcurrentQueue<string> _importedPages;
    private ConcurrentQueue<string> _errors;
    private ConcurrentQueue<string> _messages;
    private ConcurrentQueue<string> _deletedPages;
    private ConcurrentBag<ProductPage> _importedProductPages;
    
    
    [SetUp]
    public void SetUp()
    {
        _mockLogger = new Mock<IWebsiteLogger>();
        _mockProductReaderHelper = new Mock<IProductReaderHelper>();
        _mockProductSearchHelper = new Mock<IProductSearchHelper>();
        _mockPageCreatorHelper = new Mock<IProductPageCreatorHelper>();
        _mockContentRepository = new Mock<IContentRepository>();
        _mockDdsService = new Mock<IBaseDdsService<ProductCatalogConfig>>();
        _mockCacheService = new Mock<ICfCacheService>();
        _mockUrlResolver = new Mock<IUrlResolver>();
        _mockContentStoreModelCreator = new Mock<IContentStoreModelCreator>();
        _mockContentLanguageAccessor = new Mock<IContentLanguageAccessor>();
        _mockContentChangeManager = new Mock<IContentChangeManager>();
        _mockObjectInstanceCache = new Mock<IObjectInstanceCache>();
        _mockJsonSettingsOptions = new Mock<SystemTextJsonSettingsOptions>();
        _mockUserImpersonation = new Mock<IUserImpersonation>();
        _mockServiceLocator = new Mock<IServiceLocator>();
        _mockRAppService = new Mock<IRAppService>();
            
        _mockContentIndexer = new Mock<IContentIndexer>();
        _mockContentProviderManager = new Mock<IContentProviderManager>();
        _mockContentAssetHelper = new Mock<ContentAssetHelper>();
        _mockFindOptions = new Mock<IOptions<FindOptions>>();
        _mockFindCmsOptions = new Mock<IOptions<FindCmsOptions>>();
        _mockDataAccessOptions = new Mock<DataAccessOptions>();
        
        _mockFindOptions.Setup(x => x.Value).Returns(new FindOptions());
        _mockFindCmsOptions.Setup(x => x.Value).Returns(new FindCmsOptions());
        
        _eventedIndexingSettings = new EventedIndexingSettings(_mockFindOptions.Object, _mockFindCmsOptions.Object);
        
        _contentChangedEventStore = new ContentChangedEventStore(_eventedIndexingSettings, _mockDataAccessOptions.Object);
        
        _contentEventIndexer = new ContentEventIndexer(_mockContentIndexer.Object, _mockContentRepository.Object,
            _mockContentProviderManager.Object, _mockContentAssetHelper.Object, _contentChangedEventStore,
            _eventedIndexingSettings);

        _helper = new ProductImportHelper(
            _mockContentRepository.Object,
            _mockLogger.Object,
            _mockProductReaderHelper.Object,
            _mockProductSearchHelper.Object,
            _mockPageCreatorHelper.Object,
            _mockDdsService.Object,
            _contentEventIndexer,
            _mockCacheService.Object,
            _mockUrlResolver.Object,
            _mockContentChangeManager.Object,
            _mockContentStoreModelCreator.Object,
            _mockContentLanguageAccessor.Object,
            _mockObjectInstanceCache.Object,
            _mockJsonSettingsOptions.Object,
            _mockUserImpersonation.Object,
            _mockRAppService.Object);

        SetupTestCollections();
    }
    
    private void SetupTestCollections()
    {
        _cancellationTokenSource = new CancellationTokenSource();
        _importedPages = new ConcurrentQueue<string>();
        _errors = new ConcurrentQueue<string>();
        _messages = new ConcurrentQueue<string>();
        _deletedPages = new ConcurrentQueue<string>();
        _importedProductPages = new ConcurrentBag<ProductPage>();
    }

    #region ImportFromProductCatalog Tests

    [Test]
    public void ImportFromProductCatalog_WithNullDdsConfiguration_AddsErrorAndReturns()
    {
        // Arrange
        _mockDdsService.Setup(x => x.ListAll()).Returns([]);

        // Act
        _helper.ImportFromProductCatalog(_cancellationTokenSource, null, _importedPages, _errors, _messages,
            _deletedPages, _importedProductPages);

        // Assert
        Assert.IsTrue(_errors.TryDequeue(out var error));
        StringAssert.Contains("Settings page is not set", error);
        _mockLogger.Verify(x => 
                x.Error(It.IsAny<string>(), 
                    It.IsAny<string>(), 
                    It.IsAny<string>(), 
                    It.IsAny<int>()),
            Times.Once);
    }
    
    [Test]
    public void ImportFromProductCatalog_WithNullProductPagesContainer_AddsErrorAndReturns()
    {
        // Arrange
        var config = new ProductCatalogConfig { SiteSettingPageId = 123 };
        var settingsPage = new SiteSettingsPage { ProductPagesContainer = null };

        _mockDdsService.Setup(x => x.ListAll()).Returns([config]);
        _mockContentRepository.Setup(x => x.Get<SiteSettingsPage>(It.IsAny<ContentReference>()))
            .Returns(settingsPage);

        // Act
        _helper.ImportFromProductCatalog(_cancellationTokenSource, null, _importedPages, _errors, _messages, _deletedPages, _importedProductPages);

        // Assert
        Assert.IsTrue(_errors.TryDequeue(out var error));
        StringAssert.Contains("Portfolio page container is not set", error);
    }
    
    [Test]
    public void ImportFromProductCatalog_WithNullPortfolioTag_AddsErrorAndReturns()
    {
        // Arrange
        var config = new ProductCatalogConfig { SiteSettingPageId = 123 };
        var settingsPage = new SiteSettingsPage
        {
            ProductPagesContainer = new PageReference(456),
            PortfolioTag = null
        };

        _mockDdsService.Setup(x => x.ListAll()).Returns([config]);
        _mockContentRepository.Setup(x => x.Get<SiteSettingsPage>(It.IsAny<ContentReference>()))
            .Returns(settingsPage);

        // Act
        _helper.ImportFromProductCatalog(_cancellationTokenSource, null, _importedPages, _errors, _messages, _deletedPages, _importedProductPages);

        // Assert
        Assert.IsTrue(_errors.TryDequeue(out var error));
        StringAssert.Contains("Portfolio tag is not set", error);
    }
    
    [Test]
    public void ImportFromProductCatalog_WithEmptyProductStructure_AddsErrorAndReturns()
    {
        // Arrange
        var emptyResponse = new ProductStructureResponse { Products = [] };

        SetupValidConfiguration();
        
        _mockProductReaderHelper.Setup(x => x.ReadProductStructure())
            .ReturnsAsync(emptyResponse);

        // Act
        _helper.ImportFromProductCatalog(_cancellationTokenSource, null, _importedPages, _errors, _messages, _deletedPages, _importedProductPages);

        // Assert
        Assert.IsTrue(_errors.TryDequeue(out var error));
        StringAssert.Contains("Product Structure is empty", error);
    }

    [Test]
    public void ImportFromProductCatalog_WithValidSingleRootProduct_ProcessesSuccessfully()
    {
        // Arrange
        SetupValidConfiguration();
        SetupProductReader(SetupValidProductStructure());
        var productPages = SetupValidProductPages();
        SetupProductPageSearch(productPages);
        SetupPageCreator();

        foreach (var page in productPages)
        {
            _mockContentRepository.Setup(i => i.Get<IContent>(page.ParentLink))
                .Returns(It.IsAny<ProductPage>());
        }

        _mockCacheService.Setup(x => x.PurgeAsync(It.IsAny<ISet<string>>(), CachedContentType.Prefixes))
            .ReturnsAsync(It.IsAny<CfCachePurgeResult>());
        
        // Act
        _helper.ImportFromProductCatalog(_cancellationTokenSource, null, _importedPages, _errors, _messages, _deletedPages, _importedProductPages);

        // Assert
        _mockPageCreatorHelper.Verify(x => x.UpdateCanonicalLinks(It.IsAny<List<ProductPage>>()), Times.Once);
        _mockPageCreatorHelper.Verify(x => x.PostImportProcess(It.IsAny<List<Product>>(), It.IsAny<List<ProductPage>>()), Times.Once);
        _mockPageCreatorHelper.Verify(
            x => x.CreateOrUpdateProductPage(
                It.IsAny<Product>(), 
                It.IsAny<CancellationToken>(),
                It.IsAny<ProductPage>(), 
                It.IsAny<ContentReference>(), 
                It.IsAny<PageReference>(),
                It.IsAny<List<TagPage>>(), 
                It.IsAny<ConcurrentQueue<string>>(), 
                It.IsAny<ConcurrentQueue<string>>(),
                It.IsAny<Action<string>>(), 
                It.IsAny<ConcurrentQueue<string>>(),
                It.IsAny<ConcurrentBag<ProductPage>>(),
                It.IsAny<ConcurrentDictionary<string, bool>>()), Times.Exactly(50));
    }
    
    #endregion

    #region Data Setup Helpers

    private void SetupValidConfiguration()
    {
        var config = new ProductCatalogConfig { SiteSettingPageId = 123 };
        
        var siteSettingPage = new SiteSettingsPage
        {
            ProductPagesContainer = new PageReference(456),
            PortfolioTag = new PageReference(789)
        };
        
        _mockDdsService.Setup(x => x.ListAll()).Returns([config]);
        _mockContentRepository.Setup(x => x.Get<SiteSettingsPage>(It.IsAny<ContentReference>()))
            .Returns(siteSettingPage);
    }
    
    private Product CreateTestProduct(string code, string name)
    {
        return new Product
        {
            Code = code,
            Name = name,
            ModifiedTime = DateTime.UtcNow,
            ParentProducts = [],
            SubProducts = []
        };
    }
    
    private void SetupProductReader(ProductStructureResponse response)
    {
        _mockProductReaderHelper.Setup(x => x.ReadProductStructure())
            .ReturnsAsync(response);
    }

    private void SetupProductPageSearch(List<ProductPage> productPages)
    {
        _mockProductSearchHelper.Setup(x => x.GetAllProductPages(It.IsAny<ContentReference>()))
            .Returns(productPages);
    }

    private void SetupPageCreator()
    {
        _mockPageCreatorHelper.Setup(x => x.CreateOrUpdateProductPage(
                It.IsAny<Product>(), It.IsAny<CancellationToken>(), It.IsAny<ProductPage>(),
                It.IsAny<ContentReference>(), It.IsAny<PageReference>(), It.IsAny<List<TagPage>>(),
                It.IsAny<ConcurrentQueue<string>>(), It.IsAny<ConcurrentQueue<string>>(),
                It.IsAny<Action<string>>(), It.IsAny<ConcurrentQueue<string>>(),
                It.IsAny<ConcurrentBag<ProductPage>>(), It.IsAny<ConcurrentDictionary<string, bool>>()))
            .Returns(new ContentReference(999));
    }
    
    private ProductStructureResponse SetupValidProductStructure()
    {
        var response = new ProductStructureResponse();

        var products = new List<Product>();

        for (var i = 0; i < 5; i++)
        {
            var level1Product = CreateTestProduct($"PROD00{i + 1}", $"Product Level 1 - {i + 1}");
            
            for (var j = 0; j < 3; j++)
            {
                var level2Product = CreateTestProduct($"PROD0{i + 1}-{j + 1}", $"Product Level 2 - {i + 1}.{j + 1}");
                level2Product.ParentProducts.Add(level1Product);

                for (var k = 0; k < 2; k++)
                {
                    var level3Product = CreateTestProduct($"PROD0{i + 1}-{j + 1}-{k + 1}", $"Product Level 3 - {i + 1}.{j + 1}.{k + 1}");
                    level3Product.ParentProducts.Add(level2Product);
                    
                    _mockProductReaderHelper.Setup(x => x.ReadProductDetails(level3Product.Code))
                        .ReturnsAsync(new ProductDetailsResponse{Product = level3Product});
                    
                    level2Product.SubProducts.Add(level3Product);
                    
                    products.Add(level3Product);
                }

                _mockProductReaderHelper.Setup(x => x.ReadProductDetails(level2Product.Code))
                    .ReturnsAsync(new ProductDetailsResponse{Product = level2Product});
                
                level1Product.SubProducts.Add(level2Product);
                
                products.Add(level2Product);
            }
            
            _mockProductReaderHelper.Setup(x => x.ReadProductDetails(level1Product.Code))
                .ReturnsAsync(new ProductDetailsResponse{Product = level1Product});
            
            products.Add(level1Product);
        }
        
        response.Products = products;
        
        return response;
    }

    private List<ProductPage> SetupValidProductPages()
    {
        var response = new List<ProductPage>();
        
        var products = SetupValidProductStructure();
        
        for (var i = 0; i < 3; i++)
        {
            var mockProductPage = new Mock<ProductPage>();
            mockProductPage.Setup(i => i.ContentLink).Returns(new ContentReference(new Random().Next(1000, 2000)));
            mockProductPage.Setup(i => i.Code).Returns($"PROD00{i + 1}");
            mockProductPage.Setup(i => i.Name).Returns($"Product Level 1 - {i + 1}");
            mockProductPage.Setup(i => i.ParentLink).Returns(new PageReference(new Random().Next(1000, 2000)));
            response.Add(mockProductPage.Object);
        }
        
        return response;
    }
    
    #endregion
    
    [TearDown]
    public void TearDown()
    {
        _cancellationTokenSource.Dispose();
    }
}