using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.DataModels;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using EriDoc = Ericsson.Core.Models.Pages.ProductPageComponents.EriDoc;

namespace Ericsson.Core.Schedulers.ProductCatalog.Helper
{
    public class EriDocHelper : IEriDocHelper
    {
        private readonly IHttpClientHelper<WebApi.ClientTypes.EriDoc> _httpClientHelper;
        private readonly IWebsiteLogger _logger;

        private const string RootEriDocAssetFolderName = "EriDoc";
        public const string TempFolderLocation = "TempFolder";

        private readonly IContentRepository _contentRepository;
        private readonly IBlobFactory _blobFactory;
        private readonly ContentMediaResolver _contentMediaResolver;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly EridocConfiguration _eridocConfiguration;
        private readonly ICfCacheService _cfCacheService;
        private const string DefaultDocumentExtension = ".pdf";

        public EriDocHelper(IHttpClientHelper<WebApi.ClientTypes.EriDoc> httpClientHelper, IWebsiteLogger logger,
            IContentRepository contentRepository,
            IBlobFactory blobFactory,
            ContentMediaResolver contentMediaResolver,
            IContentTypeRepository contentTypeRepository,
            EridocConfiguration eridocConfiguration,
            ICfCacheService cfCacheService)
        {
            _httpClientHelper = httpClientHelper;
            _logger = logger;
            _contentRepository = contentRepository;
            _blobFactory = blobFactory;
            _contentMediaResolver = contentMediaResolver;
            _contentTypeRepository = contentTypeRepository;
            _eridocConfiguration = eridocConfiguration;
            _cfCacheService = cfCacheService;
        }

        #region Implemented Members

        /// <summary>
        /// Perform getting and downloading document process
        /// </summary>
        /// <param name="eriDoc"></param>
        /// <param name="page"></param>
        /// <param name="errors"></param>
        public EriDoc GetAndUpdateDocument(ProductPage page, EriDoc eriDoc, ConcurrentQueue<string> errors)
        {
            if (string.IsNullOrEmpty(eriDoc.ObjectId))
            {
                eriDoc.File = null;
            }

            EriDocDocumentDetailsResponse detailedDocument = null;

            //get document details
            try
            {
                detailedDocument = GetDocumentDetailsByObjectId(eriDoc.ObjectId).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                eriDoc = HandleException(ex, page, eriDoc, errors);
            }

            //Do nothing when get document detail failed
            if (detailedDocument == null)
                return eriDoc;

            //Find existing document in blob
            FindAssetFile(page, eriDoc);

            //check and remove confidential document in blob
            if (!detailedDocument.IsAllowedToPublish() && !ContentReference.IsNullOrEmpty(eriDoc.File))
            {
                RemoveAssetFile(page, eriDoc);
                eriDoc.File = null;
                eriDoc.Size = 0;

                return eriDoc;
            }

            //if document is already in blob with no changes => do nothing
            if (detailedDocument.Properties.Revision.Equals(page.Documents?.FirstOrDefault(i => i.ObjectId == eriDoc.ObjectId)?.Revision, StringComparison.InvariantCultureIgnoreCase))
            {
                //update modify date
                eriDoc.ModifyDate = detailedDocument.Properties.ModifyDate;
                eriDoc.ApprovedDate = detailedDocument.Properties.ApprovedDate;
                eriDoc.PreparedDate = detailedDocument.Properties.PreparedDate;

                return eriDoc;
            }

            //download documents and save it into blob storage
            var fileName = $"{eriDoc.ObjectId}{DefaultDocumentExtension}";

            // Check temp folder if it exists or not
            var tempFolder = $"{AppDomain.CurrentDomain.BaseDirectory}\\{TempFolderLocation}";
            var tempFolderInfo = new DirectoryInfo(tempFolder);
            if (!tempFolderInfo.Exists)
                tempFolderInfo.Create();

            var fileInfo = new FileInfo($"{tempFolderInfo}\\{fileName}");

            //Download document from API
            try
            {
                fileInfo = DownloadDocumentByObjectId(eriDoc.ObjectId, fileInfo).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                eriDoc = HandleException(ex, page, eriDoc, errors);
            }

            if (fileInfo.Exists)
            {
                try
                {
                    // Create media folder to storage 
                    var productAssetFolder = CreateAndGetProductAssetFolder(page);

                    using var fileStream = fileInfo.OpenRead();
                    var fileUrl =
                        $"{detailedDocument.Properties.DocumentNo.StripSpecialCharacters().Replace(" ", "-")}{DefaultDocumentExtension}";

                    var assetFile = SaveAssetFile(fileStream, fileName, fileUrl, null, productAssetFolder);

                    //update EriDoc details
                    eriDoc.File = assetFile;
                    eriDoc.Size = detailedDocument.Properties.ContentSize;
                    eriDoc.Revision = detailedDocument.Properties.Revision;
                    eriDoc.ModifyDate = detailedDocument.Properties.ModifyDate;
                    eriDoc.ApprovedDate = detailedDocument.Properties.ApprovedDate;
                    eriDoc.PreparedDate = detailedDocument.Properties.PreparedDate;
                }
                finally
                {
                    //Remove temp file
                    File.Delete(fileInfo.FullName);
                }
            }

            return eriDoc;
        }

