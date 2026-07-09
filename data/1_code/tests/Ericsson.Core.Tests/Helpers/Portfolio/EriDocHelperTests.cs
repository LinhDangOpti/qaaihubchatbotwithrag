using System.Collections.Concurrent;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAbstraction.RuntimeModel;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using EriDoc = Ericsson.Core.Models.Pages.ProductPageComponents.EriDoc;

namespace Ericsson.Core.Tests.Helpers.Portfolio;

public class EriDocHelperTests
{
    private Mock<IHttpClientHelper<WebApi.ClientTypes.EriDoc>> _httpClientHelperMock;
    private Mock<IWebsiteLogger> _loggerMock;
    private Mock<IContentRepository> _contentRepositoryMock;
    private Mock<IBlobFactory> _blobFactoryMock;
    private Mock<IContentTypeBaseResolver> _contentTypeBaseResolverMock;
    private Mock<ContentTypeModelRepository> _contentTypeModelRepositoryMock;
    private ContentMediaResolver _contentMediaResolver;
    private Mock<IContentTypeRepository> _contentTypeRepositoryMock;
    private EridocConfiguration _eridocConfiguration;
    private Mock<ICfCacheService> _cfCacheServiceMock;
    private IConfiguration _configuration;

    private EriDocHelper _eriDocHelper;
    [SetUp]
    public void Setup()
    {
        _httpClientHelperMock = new Mock<IHttpClientHelper<WebApi.ClientTypes.EriDoc>>();
        _loggerMock = new Mock<IWebsiteLogger>();
        _contentRepositoryMock = new Mock<IContentRepository>();
        _contentTypeBaseResolverMock = new Mock<IContentTypeBaseResolver>();
        _contentTypeModelRepositoryMock = new Mock<ContentTypeModelRepository>();
        _contentTypeRepositoryMock = new Mock<IContentTypeRepository>();
        _blobFactoryMock = new Mock<IBlobFactory>();
        _cfCacheServiceMock = new Mock<ICfCacheService>();

        SetupEridocConfiguration();
        
        _contentMediaResolver = new ContentMediaResolver(
            _contentTypeRepositoryMock.Object,
            _contentTypeModelRepositoryMock.Object,
            _contentTypeBaseResolverMock.Object);
        
        _eriDocHelper = new EriDocHelper(
            _httpClientHelperMock.Object,
            _loggerMock.Object,
            _contentRepositoryMock.Object,
            _blobFactoryMock.Object,
            _contentMediaResolver,
            _contentTypeRepositoryMock.Object,
            _eridocConfiguration,
            _cfCacheServiceMock.Object);
    }

    #region Tests

    [Test]
    public void GetAndUpdateDocument_WithEmptyObjectId_SetsFileToNull()
    {
        // Arrange
        var page = new ProductPage();
        var eriDoc = new EriDoc { ObjectId = "" };
        var errors = new ConcurrentQueue<string>();
    
        // Act
        var result = _eriDocHelper.GetAndUpdateDocument(page, eriDoc, errors);
    
        // Assert
        Assert.Null(result.File);
    }
    
    [Test]
    public void GetAndUpdateDocument_WithNullObjectId_SetsFileToNull()
    {
        var page = new ProductPage();
        var eriDoc = new EriDoc { ObjectId = null };
        var errors = new ConcurrentQueue<string>();
    
        var result = _eriDocHelper.GetAndUpdateDocument(page, eriDoc, errors);
    
        Assert.Null(result.File);
    }
    
    [Test]
    public void GetAndUpdateDocument_WhenGetDocumentDetailsThrowsException_ReturnsHandledException()
    {
        var page = new ProductPage { Code = "TestCode" };
        var eriDoc = new EriDoc { ObjectId = "validId" };
        var errors = new ConcurrentQueue<string>();
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ThrowsAsync(new Exception("API Error"));
    
        var result = _eriDocHelper.GetAndUpdateDocument(page, eriDoc, errors);
    
        Assert.IsNotEmpty(errors);
    }
    
