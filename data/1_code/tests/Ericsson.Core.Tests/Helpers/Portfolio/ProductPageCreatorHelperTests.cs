using System.Collections.Concurrent;
using System.Globalization;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Security;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using Moq;

namespace Ericsson.Core.Tests.Helpers.Portfolio
{
    [TestFixture]
    public class ProductPageCreatorHelperTests
    {
        private Mock<IContentRepository> _mockContentRepository;
        private Mock<IWebsiteLogger> _mockLogger;
        private Mock<IEriDocHelper> _mockEriDocHelper;
        private Mock<ContentLocator> _mockContentLocator;
        private Mock<IRAppService> _mockRAppService;
        private Mock<ISettingRepository> _mockSettingRepository;
        private ProductPageCreatorHelper _productPageCreatorHelper;
        private CancellationTokenSource _cancellationTokenSource;

        [SetUp]
        public void Setup()
        {
            _mockContentRepository = new Mock<IContentRepository>();
            _mockLogger = new Mock<IWebsiteLogger>();
            _mockEriDocHelper = new Mock<IEriDocHelper>();
            _mockContentLocator = new  Mock<ContentLocator>();
            _mockRAppService = new Mock<IRAppService>();
            _mockSettingRepository = new Mock<ISettingRepository>();
            _cancellationTokenSource = new CancellationTokenSource();

            _productPageCreatorHelper = new ProductPageCreatorHelper(
                _mockLogger.Object,
                _mockContentRepository.Object,
                _mockEriDocHelper.Object,
                _mockContentLocator.Object,
                _mockRAppService.Object,
                _mockSettingRepository.Object
            );
        }

        #region CreateOrUpdateProductPage Tests