        /// <summary>
        /// Remove all unpublished or removed document that has been downloaded
        /// </summary>
        /// <param name="page"></param>
        public void CleanUpProductAssetFolder(ProductPage page)
        {
            //do no thing if no asset folder available
            if (!IsAssetFolderExist(page))
                return;

            var isDocumentDeleted = false;
            var productAssetFolder = CreateAndGetProductAssetFolder(page);

            var existingFiles = _contentRepository.GetChildren<MediaData>(productAssetFolder);

            //remove all files if no available documents
            if (page.Documents == null || !page.Documents.Any())
            {
                foreach (var file in existingFiles)
                {
                    _contentRepository.Delete(file.ContentLink, true, AccessLevel.NoAccess);
                }

                _contentRepository.Delete(productAssetFolder, true, AccessLevel.NoAccess);

                isDocumentDeleted = true;
            }
            else
            {
                //remove unpublished files
                var unpublishedFiles = new List<MediaData>();

                foreach (var file in existingFiles)
                {
                    if (page.Documents.All(i => i.ObjectId != Path.GetFileNameWithoutExtension(file.Name)))
                    {
                        unpublishedFiles.Add(file);
                    }
                }

                foreach (var item in unpublishedFiles)
                {
                    _contentRepository.Delete(item.ContentLink, true, AccessLevel.NoAccess);
                    isDocumentDeleted = true;
                }
            }

            //purge page content from Akamai
            if (isDocumentDeleted)
            {
                var friendlyUrl = page.GetFriendlyUrl(page.Language?.Name);

                if (!string.IsNullOrEmpty(friendlyUrl))
                {
                    Uri uri = new(friendlyUrl);
                    _cfCacheService.PurgeUrlsAsync(new HashSet<CfUri> { uri.ToCfUri() });
                }
            }
        }