    [Test]
    public void GetAndUpdateDocument_WhenDocumentDetailsIsNull_ReturnsOriginalEriDoc()
    {
        var page = new ProductPage();
        var eriDoc = new EriDoc { ObjectId = "validId" };
        var errors = new ConcurrentQueue<string>();
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync((EriDocDocumentDetailsResponse)null);
    
        var result = _eriDocHelper.GetAndUpdateDocument(page, eriDoc, errors);
    
        Assert.AreEqual(eriDoc, result);
    }
    
    [Test]
    public void GetAndUpdateDocument_WhenDocumentIsNotAllowedToPublishAndFileExists_RemovesFile()
    {
        var productPageMock = new Mock<ProductPage>();
        productPageMock.Setup(t => t.PageName).Returns("TestPage");
        productPageMock.Setup(t => t.Documents).Returns(new List<EriDoc> { new() { ObjectId = "132456879", Revision = "A" } });
        productPageMock.Setup(t => t.ContentLink).Returns(new ContentReference(123456789));
        
        var eriDoc = new EriDoc { ObjectId = "132456879", File = new ContentReference(1) };
        var errors = new ConcurrentQueue<string>();

        var documentDetails = SetupValidDocumentDetailsResponse();
        
        SetupEridocFolder([productPageMock.Object]);
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync(documentDetails);
    
        var result = _eriDocHelper.GetAndUpdateDocument(productPageMock.Object, eriDoc, errors);
    
        Assert.Null(result.File);
        Assert.AreEqual(0, result.Size);
    }
    
    [Test]
    public void GetAndUpdateDocument_WhenRevisionMatches_UpdatesModifyDateOnly()
    {
        var productPageMock = new Mock<ProductPage>();
        productPageMock.Setup(t => t.PageName).Returns("TestPage");
        productPageMock.Setup(t => t.Documents).Returns(new List<EriDoc> { new() { ObjectId = "132456879", Revision = "A", ModifyDate = DateTime.Now.AddDays(-10) } });
        productPageMock.Setup(t => t.ContentLink).Returns(new ContentReference(123456789));
        
        var eriDoc = new EriDoc { ObjectId = "132456879" };
        var errors = new ConcurrentQueue<string>();
        var modifyDate = DateTime.Now;
        var documentDetails = new EriDocDocumentDetailsResponse 
        { 
            Properties = new EriDocDocumentProperties 
            { 
                Revision = "A",
                ModifyDate = modifyDate,
                ExternalConfidentialityLabel = "Public",
                ConfidentialityClass = "Open",
                ObjectId = "132456879"
            }
        };
        
        var existingFile = new MediaData
        {
            Name = "132456879.pdf",
            ContentLink = new ContentReference(2)
        };
        
        SetupEridocFolder([productPageMock.Object]);
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync(documentDetails);
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync(documentDetails);

        _contentRepositoryMock
            .Setup(x => x.GetChildren<MediaData>(It.IsAny<ContentReference>()))
            .Returns([existingFile]);
        
        var result = _eriDocHelper.GetAndUpdateDocument(productPageMock.Object, eriDoc, errors);
    
        Assert.AreEqual(modifyDate, result.ModifyDate);
    }
    
    [Test]
    public void CleanUpProductAssetFolder_WhenAssetFolderDoesNotExist_DoesNothing()
    {
        var page = new ProductPage();
        
        _contentRepositoryMock
            .Setup(x => x.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder))
            .Returns(new List<ContentFolder>());
    
        _eriDocHelper.CleanUpProductAssetFolder(page);
    