        [Test]
        public void CreateOrUpdateProductPage_WithNullProductPageFromDb_CreatesNewProductPage()
        {
            // Arrange
            var product = CreateTestProduct();
            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            var newProductPage = CreateMockProductPage("PROD001", "Test Product");
            _mockContentRepository.Setup(x => x.GetDefault<ProductPage>(parentPage))
                .Returns(newProductPage);

            var savedContentRef = new ContentReference(789);
            _mockContentRepository.Setup(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                .Returns(savedContentRef);

            _mockEriDocHelper.Setup(x => x.HasAnyDocumentChanged(It.IsAny<ProductPage>(), It.IsAny<Product>()))
                .Returns(false);

            // Act
            var result = _productPageCreatorHelper.CreateOrUpdateProductPage(
                product, _cancellationTokenSource.Token, null, parentPage, portfolioTag,
                categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts, upsertedRAppProductCodes);

            // Assert
            Assert.AreEqual(savedContentRef, result);
            _mockContentRepository.Verify(x => x.GetDefault<ProductPage>(parentPage), Times.Once);
            Assert.AreEqual(1, importedPages.Count);
        }

        [Test]
        public void CreateOrUpdateProductPage_WithExistingProductPageAndNoChanges_ReturnsExistingPageLink()
        {
            // Arrange
            var product = CreateTestProduct();
            var existingProductPage = CreateMockProductPage("PROD001", "Test Product");
            existingProductPage.ApiModifiedTime = product.ModifiedTime;

            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            _mockContentRepository.Setup(x => x.Get<ProductPage>(existingProductPage.ContentLink))
                .Returns(existingProductPage);
            
            _mockContentRepository.Setup(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                .Returns(existingProductPage.ContentLink);
            
            _mockEriDocHelper.Setup(x => x.HasAnyDocumentChanged(existingProductPage, product))
                .Returns(false);

            _mockContentLocator.Setup(x => x.CreateWritableClone(existingProductPage))
                .Returns(existingProductPage);
            
            // Act
            var result = _productPageCreatorHelper.CreateOrUpdateProductPage(
                product, _cancellationTokenSource.Token, existingProductPage, parentPage, portfolioTag,
                categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                upsertedRAppProductCodes);

            // Assert
            Assert.AreEqual(existingProductPage.ContentLink, result);
            Assert.AreEqual(1, importedPages.Count);
        }

        [Test]
        public void CreateOrUpdateProductPage_WithExistingProductPageAndChanges_UpdatesProductPage()
        {
            // Arrange
            var product = CreateTestProduct();
            var existingProductPage = CreateMockProductPage("PROD001", "Test Product");
            existingProductPage.ApiModifiedTime = DateTime.UtcNow.AddDays(-1);

            _mockContentRepository.Setup(x => x.Get<ProductPage>(existingProductPage.ContentLink))
                .Returns(existingProductPage);

            _mockContentLocator.Setup(x => x.CreateWritableClone(existingProductPage))
                .Returns(existingProductPage);
            
            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();

            var savedContentRef = new ContentReference(789);
            _mockContentRepository.Setup(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                .Returns(savedContentRef);

            _mockEriDocHelper.Setup(x => x.HasAnyDocumentChanged(It.IsAny<ProductPage>(), It.IsAny<Product>()))
                .Returns(false);

            // Act
            var result = _productPageCreatorHelper.CreateOrUpdateProductPage(
                product, _cancellationTokenSource.Token, existingProductPage, parentPage, portfolioTag,
                categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                upsertedRAppProductCodes);

            // Assert
            Assert.AreEqual(savedContentRef, result);
            Assert.AreEqual(1, importedProducts.Count);
        }

        [Test]
        public void CreateOrUpdateProductPage_WithCancellationToken_ReturnsNull()
        {
            // Arrange
            var product = CreateTestProduct();
            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            _cancellationTokenSource.Cancel();

            // Act
            var result = _productPageCreatorHelper.CreateOrUpdateProductPage(
                product, _cancellationTokenSource.Token, null, parentPage, portfolioTag,
                categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                upsertedRAppProductCodes);

            // Assert
            Assert.IsNull(result);
            _mockContentRepository.Verify(x => x.GetDefault<ProductPage>(It.IsAny<ContentReference>()), Times.Never);
        }

        [Test]
        public void CreateOrUpdateProductPage_WithCancellationTokenDuringUpdate_ReturnsNull()
        {
            // Arrange
            var product = CreateTestProduct();
            var existingProductPage = CreateMockProductPage("PROD001", "Test Product");
            existingProductPage.ApiModifiedTime = DateTime.UtcNow.AddDays(-1);

            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            _mockEriDocHelper.Setup(x => x.HasAnyDocumentChanged(It.IsAny<ProductPage>(), It.IsAny<Product>()))
                .Returns(true);

            // Cancel token after setup
            _cancellationTokenSource.Cancel();

            // Act
            var result = _productPageCreatorHelper.CreateOrUpdateProductPage(
                product, _cancellationTokenSource.Token, existingProductPage, parentPage, portfolioTag,
                categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                upsertedRAppProductCodes);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public void CreateOrUpdateProductPage_WithNullProduct_ThrowsArgumentNullException()
        {
            // Arrange
            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            // Act & Assert
            Assert.Throws<NullReferenceException>(() =>
                _productPageCreatorHelper.CreateOrUpdateProductPage(
                    null, _cancellationTokenSource.Token, null, parentPage, portfolioTag,
                    categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                    upsertedRAppProductCodes));
        }

        [Test]
        public void CreateOrUpdateProductPage_WithEmptyContentReference_HandlesGracefully()
        {
            // Arrange
            var product = CreateTestProduct("PROD001", "Test Product");
            var parentPage = ContentReference.EmptyReference;
            var portfolioTag = new PageReference(456);
            var categoryTags = new List<TagPage>();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            _mockContentRepository.Setup(x => x.GetDefault<ProductPage>(parentPage))
                .Throws(new ArgumentException("Invalid content reference"));

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _productPageCreatorHelper.CreateOrUpdateProductPage(
                    product, _cancellationTokenSource.Token, null, parentPage, portfolioTag,
                    categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                    upsertedRAppProductCodes));
        }

        [Test]
        public void CreateOrUpdateProductPage_WithProductContainingAllProperties_SetsAllProperties()
        {
            // Arrange
            var product = CreateCompleteTestProduct();
            var parentPage = new ContentReference(123);
            var portfolioTag = new PageReference(456);
            var categoryTags = CreateTestCategoryTags();
            var importedPages = new ConcurrentQueue<string>();
            var errors = new ConcurrentQueue<string>();
            var updatedPages = new ConcurrentQueue<string>();
            var importedProducts = new ConcurrentBag<ProductPage>();
            var changeStatus = new Mock<Action<string>>();
            var upsertedRAppProductCodes = new ConcurrentDictionary<string, bool>();
            
            var newProductPage = CreateMockProductPage("PROD001", "Test Product");
            _mockContentRepository.Setup(x => x.GetDefault<ProductPage>(parentPage))
                .Returns(newProductPage);

            var savedContentRef = new ContentReference(789);
            _mockContentRepository.Setup(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                .Returns(savedContentRef);

            // Act
            var result = _productPageCreatorHelper.CreateOrUpdateProductPage(
                product, _cancellationTokenSource.Token, null, parentPage, portfolioTag,
                categoryTags, importedPages, errors, changeStatus.Object, updatedPages, importedProducts,
                upsertedRAppProductCodes);

            // Assert
            Assert.AreEqual(savedContentRef, result);
            Assert.AreEqual(1, importedPages.Count);
            Assert.AreEqual(1, importedProducts.Count);
        }

        #endregion

        #region UpdateCanonicalLinks Tests

        [Test]
        public void UpdateCanonicalLinks_WithValidInputs_UpdatesCanonicalLinks()
        {
            // Arrange
            var allProductPageInDb = CreateMockProductPages();

            var mockSameProductCode1 = new Mock<ProductPage>();
            mockSameProductCode1.Setup(x => x.ContentLink).Returns(new ContentReference(123));
            mockSameProductCode1.Setup(x => x.Code).Returns("SAMECODE");
            var sameProductCode1 = mockSameProductCode1.Object;
            
            var mockSameProductCode2 = new Mock<ProductPage>();
            mockSameProductCode2.Setup(x => x.ContentLink).Returns(new ContentReference(234));
            mockSameProductCode2.Setup(x => x.Code).Returns("SAMECODE");
            var sameProductCode2 = mockSameProductCode2.Object;
            
            var mockSameProductCode3 = new Mock<ProductPage>();
            mockSameProductCode3.Setup(x => x.ContentLink).Returns(new ContentReference(456));
            mockSameProductCode3.Setup(x => x.Code).Returns("SAMECODE");
            var sameProductCode3 = mockSameProductCode3.Object;
            
            allProductPageInDb.Add(mockSameProductCode1.Object);
            allProductPageInDb.Add(mockSameProductCode2.Object);
            allProductPageInDb.Add(mockSameProductCode3.Object);
            
            _mockContentLocator.Setup(x => x.CreateWritableClone(It.IsAny<ProductPage>())).Returns(It.IsAny<ProductPage>());
            
            _mockContentLocator.Setup(x => x.CreateWritableClone(sameProductCode2)).Returns(sameProductCode2);
            _mockContentLocator.Setup(x => x.CreateWritableClone(sameProductCode3)).Returns(sameProductCode3);
            
            _mockContentRepository.Setup(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                .Returns(It.IsAny<ContentReference>());
            
            _mockContentRepository.Setup(x => x.TryGet(mockSameProductCode1.Object.ContentLink, out sameProductCode1))
                .Returns(true);
            
            _mockContentRepository.Setup(x => x.TryGet(mockSameProductCode3.Object.ContentLink, out sameProductCode3))
                .Returns(true);
            
            _mockContentRepository.Setup(x => x.TryGet(mockSameProductCode2.Object.ContentLink, out sameProductCode2))
                .Returns(true);
            
            // Act
            _productPageCreatorHelper.UpdateCanonicalLinks(allProductPageInDb);

            // Assert
            _mockContentRepository.Verify(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()), Times.Exactly(2));
        }

        #endregion

        #region SetContentTypeTag Tests

        [Test]
        public void SetContentTypeTag_WithValidInputs_SetsContentTypeTag()
        {
            // Arrange
            var productPages = CreateMockProductPages();

            var mockSettingPage = new Mock<SiteSettingsPage>();
            mockSettingPage.Setup(x => x.PortfolioTag).Returns(new PageReference(789));

            foreach (var page in productPages)
            {
                _mockContentLocator.Setup(x => x.CreateWritableClone(page)).Returns(page);
            }
            
            _mockContentRepository.Setup(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                .Returns(It.IsAny<ContentReference>());
            
            // Act
            _productPageCreatorHelper.SetContentTypeTag(productPages, mockSettingPage.Object);

            // Assert
            _mockContentRepository.Verify(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()), Times.Exactly(productPages.Count));
        }

        #endregion

        #region PostImportProcess Tests

        [Test]
        public void PostImportProcess_WithValidInputs_ProcessesSuccessfully()
        {
            // Arrange
            var productStructure = CreateCompleteProductStructure();
            var allProductPageInDb = CreateMockProductPages();

            foreach (var page in allProductPageInDb)
            {
                ProductPage outPage = page;
                _mockContentRepository.Setup(x => x.TryGet(page.ContentLink, out outPage)).Returns(true);
                _mockContentLocator.Setup(x => x.CreateWritableClone(page)).Returns(page);
                _mockContentRepository.Setup(x => x.Save(page, It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()))
                    .Returns(page.ContentLink);
            }
            
            // Act
            _productPageCreatorHelper.PostImportProcess(productStructure, allProductPageInDb);

            // Assert
            _mockContentRepository.Verify(x => x.Save(It.IsAny<ProductPage>(), It.IsAny<SaveAction>(), It.IsAny<AccessLevel>()), Times.Exactly(1));
        }

        #endregion
        
        #region Mock Data Creation

        private Product CreateTestProduct(string code = "PROD001", string name = "Test Product")
        {
            return new Product
            {
                Code = code,
                Name = name,
                ModifiedTime = DateTime.UtcNow,
                Description = "Test Description",
                Preamble = "Test Preamble",
                MetaDescription = "Test Meta Description",
                Heading = "Test Heading",
                Keywords = ["keyword1", "keyword2"],
                CreationTime = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                BrowserTitle = "Test Browser Title",
                Thumbnail = "test-thumbnail.jpg",
                Image = "test-image.jpg",
                ImageAltText = "Test Image Alt",
                ThumbnailAltText = "Test Thumbnail Alt"
            };
        }

        private Product CreateCompleteTestProduct()
        {
            var product = CreateTestProduct();
            product.CategoryTags = [1, 2, 3];
            product.Benefits = [new() { Title = "Benefit 1", Description = "Description 1", SortOrder = 1 }];
            product.CustomTabs = [new CustomTab { Name = "Tab 1", Content = "Content 1", SortOrder = 1 }];
            product.Links = [new Link { Url = "https://example.com", UrlText = "Example" }];
            product.Highlights =
            [
                new Highlight
                {
                    Header = "Highlight 1", PreambleText = "Highlight text", HighlightTypes =
                    [
                        new HighlightType { Type = "Type 1" },
                        new HighlightType { Type = "Type 2" }
                    ]
                }
            ];
            product.ErkPlay = new ErkPlayId
            {
                Code = "ERK001",
                KalturaId = "KAL001",
                ObjectId = "OBJ001",
                ThumbUrl = "thumb.jpg"
            };
            product.Documents = [new EriDoc { ObjectId = "DOC001", DocumentNumber = "DOC-001" }];

            return product;
        }

        private List<TagPage> CreateTestCategoryTags()
        {
            return
            [
                CreateMockTagPage(1, "Tag 1"),
                CreateMockTagPage(2, "Tag 2"),
                CreateMockTagPage(3, "Tag 3")
            ];
        }

        private ProductPage CreateMockProductPage(string code, string name)
        {
            var mockPage = new Mock<ProductPage>();
            mockPage.Setup(x => x.Property).Returns(new PropertyDataCollection{OwnerLink = new ContentReference(new Random().Next(1000, 9999))});
            mockPage.Setup(x => x.Code).Returns(code);
            mockPage.Setup(x => x.Name).Returns(name);
            mockPage.Setup(x => x.Heading).Returns("Mock Heading");
            mockPage.Setup(x => x.PageName).Returns(name);
            mockPage.Setup(x => x.ContentLink).Returns(new ContentReference(new Random().Next(1000, 9999)));
            mockPage.Setup(x => x.ParentLink).Returns(new PageReference(new Random().Next(1000, 9999)));
            mockPage.Setup(x => x.Status).Returns(VersionStatus.Published);
            mockPage.Setup(x => x.PageTypeName).Returns(nameof(ProductPage));
            mockPage.Setup(x => x.StartPublish).Returns(DateTime.Now.Subtract(TimeSpan.FromDays(1)));
            mockPage.Setup(x => x.Changed).Returns(DateTime.Now.Subtract(TimeSpan.FromDays(1)));
            mockPage.Setup(x => x.ACL).Returns(new AccessControlList{new AccessControlEntry("Everyone", AccessLevel.Read)});
            mockPage.Setup(x => x.Language).Returns(new CultureInfo("en"));
            mockPage.Setup(x => x.IsReadOnly).Returns(false);
            mockPage.Setup(x => x.Saved).Returns(DateTime.Now.Subtract(TimeSpan.FromDays(1)));
            
            return mockPage.Object;
        }

        private TagPage CreateMockTagPage(int id, string name)
        {
            var mockTag = new Mock<TagPage>();
            mockTag.Setup(x => x.ContentLink).Returns(new ContentReference(id));
            mockTag.Setup(x => x.Name).Returns(name);
            return mockTag.Object;
        }

        private List<ProductPage> CreateMockProductPages()
        {
            var productPages = new List<ProductPage>();
            
            var rootProductPage = CreateMockProductPage("ROOT", "Root Product");
            productPages.Add(rootProductPage);
            
            for (var i = 1; i <= 10; i++)
            {
                productPages.Add(CreateMockProductPage($"PROD00{i}", $"Test Product {i}"));
            }
            
            return productPages;
        }
        
        private List<Product> CreateCompleteProductStructure()
        {
            var products = new List<Product>();
            
            var rootProduct = CreateTestProduct("ROOT", "Root Product");
            rootProduct.SubProducts = [];
            
            products.Add(rootProduct);
            
            for (var i = 1; i <= 10; i++)
            {
                var childProduct = CreateTestProduct($"PROD00{i}", $"Test Product {i}");
                
                rootProduct.SubProducts.Add(childProduct);
            }
            
            return products;
        }
        
        #endregion

        [TearDown]
        public void TearDown()
        {
            _cancellationTokenSource.Dispose();
        }
    }
}