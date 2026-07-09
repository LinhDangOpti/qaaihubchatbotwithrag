#nullable disable

using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Blobs;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Tools.PortfolioFaker.Models.API;
using Ericsson.Tools.PortfolioFaker.Models.Blocks;
using Ericsson.Tools.PortfolioFaker.Models.Pages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Tools.PortfolioFaker.WebAPI;

[Route("api/eridoc-faker/")]
public class EridocFakerApiController : ControllerBase
{
    private readonly IContentRepository _contentRepository;
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IBlobFactory _blobFactory;

    private readonly IWebsiteCache _websiteCache;
    
    private ContentType _eridocBlockFakerContentType;
    private List<ContentReference> _allEridocBlockFakerUsageReferences;
    private ContentFolder _eridocFakerRootFolder;
    
    private static string IsoDateFormat => "yyyy-MM-ddTHH:mm:ssZ";
    
    private static string DefaultRootDocumentFolderName => "Eridoc Faker";
    
    private static string DefaultDocumentFileNameFaker => "eridoc-faker-document.pdf";
    private static string DefaultDocumentFormat => "pdf";
    
    public EridocFakerApiController(
        IContentRepository contentRepository, 
        IContentModelUsage contentModelUsage, 
        IContentTypeRepository contentTypeRepository,
        ICachingProviderFactory cachingProviderFactory, 
        IBlobFactory blobFactory)
    {
        _websiteCache = cachingProviderFactory.Create();
        
        _contentRepository = contentRepository;
        _contentModelUsage = contentModelUsage;
        _contentTypeRepository = contentTypeRepository;
        _blobFactory = blobFactory;

        _eridocBlockFakerContentType = _contentTypeRepository.Load<EridocBlockFaker>();
        
        _allEridocBlockFakerUsageReferences = _contentModelUsage.ListContentOfContentType(_eridocBlockFakerContentType)
            .Select(i => i.ContentLink)
            .Distinct()
            .ToList();

        _eridocFakerRootFolder = GetEridocBlockFakerRootFolder();
    }

    [HttpGet]
    [Route("document-details/{objectId}")]
    public IActionResult DocumentDetails(string objectId)
    {
        if (objectId == null)
        {
            return BadRequest("Document ID is required");
        }

        var cacheKey = $"EridocFakerApiController_DocumentDetails_{objectId}";

        if (_websiteCache.TryGet(cacheKey, out EridocDocumentDetailFakerApiModel result))
        {
            return Ok(result);
        }
        
        var eridocBlockFaker = GetEridocBlockFakerByObjectId(objectId);

        if (eridocBlockFaker == null)
        {
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
            return Ok(result);
        }

        result = ConvertEridocBlockFakerToApiModel(eridocBlockFaker);
        
        _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
        
        return Ok(result);
    }

    [HttpGet]
    [Route("download-document/{objectId}")]
    public IActionResult DownloadDocument(string objectId)
    {
        if (objectId == null)
        {
            return BadRequest("Document ID is required");
        }
        
        var eridocBlockFaker = GetEridocBlockFakerByObjectId(objectId);
        
        if (eridocBlockFaker == null)
        {
            return BadRequest($"Document is not existed {objectId}");
        }

        var eriDocDocument = GetEriDocDocument(eridocBlockFaker);
        
        return File(eriDocDocument.Item1.OpenRead(), eriDocDocument.Item2, eriDocDocument.Item3);
    }
    
    [HttpGet]
    [Route("document-details")]
    public IActionResult DocumentDetailsByDocumentNumber([FromQuery(Name = "number")]string documentNumber)
    {
        if (documentNumber == null)
        {
            return BadRequest("Document number is required");
        }

        var cacheKey = $"EridocFakerApiController_DocumentDetailsByDocumentNumber_{documentNumber}";

        if (_websiteCache.TryGet(cacheKey, out EridocDocumentDetailFakerApiModel result))
        {
            return Ok(result);
        }
        
        var eridocBlockFaker = GetEridocBlockFakerByDocumentNumber(documentNumber);

        if (eridocBlockFaker == null)
        {
            _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
            return Ok(result);
        }

        result = ConvertEridocBlockFakerToApiModel(eridocBlockFaker);
        
        _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
        
        return Ok(result);
    }
    