        /// <summary>
        /// Check change in document from Eridoc
        /// </summary>
        /// <param name="productPageFromDb">product page comes from DB</param>
        /// <param name="product">Product info comes from API</param>
        /// <returns></returns>
        public bool HasAnyDocumentChanged(ProductPage productPageFromDb, Product product)
        {
            var isChanged = false;

            //No available document in both DB & API
            if ((product.Documents == null || !product.Documents.Any()) &&
                (productPageFromDb.Documents == null || !productPageFromDb.Documents.Any()))
                return false;

            if (productPageFromDb.Documents == null && product.Documents != null && product.Documents.Any())
                return true;

            //Different item between 2 collections
            if (productPageFromDb.Documents?.Count != product.Documents?.Count)
                return true;

            //find document that exists in DB, but not in API => document has been deleted in API
            if (productPageFromDb.Documents.Any(x => product.Documents.All(i => i.ObjectId != x.ObjectId)))
                return true;

            //find document that exists in API, but not in DB => newly document added
            if (product.Documents.Any(x => productPageFromDb.Documents.All(i => i.ObjectId != x.ObjectId)))
                return true;

            //find document that has different revision
            if (productPageFromDb.Documents.Any(x => product.Documents.All(i => i.ObjectId == x.ObjectId && i.Revision != x.Revision)))
                return true;

            //try to download each document, if get 401 exception, that means the document is confidential
            foreach (var document in productPageFromDb.Documents)
            {
                try
                {
                    //download documents and save it into blob storage
                    var fileName = $"{document.ObjectId}{DefaultDocumentExtension}";

                    // Check temp folder if it exists or not
                    var tempFolder = $"{AppDomain.CurrentDomain.BaseDirectory}\\{TempFolderLocation}";
                    var tempFolderInfo = new DirectoryInfo(tempFolder);
                    if (!tempFolderInfo.Exists)
                        tempFolderInfo.Create();

                    FileInfo fileInfo = new FileInfo($"{tempFolderInfo}\\{fileName}");

                    fileInfo = DownloadDocumentByObjectId(document.ObjectId, fileInfo).GetAwaiter().GetResult();

                    if (fileInfo.Exists)
                    {
                        fileInfo.Delete();
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("401"))
                    {
                        isChanged = true;
                        break;
                    }
                }
            }

            return isChanged;
        }

