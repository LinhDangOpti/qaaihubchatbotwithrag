using System.Globalization;
using EPiServer;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using EPiServer.Web.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Moq;

namespace Ericsson.Core.Tests;

public class BaseTest
{
    protected ExtendedMetadata _extendedMetadata;
    protected MemoryLocalizationService _localizationService;
    
    protected Mock<IServiceProvider> _mockServiceProvider;
    protected Mock<LocalizationService> _mockLocalizationService;
    protected Mock<IContentLoader> _mockContentLoader;
    protected Mock<UrlResolver> _mockUrlResolver;
    protected Mock<IHttpContextAccessor> _mockHttpContextAccessor;
    protected Mock<IContentTypeRepository> _mockContentTypeRepository;
    
    protected readonly PageType _pageType = new();
    
    [SetUp]
    public void BaseSetUp()
    {
        InitializeMocks();
        InitializeLocalizationService();
        SetupServiceProvider();
        _extendedMetadata = CreateInstanceOfExtendedMetadata();
        Global.CmsUsers = ["CmsAdmins"];
    }
    
    private void InitializeMocks()
    {
        _localizationService = new MemoryLocalizationService();
        _mockLocalizationService = new Mock<LocalizationService>();
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockContentLoader = new Mock<IContentLoader>();
        _mockUrlResolver = new Mock<UrlResolver>();
        _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        _mockContentTypeRepository = new Mock<IContentTypeRepository>();
    }
    
    private void SetupServiceProvider()
    {
        _mockServiceProvider
            .Setup(x => x.GetService(typeof(LocalizationService)))
            .Returns(_localizationService);
        
        _mockServiceProvider
            .Setup(sp => sp.GetService(typeof(IContentLoader)))
            .Returns(_mockContentLoader.Object);
        
        _mockServiceProvider
            .Setup(sp => sp.GetService(typeof(UrlResolver)))
            .Returns(_mockUrlResolver.Object);
        
        _mockServiceProvider
            .Setup(x => x.GetService(typeof(IHttpContextAccessor)))
            .Returns(_mockHttpContextAccessor.Object);
        
        _mockServiceProvider
            .Setup(x => x.GetService(typeof(IContentTypeRepository)))
            .Returns(_mockContentTypeRepository.Object);
        
        ServiceLocator.SetServiceProvider(_mockServiceProvider.Object);
    }
    
    private ExtendedMetadata CreateInstanceOfExtendedMetadata()
    {
        // mock object to create an instance of ExtendedMetadata
        var provider = new Mock<IModelMetadataProvider>();
        var detailsProvider = new Mock<ICompositeMetadataDetailsProvider>();
        var details = new DefaultMetadataDetails(ModelMetadataIdentity.ForType(typeof(object)), ModelAttributes.GetAttributesForType(typeof(object)));

        var defaultModelMetadata = new DefaultModelMetadata(provider.Object, detailsProvider.Object, details);
        var validationAttributeAdapterProvider = new Mock<IValidationAttributeAdapterProvider>();

        var descriptors = new List<EditorDescriptor>();
        var modelAccessorCreators = new List<IModelAccessorCreator>();
        var editorDefinitionRepository = new Mock<IEditorDefinitionRepository>();
        
        var metadataHandlerRegistry = new MetadataHandlerRegistry(descriptors, modelAccessorCreators, editorDefinitionRepository.Object);
        var defaultProvider = new Mock<IModelMetadataProvider>();
        var extensibleMetadataProvider = new ExtensibleMetadataProvider(metadataHandlerRegistry, _localizationService, defaultProvider.Object, validationAttributeAdapterProvider.Object);
        
        var extendedMetadata = new ExtendedMetadata(defaultModelMetadata, validationAttributeAdapterProvider.Object, extensibleMetadataProvider);
        return extendedMetadata;
    }
    
    private void InitializeLocalizationService()
    {
        var usCultureInfo = new CultureInfo("en");
        
        Thread.CurrentThread.CurrentUICulture = usCultureInfo;
        Thread.CurrentThread.CurrentCulture = usCultureInfo;
       
        _localizationService.AddString(usCultureInfo, "/validations/required", "{0} is required");
    }
}