        _contentRepositoryMock.Verify(x => x.Delete(It.IsAny<ContentReference>(), It.IsAny<bool>(), It.IsAny<AccessLevel>()), Times.Never);
    }
    
    [Test]
    public void HasAnyDocumentChanged_WhenBothHaveNoDocuments_ReturnsFalse()
    {
        var productPageFromDb = new ProductPage { Documents = null };
        var product = new Product { Documents = null };
    
        var result = _eriDocHelper.HasAnyDocumentChanged(productPageFromDb, product);
    
        Assert.False(result);
    }
    
    [Test]
    public void HasAnyDocumentChanged_WhenDbHasNoDocumentsButApiHas_ReturnsTrue()
    {
        var productPageFromDb = new ProductPage { Documents = null };
        var product = new Product { Documents = new List<Ericsson.Core.Schedulers.ProductCatalog.Models.Service.EriDoc> { new() { ObjectId = "1" } } };
    
        var result = _eriDocHelper.HasAnyDocumentChanged(productPageFromDb, product);
    
        Assert.True(result);
    }
    
    [Test]
    public void HasAnyDocumentChanged_WhenDifferentDocumentCounts_ReturnsTrue()
    {
        var productPageFromDb = new ProductPage { Documents = new List<EriDoc> { new EriDoc { ObjectId = "1" } } };
        var product = new Product { Documents = new List<Ericsson.Core.Schedulers.ProductCatalog.Models.Service.EriDoc> { new () { ObjectId = "1" }, new () { ObjectId = "2" } } };
    
        var result = _eriDocHelper.HasAnyDocumentChanged(productPageFromDb, product);
    
        Assert.True(result);
    }
    
    [Test]
    public void HasAnyDocumentChanged_WhenDocumentDeletedFromApi_ReturnsTrue()
    {
        var productPageFromDb = new ProductPage { Documents = new List<EriDoc> { new EriDoc { ObjectId = "1" }, new EriDoc { ObjectId = "2" } } };
        var product = new Product { Documents = new List<Ericsson.Core.Schedulers.ProductCatalog.Models.Service.EriDoc> { new () { ObjectId = "1" } } };
    
        var result = _eriDocHelper.HasAnyDocumentChanged(productPageFromDb, product);
    
        Assert.True(result);
    }
    
    [Test]
    public void HasAnyDocumentChanged_WhenNewDocumentAddedInApi_ReturnsTrue()
    {
        var productPageFromDb = new ProductPage { Documents = new List<EriDoc> { new EriDoc { ObjectId = "1" } } };
        var product = new Product { Documents = new List<Ericsson.Core.Schedulers.ProductCatalog.Models.Service.EriDoc> { new () { ObjectId = "1" }, new () { ObjectId = "2" } } };
    
        var result = _eriDocHelper.HasAnyDocumentChanged(productPageFromDb, product);
    
        Assert.True(result);
    }
    
    [Test]
    public void GetStorageFolder_WhenEriDocFolderDoesNotExist_ReturnsNull()
    {
        var folderName = "TestFolder";
        
        _contentRepositoryMock
            .Setup(x => x.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder))
            .Returns(new List<ContentFolder>());
    
        var result = _eriDocHelper.GetStorageFolder(folderName);
    
        Assert.Null(result);
    }
    
    [Test]
    public void GetStorageFolder_WhenChildFolderDoesNotExist_ReturnsNull()
    {
        var folderName = "TestFolder";
        var eriDocFolder = new ContentFolder { Name = "EriDoc", ContentLink = new ContentReference(1) };
        
        _contentRepositoryMock
            .Setup(x => x.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder))
            .Returns(new List<ContentFolder> { eriDocFolder });
        _contentRepositoryMock
            .Setup(x => x.GetChildren<ContentFolder>(eriDocFolder.ContentLink))
            .Returns(new List<ContentFolder>());
    
        var result = _eriDocHelper.GetStorageFolder(folderName);
    
        Assert.Null(result);
    }
    
    [Test]
    public async Task FetchDocument_WhenGetDocumentDetailsThrowsException_ReturnsErrorTuple()
    {
        var documentNo = "DOC123";
        var downloadHistory = new EridocDownloadHistory();
        var savedFolder = new ContentReference(1);
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ThrowsAsync(new Exception("API Error"));
    
        var result = await _eriDocHelper.FetchDocument(documentNo, downloadHistory, savedFolder);
    
        Assert.Null(result.Item1);
        Assert.AreEqual("API Error", result.Item2);
        Assert.False(result.Item3);
    }
    
    [Test]
    public async Task FetchDocument_WhenDocumentDetailsIsNull_ReturnsErrorTuple()
    {
        var documentNo = "DOC123";
        var downloadHistory = new EridocDownloadHistory();
        var savedFolder = new ContentReference(1);
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync((EriDocDocumentDetailsResponse)null);
    
        var result = await _eriDocHelper.FetchDocument(documentNo, downloadHistory, savedFolder);
    
        Assert.Null(result.Item1);
        Assert.AreEqual("Unable to get document details by document number", result.Item2);
        Assert.False(result.Item3);
    }
    
    [Test]
    public async Task FetchDocument_WhenRevisionMatchesAndFileExists_ReturnsSuccessWithoutDownloading()
    {
        var documentNo = "DOC123";
        var downloadHistory = new EridocDownloadHistory { Revision = "v1", FileName = "test.pdf" };
        var savedFolder = new ContentReference(1);
        var documentDetails = new EriDocDocumentDetailsResponse 
        { 
            Properties = new EriDocDocumentProperties { Revision = "v1" }
        };
        var existingFile = new MediaData
        {
            Name = "test.pdf",
            ContentLink = new ContentReference(2)
        };
        
        _httpClientHelperMock
            .Setup(x => x.Get<EriDocDocumentDetailsResponse>(It.IsAny<ApiConfiguration>()))
            .ReturnsAsync(documentDetails);
        
        _contentRepositoryMock
            .Setup(x => x.GetChildren<MediaData>(savedFolder))
            .Returns(new List<MediaData> { existingFile });
    
        var result = await _eriDocHelper.FetchDocument(documentNo, downloadHistory, savedFolder);
    
        Assert.Null(result.Item1);
        Assert.AreEqual("documents already have latest version", result.Item2);
        Assert.True(result.Item3);
    }
    
    [Test]
    public void GetApiConfiguration_WithEriDocDocumentDetailApi_ReturnsCorrectConfiguration()
    {
        var serviceType = ApiServices.EriDocDocumentDetailApi;
        
        var result = _eriDocHelper.GetApiConfiguration(serviceType);
    
        Assert.NotNull(result);
        Assert.AreEqual(Global.TokenCacheKeys.Eridoc, result.TokenCacheKey);
        Assert.AreEqual(_eridocConfiguration.DocumentDetails, result.BaseAddress);
    }
    
    [Test]
    public void GetApiConfiguration_WithInvalidServiceType_ReturnsEmptyBaseAddress()
    {
        var serviceType = (ApiServices)999;
        
        var result = _eriDocHelper.GetApiConfiguration(serviceType);
    
        Assert.NotNull(result);
        Assert.AreEqual(string.Empty, result.BaseAddress);
    }

    #endregion

    #region Prepare

    private void SetupEridocFolder(List<ProductPage>? productPages)
    {
        var eridocFolder = new ContentFolder { Name = "EriDoc", ContentLink = new ContentReference(1) };
        
        var otherFolder = new ContentFolder { Name = "OtherFolder", ContentLink = new ContentReference(2) };
        
        var globalChildFolder = new List<ContentFolder> { eridocFolder, otherFolder };

        _contentRepositoryMock
            .Setup(x => x.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder))
            .Returns(globalChildFolder);

        if (productPages == null || !productPages.Any()) return;
        {
            var eridocChildFolders = new List<ContentFolder>();
            
            foreach (var productPage in productPages)
            {
                var item = new ContentFolder
                {
                    ContentLink = new ContentReference(new Random().Next(1, 1000)),
                    Name = productPage.ContentLink.ID.ToString()
                };

                eridocChildFolders.Add(item);
            }
            
            _contentRepositoryMock
                .Setup(x => x.GetChildren<ContentFolder>(eridocFolder.ContentLink))
                .Returns(eridocChildFolders);
        }
    }
    
    private EriDocDocumentDetailsResponse SetupValidDocumentDetailsResponse()
    {
        return new EriDocDocumentDetailsResponse
        {
            Properties = new EriDocDocumentProperties
            {
                Title = "Sample Document",
                Revision = "A",
                ApprovedDate = DateTime.Now,
                ConfidentialityClass = "Public",
                ContentSize = 1024,
                DocumentNo = "DOC123",
                ExternalConfidentialityLabel = "Public",
                ModifyDate = DateTime.Now,
                ObjectId = "123456789",
                PreparedDate = DateTime.Now
            }
        };
    }
    
    private void SetupEridocConfiguration()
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

        _eridocConfiguration = new EridocConfiguration(_configuration);
    }

    #endregion
}