    [HttpGet]
    [Route("download-document")]
    public IActionResult DownloadDocumentByDocumentNumber([FromQuery(Name = "number")]string documentNumber)
    {
        if (documentNumber == null)
        {
            return BadRequest("Document number is required");
        }
        
        var eridocBlockFaker = GetEridocBlockFakerByDocumentNumber(documentNumber);
        
        if (eridocBlockFaker == null)
        {
            return BadRequest($"Document is not existed {documentNumber}");
        }

        var eriDocDocument = GetEriDocDocument(eridocBlockFaker);
        
        return File(eriDocDocument.Item1.OpenRead(), eriDocDocument.Item2, eriDocDocument.Item3);
    }
    
    private EridocBlockFaker GetEridocBlockFakerByObjectId(string objectId)
    {
        var allProductPageFakerContainsEridoc = _allEridocBlockFakerUsageReferences
            .Select(r => _contentRepository.Get<ProductPageFaker>(r));

        foreach (var productPageFaker in allProductPageFakerContainsEridoc)
        {
            var matchedEridocFaker = productPageFaker.Eridocs.FirstOrDefault(i =>
                i.ObjectId.Equals(objectId, StringComparison.OrdinalIgnoreCase));
            
            if(matchedEridocFaker != null)
                return matchedEridocFaker;
        }
        
        return null;
    }

    private EridocBlockFaker GetEridocBlockFakerByDocumentNumber(string documentNumber)
    {
        var allProductPageFakerContainsEridoc = _allEridocBlockFakerUsageReferences
            .Select(r => _contentRepository.Get<ProductPageFaker>(r));

        foreach (var productPageFaker in allProductPageFakerContainsEridoc)
        {
            var matchedEridocFaker = productPageFaker.Eridocs.FirstOrDefault(i =>
                i.DocumentNumber.Equals(documentNumber, StringComparison.OrdinalIgnoreCase));
            
            if(matchedEridocFaker != null)
                return matchedEridocFaker;
        }
        
        return null;
    }

    private ContentFolder GetEridocBlockFakerRootFolder()
    {
        var allGlobalAssetFolders = _contentRepository.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder);

        var eriDocAssetFolder = allGlobalAssetFolders.FirstOrDefault(c => c.Name.Equals(DefaultRootDocumentFolderName, StringComparison.OrdinalIgnoreCase));

        return eriDocAssetFolder;
    }
    
    private EridocDocumentDetailFakerApiModel ConvertEridocBlockFakerToApiModel(EridocBlockFaker eridocBlockFaker)
    {
        var result = new EridocDocumentDetailFakerApiModel();
        
        if (eridocBlockFaker == null)
            return result;

        result.Properties.ModifyDate = result.Properties.ApprovedDate = result.Properties.PreparedDate =
            DateTime.Now.ToUniversalTime().ToString(IsoDateFormat);
        result.Properties.ObjectId = eridocBlockFaker.ObjectId;
        result.Properties.Title = eridocBlockFaker.Title;
        // result.Properties.ConfidentialityClass = "Public";
        // result.Properties.ExternalConfidentialityLabel = "Public";
        result.Properties.Revision = eridocBlockFaker.Revision;
        result.Properties.ContentSize = eridocBlockFaker.Size;
        result.Properties.DocumentNo = eridocBlockFaker.DocumentNumber;

        return result;
    }
    
    private Tuple<Blob, string, string> GetEriDocDocument(EridocBlockFaker currentBlock)
    {
        if (currentBlock == null)
            return null;
        
        var fileName = $"{currentBlock.ObjectId}.{DefaultDocumentFormat}";
        
        var allMedia = _contentRepository.GetChildren<MediaData>(_eridocFakerRootFolder.ContentLink).ToList();
        
        var media = allMedia.FirstOrDefault(m => m.Name.Equals(fileName, StringComparison.InvariantCultureIgnoreCase));

        // If not found, return the default document
        media ??= allMedia.FirstOrDefault(m => m.Name.Equals(DefaultDocumentFileNameFaker, StringComparison.InvariantCultureIgnoreCase));

        var blob = _blobFactory.GetBlob(media.BinaryData.ID);
        
        return new Tuple<Blob, string, string>(blob, media.MimeType, fileName);
    }
}