        /// <summary>
        /// Delete all exist document in product
        /// </summary>
        /// <param name="productPage"></param>
        public void DeleteAllDocuments(ProductPage productPage)
        {
            //if product has any document
            if (IsAssetFolderExist(productPage))
            {
                var productAssetFolder = CreateAndGetProductAssetFolder(productPage);

                var existingFiles = _contentRepository.GetChildren<MediaData>(productAssetFolder);

                //delete all exiting files
                foreach (var file in existingFiles)
                {
                    _contentRepository.Delete(file.ContentLink, true, AccessLevel.NoAccess);
                }

                //delete folder
                _contentRepository.Delete(productAssetFolder, true, AccessLevel.NoAccess);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="folderName"></param>
        /// <returns></returns>
        public ContentReference GetStorageFolder(string folderName)
        {
            var allGlobalAssetFolders = _contentRepository.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder);

            //create new folder named Eridoc
            var eriDocAssetFolder = allGlobalAssetFolders.FirstOrDefault(c => c.Name.Equals(RootEriDocAssetFolderName, StringComparison.InvariantCultureIgnoreCase));

            if (eriDocAssetFolder == null)
                return null;

            //create a new child folder under Eridoc named 
            var childFolders = _contentRepository.GetChildren<ContentFolder>(eriDocAssetFolder.ContentLink);

            var documentFolder = childFolders.FirstOrDefault(c => c.Name.Equals(folderName, StringComparison.InvariantCultureIgnoreCase));

            return documentFolder?.ContentLink;
        }

        /// <summary>
        /// Fetch Eridoc documents
        /// </summary>
        /// <param name="documentNo"></param>
        /// <param name="downloadHistory"></param>
        /// <param name="savedFolder"></param>
        /// <returns></returns>
        public async Task<Tuple<EriDoc, string, bool>> FetchDocument(string documentNo, EridocDownloadHistory downloadHistory, ContentReference savedFolder)
        {
            EriDoc eriDoc = null;
            EriDocDocumentDetailsResponse detailedDocument = null;
            var isSuccess = false;
            string errorMessage = null;

            //get document details
            try
            {
                detailedDocument = await GetDocumentDetailsByDocumentNumber(documentNo);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }

            //Do nothing when get document detail failed
            if (detailedDocument == null)
            {
                if (string.IsNullOrEmpty(errorMessage))
                    errorMessage = "Unable to get document details by document number";

                return new Tuple<EriDoc, string, bool>(null, errorMessage, false);
            }

            string fileName = "";

            if (downloadHistory != null)
            {
                var document = FindAssetFile(savedFolder, downloadHistory.FileName);

                //Do not download document if no revision changed and the file exists
                if (detailedDocument.Properties.Revision.Equals(downloadHistory.Revision,
                    StringComparison.OrdinalIgnoreCase) && document != null)
                {
                    return new Tuple<EriDoc, string, bool>(null, "documents already have latest version", true);
                }
                //download new revision of document so, we need to keep file name as it is
                else
                {
                    fileName = downloadHistory.FileName;
                }
            }

            //download documents and save it into blob storage
            if (string.IsNullOrEmpty(fileName))
                fileName = MakeUniqueFileName($"{detailedDocument.Properties.Title}{DefaultDocumentExtension}", savedFolder);

            fileName = fileName.StripSpecialCharacters();

            // Check temp folder if it exists or not
            var tempFolder = $"{AppDomain.CurrentDomain.BaseDirectory}\\{TempFolderLocation}";
            var tempFolderInfo = new DirectoryInfo(tempFolder);
            if (!tempFolderInfo.Exists)
                tempFolderInfo.Create();

            FileInfo fileInfo = new FileInfo($"{tempFolderInfo}\\{fileName}");

            
            //Download document from API
            try
            {
                var downloadedFileInfo = await DownloadDocumentByDocumentNumber(documentNo, fileInfo);

                if (downloadedFileInfo is { Exists: true })
                {
                    eriDoc = new EriDoc();

                    await using (var fileStream = fileInfo.OpenRead())
                    {
                        var fileUrl =
                            $"{detailedDocument.Properties.DocumentNo.StripSpecialCharacters().Replace(" ", "-").ToLower()}{DefaultDocumentExtension}";

                        var assetFile = SaveAssetFile(fileStream, fileName, fileUrl, detailedDocument, savedFolder);

                        //update EriDoc details
                        eriDoc.ObjectId = detailedDocument.Properties.ObjectId;
                        eriDoc.DocumentNumber = documentNo;
                        eriDoc.File = assetFile;
                        eriDoc.Size = fileInfo.Length;
                        eriDoc.Revision = detailedDocument.Properties.Revision;
                        eriDoc.Title = detailedDocument.Properties.Title;
                        eriDoc.ApprovedDate = detailedDocument.Properties.ApprovedDate;
                        eriDoc.PreparedDate = detailedDocument.Properties.PreparedDate;
                        eriDoc.FileName = fileName;
                    }

                    //Remove temp file
                    File.Delete(fileInfo.FullName);

                    isSuccess = true;
                }
                else
                {
                    errorMessage = $"unable to download Eridoc document by document number: {documentNo}";
                }
            }
            catch (Exception ex)
            {
                eriDoc = null;
                errorMessage = ex.Message;
                _logger.Error(ex, $"Unable to fetch Eridoc document {documentNo}");
            }
            finally
            {
                //Remove temp file before download to make sure the process is going well
                if (fileInfo.Exists)
                    File.Delete(fileInfo.FullName);
            }

            return new Tuple<EriDoc, string, bool>(eriDoc, errorMessage, isSuccess);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Create asset folder named EriDoc in media tree 
        /// </summary>
        /// <returns></returns>
        private ContentReference CreateAndGetProductAssetFolder(ProductPage page)
        {
            ContentReference currentAssetFolder;

            var allGlobalAssetFolders = _contentRepository.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder);

            //create new folder named Eridoc
            var eriDocAssetFolder = allGlobalAssetFolders.FirstOrDefault(c => c.Name.Equals(RootEriDocAssetFolderName, StringComparison.InvariantCultureIgnoreCase));

            if (eriDocAssetFolder == null)
            {
                eriDocAssetFolder = _contentRepository.GetDefault<ContentFolder>(ContentReference.GlobalBlockFolder);
                eriDocAssetFolder.Name = RootEriDocAssetFolderName;

                _contentRepository.Save(eriDocAssetFolder, SaveAction.Publish, AccessLevel.NoAccess);
            }

            //create a new child folder under Eridoc named 
            var productFolderList = _contentRepository.GetChildren<ContentFolder>(eriDocAssetFolder.ContentLink);

            var currentProductAssetFolder = productFolderList.FirstOrDefault(c => c.Name.Equals(page.ContentLink.ID.ToString(), StringComparison.InvariantCultureIgnoreCase));

            if (currentProductAssetFolder == null)
            {
                currentProductAssetFolder = _contentRepository.GetDefault<ContentFolder>(eriDocAssetFolder.ContentLink);
                currentProductAssetFolder.Name = page.ContentLink.ID.ToString();

                currentAssetFolder = _contentRepository.Save(currentProductAssetFolder, SaveAction.Publish, AccessLevel.NoAccess);
            }
            else
            {
                currentAssetFolder = currentProductAssetFolder.ContentLink;
            }

            return currentAssetFolder;
        }

        /// <summary>
        /// Check Eridoc asset folder is exist or not
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private bool IsAssetFolderExist(ProductPage page)
        {
            var allGlobalAssetFolders = _contentRepository.GetChildren<ContentFolder>(ContentReference.GlobalBlockFolder);

            //create new folder named Eridoc
            var eriDocAssetFolder = allGlobalAssetFolders.FirstOrDefault(c => c.Name.Equals(RootEriDocAssetFolderName, StringComparison.InvariantCultureIgnoreCase));

            if (eriDocAssetFolder == null)
                return false;

            var productFolderList = _contentRepository.GetChildren<ContentFolder>(eriDocAssetFolder.ContentLink);

            var currentProductAssetFolder = productFolderList.FirstOrDefault(c => c.Name.Equals(page.ContentLink.ID.ToString(), StringComparison.InvariantCultureIgnoreCase));

            if (currentProductAssetFolder == null)
                return false;

            return true;
        }

        /// <summary>
        /// Save pdf document in blob storage
        /// </summary>
        /// <param name="fileStream"></param>
        /// <param name="fileName"></param>
        /// <param name="documentDetails"></param>
        /// <param name="container"></param>
        /// <param name="fileUrl"></param>
        /// <returns></returns>
        private ContentReference SaveAssetFile(FileStream fileStream, string fileName, string fileUrl, EriDocDocumentDetailsResponse documentDetails, ContentReference container)
        {
            // Get extension of file
            var extension = Path.GetExtension(fileName);

            // Get a suitable MediaData type from extension
            var mediaType = _contentMediaResolver.GetFirstMatching(extension);
            var contentType = _contentTypeRepository.Load(mediaType);

            // Check if file already exists or not
            var children = _contentRepository.GetChildren<MediaData>(container).ToList();
            var existingPdfFile = children.FirstOrDefault(c => c.RouteSegment.Equals(fileUrl, StringComparison.InvariantCultureIgnoreCase));
         
            // If file does not exist, create new one
            if (existingPdfFile == null)
            {
                // Get a new empty file data
                existingPdfFile = _contentRepository.GetDefault<MediaData>(container, contentType.ID);
            }
            else
            {
                // If file exist, delete the old one on Azure storage
                _blobFactory.Delete(existingPdfFile.BinaryData.ID);

                // Get a writable object
                existingPdfFile = existingPdfFile.CreateWritableClone() as MediaData;
            }

            existingPdfFile.Name = fileName;
            existingPdfFile.RouteSegment = fileUrl;
            
            //populate published date, created date and modified date
            if (documentDetails != null)
            {
                existingPdfFile.StartPublish = documentDetails.Properties.ApprovedDate;
                existingPdfFile.Created = documentDetails.Properties.PreparedDate;
            }

            // Create a blob in the binary container
            var blob = _blobFactory.CreateBlob(existingPdfFile.BinaryDataContainer, extension);
            blob.Write(fileStream);

            // Assign blob to media
            existingPdfFile.BinaryData = blob;

            // Publish changes
            return _contentRepository.Save(existingPdfFile, SaveAction.Publish, AccessLevel.NoAccess);
        }

        /// <summary>
        /// Remove pdf document from blob storage
        /// </summary>
        /// <param name="eriDoc"></param>
        /// <param name="page"></param>
        private void RemoveAssetFile(ProductPage page, EriDoc eriDoc)
        {
            var productAssetFolder = CreateAndGetProductAssetFolder(page);

            var children = _contentRepository.GetChildren<MediaData>(productAssetFolder);

            var fileName = $"{eriDoc.ObjectId}{DefaultDocumentExtension}";

            var document = children.FirstOrDefault(c => c.Name.Equals(fileName, StringComparison.InvariantCultureIgnoreCase));

            if (document != null)
            {
                // If file exist, delete the old one on Azure storage
                _contentRepository.Delete(document.ContentLink, true, AccessLevel.NoAccess);
            }
        }

        /// <summary>
        /// Get pdf document from blob storage
        /// </summary>
        /// <param name="eriDoc"></param>
        /// <param name="page"></param>
        /// <returns></returns>
        private MediaData FindAssetFile(ProductPage page, EriDoc eriDoc)
        {
            var productAssetFolder = CreateAndGetProductAssetFolder(page);

            var children = _contentRepository.GetChildren<MediaData>(productAssetFolder);

            var fileName = $"{eriDoc.ObjectId}{DefaultDocumentExtension}";

            var document = children.FirstOrDefault(c => c.Name.Equals(fileName, StringComparison.InvariantCultureIgnoreCase));

            if (document != null)
            {
                eriDoc.File = document.ContentLink;
            }

            return document;
        }

        private MediaData FindAssetFile(ContentReference folder, string fileName)
        {
            var children = _contentRepository.GetChildren<MediaData>(folder);

            var document = children.FirstOrDefault(c => c.Name.Equals(fileName, StringComparison.InvariantCultureIgnoreCase));

            return document;
        }

        /// <summary>
        /// Get EriDoc document detail from API
        /// </summary>
        /// <param name="objectId"></param>
        /// <returns></returns>
        private async Task<EriDocDocumentDetailsResponse> GetDocumentDetailsByObjectId(string objectId)
        {
            ApiConfiguration apiConfig = GetApiConfiguration(ApiServices.EriDocDocumentDetailApi);

            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, HttpUtility.UrlEncode(objectId));

            var response = await _httpClientHelper.Get<EriDocDocumentDetailsResponse>(apiConfig);

            return response;
        }

        private async Task<EriDocDocumentDetailsResponse> GetDocumentDetailsByDocumentNumber(string documentNo)
        {
            ApiConfiguration apiConfig = GetApiConfiguration(ApiServices.EriDocDocumentDetailByDocNoApi);

            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, HttpUtility.UrlEncode(documentNo));

            var response = await _httpClientHelper.Get<EriDocDocumentDetailsResponse>(apiConfig);

            return response;
        }

        /// <summary>
        /// Download EriDoc document from API
        /// </summary>
        /// <param name="objectId"></param>
        /// <param name="fileInfo"></param>
        /// <returns></returns>
        private async Task<FileInfo> DownloadDocumentByObjectId(string objectId, FileInfo fileInfo)
        {
            ApiConfiguration apiConfig = GetApiConfiguration(ApiServices.EriDocDocumentDownloadApi);

            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, HttpUtility.UrlEncode(objectId));

            var response = await _httpClientHelper.Download(apiConfig, fileInfo);

            return response;
        }

        /// <summary>
        /// Download EriDoc document from API
        /// </summary>
        /// <param name="documentNo"></param>
        /// <param name="fileInfo"></param>
        /// <returns></returns>
        private async Task<FileInfo> DownloadDocumentByDocumentNumber(string documentNo, FileInfo fileInfo)
        {
            ApiConfiguration apiConfig = GetApiConfiguration(ApiServices.EridocDocumentDownloadByDocNoApi);

            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, HttpUtility.UrlEncode(documentNo));

            var response = await _httpClientHelper.Download(apiConfig, fileInfo);

            return response;
        }

        /// <summary>
        /// Prepare request to call API
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public ApiConfiguration GetApiConfiguration(ApiServices serviceType)
        {
            var config = new ApiConfiguration
            {
                TokenCacheKey = Global.TokenCacheKeys.Eridoc,
                ApiService = serviceType.ToString(),
                Username = _eridocConfiguration.Username,
                Password = _eridocConfiguration.Password,
                CloudFlareAccessClientId = _eridocConfiguration.CfAccessClientId,
                CloudFlareAccessClientSecret = _eridocConfiguration.CfAccessClientSecret
            };

            switch (serviceType)
            {
                case ApiServices.EriDocDocumentDetailApi:
                    config.BaseAddress = _eridocConfiguration.DocumentDetails;
                    break;
                case ApiServices.EriDocDocumentDownloadApi:
                    config.BaseAddress = _eridocConfiguration.DownloadDocument;
                    break;
                case ApiServices.EriDocDocumentDetailByDocNoApi:
                    config.BaseAddress = _eridocConfiguration.DocumentDetailsByDocumentNo;
                    break;
                case ApiServices.EridocDocumentDownloadByDocNoApi:
                    config.BaseAddress = _eridocConfiguration.DownloadDocumentByDocumentNo;
                    break;
                default:
                    config.BaseAddress = string.Empty;
                    break;
            }

            return config;
        }

        /// <summary>
        /// Handle exception while calling API
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="page"></param>
        /// <param name="eriDoc"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        private EriDoc HandleException(Exception ex, ProductPage page, EriDoc eriDoc, ConcurrentQueue<string> errors)
        {
            // if response code is 401 - Unauthorized, that means the document is confidential. It must be removed in website and blob
            if (ex.Message.Contains("401"))
            {
                if (IsAssetFolderExist(page))
                {
                    //delete existing document if document is confidential
                    FindAssetFile(page, eriDoc);
                    RemoveAssetFile(page, eriDoc);
                }

                var errorMessage = $"401 - Unauthorized exception: Can't get details of document id: {eriDoc.ObjectId} in product code: {page.Code}. Exception: {ex.Message}";
                _logger.Error(errorMessage);
                errors.Enqueue(errorMessage);
            }
            //API may be down or something else happened. Keep the document as it is
            else
            {
                var existingDoc = page.Documents?.FirstOrDefault(i => i.ObjectId == eriDoc.ObjectId);

                if (existingDoc != null)
                {
                    eriDoc = existingDoc;
                    eriDoc.File = _contentRepository.Get<MediaData>(existingDoc.File).ContentLink;
                }

                var errorMessage = $"Can't get details of document id: {eriDoc.ObjectId} in product code: {page.Code}. Exception: {ex.Message}";
                _logger.Error(errorMessage);
                errors.Enqueue(errorMessage);
            }

            return eriDoc;
        }

        /// <summary>
        /// Add number to file name to make it unique
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="savedFolder"></param>
        /// <returns></returns>
        private string MakeUniqueFileName(string fileName, ContentReference savedFolder)
        {
            if (savedFolder == null || string.IsNullOrWhiteSpace(fileName))
                return null;

            string extension = Path.GetExtension(fileName);

            int i = 0;

            while (FindAssetFile(savedFolder, fileName) != null)
            {
                fileName = i == 0 ?
                    fileName.Replace(extension, " (" + ++i + ")" + extension) :
                    fileName.Replace("(" + i + ")" + extension, "(" + ++i + ")" + extension);
            }

            return fileName;
        }

        #endregion
    }
}